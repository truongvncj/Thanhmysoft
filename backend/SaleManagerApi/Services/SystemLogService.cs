using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;

namespace SaleManagerApi.Services;

public class SystemLogService
{
    public const int DefaultRetentionDays = 30;

    private static readonly ConcurrentDictionary<string, (string Mac, DateTime ExpiresAt)> MacCache = new();
    private static readonly Regex MacRegex = new(@"([0-9a-fA-F]{1,2}[:-]){5}[0-9a-fA-F]{1,2}", RegexOptions.Compiled);

    private static readonly string[] SensitiveKeys =
    {
        "password", "matkhau", "token", "secret", "apikey", "authorization"
    };

    private static readonly string[] PreferredDocIdKeys =
    {
        "soChungTu", "maLenh", "soPhieu", "mnv", "maNvt", "maLx", "sothe",
        "bienSo", "maHang", "maSanPham", "ruleCode", "tenKho", "maLocal", "id"
    };

    public static readonly string[] KnownModules =
    {
        "Đăng nhập",
        "Nhân viên",
        "Phân quyền",
        "Kho hàng",
        "Layout kho",
        "Sản phẩm",
        "Tồn kho đầu kỳ",
        "Tồn kho hiện tại",
        "Nhà vận tải",
        "Lái xe / Thẻ nhà thầu",
        "Đăng tài",
        "Xe trong sân / Điều độ",
        "Nhập / Xuất kho",
        "Xuất kho (Phiếu tạm)",
        "Đếm kho",
        "Điều chuyển nội bộ",
        "Pre-Trip Checklist",
        "Kiểm tra vệ sinh xe",
        "DOD Rules",
        "Lái xe nâng / Phiếu cẩu",
        "Tài liệu đính kèm",
        "Đồng bộ dữ liệu"
    };

    private readonly AppDbContext _context;
    private readonly ILogger<SystemLogService> _logger;

    public SystemLogService(AppDbContext context, ILogger<SystemLogService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public static DateTime GetVietnamNow() => DateTime.UtcNow.AddHours(7);

    public async Task WriteLogAsync(SystemLog log)
    {
        try
        {
            if (log.CreatedAt == default)
            {
                log.CreatedAt = GetVietnamNow();
            }

            log.Username = Truncate(log.Username, 120);
            log.UserDisplayName = Truncate(log.UserDisplayName, 200);
            log.UserRole = Truncate(log.UserRole, 80);
            log.Location = Truncate(log.Location, 255);
            log.IpAddress = Truncate(log.IpAddress, 100);
            log.MacAddress = Truncate(log.MacAddress, 120);
            log.DeviceInfo = Truncate(log.DeviceInfo, 300);
            log.DocId = Truncate(log.DocId, 200);
            log.Module = Truncate(log.Module, 100);
            log.RequestPath = Truncate(log.RequestPath, 500);
            log.Summary = Truncate(log.Summary, 1000);

            _context.SystemLogs.Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không thể ghi SystemLog cho {Module} / {ActionType}", log.Module, log.ActionType);
        }
    }

    public async Task LogLoginAsync(
        HttpContext httpContext,
        string username,
        string displayName,
        string role,
        string location,
        bool isSuccess,
        string summary,
        int statusCode,
        string? docId = null)
    {
        var ip = GetClientIp(httpContext);
        var mac = await ResolveMacAddressAsync(httpContext, ip);
        var deviceInfo = ParseDeviceInfo(httpContext.Request.Headers.UserAgent.ToString());
        var clientLocation = DecodeHeader(httpContext, "X-Audit-Location");
        var combinedLocation = CombineLocations(location, clientLocation);

        var log = new SystemLog
        {
            CreatedAt = GetVietnamNow(),
            LogCategory = "Login",
            ActionType = isSuccess ? "Login" : "LoginFailed",
            Module = "Đăng nhập",
            Username = string.IsNullOrWhiteSpace(username) ? "(trống)" : username.Trim(),
            UserDisplayName = displayName ?? string.Empty,
            UserRole = role ?? string.Empty,
            Location = combinedLocation,
            IpAddress = ip,
            MacAddress = mac,
            DeviceInfo = deviceInfo,
            DocId = string.IsNullOrWhiteSpace(docId) ? username.Trim() : docId.Trim(),
            HttpMethod = httpContext.Request.Method,
            RequestPath = httpContext.Request.Path.Value ?? string.Empty,
            StatusCode = statusCode,
            IsSuccess = isSuccess,
            Summary = summary
        };

        await WriteLogAsync(log);
    }

    public async Task<int> CleanupOldLogsAsync(int retentionDays = DefaultRetentionDays)
    {
        var days = Math.Max(1, retentionDays);
        var cutoff = GetVietnamNow().AddDays(-days);
        return await _context.SystemLogs
            .Where(l => l.CreatedAt < cutoff)
            .ExecuteDeleteAsync();
    }

    public static string GetClientIp(HttpContext context)
    {
        var forwarded = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwarded))
        {
            var firstIp = forwarded.Split(',')[0].Trim();
            if (!string.IsNullOrWhiteSpace(firstIp))
            {
                return NormalizeIp(firstIp);
            }
        }

        var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(realIp))
        {
            return NormalizeIp(realIp.Trim());
        }

        var remoteIp = context.Connection.RemoteIpAddress;
        if (remoteIp == null) return "Unknown";

        if (remoteIp.IsIPv4MappedToIPv6)
        {
            remoteIp = remoteIp.MapToIPv4();
        }

        return NormalizeIp(remoteIp.ToString());
    }

    private static string NormalizeIp(string ip)
    {
        if (ip.StartsWith("::ffff:", StringComparison.OrdinalIgnoreCase))
        {
            return ip.Substring(7);
        }
        return ip == "::1" ? "127.0.0.1" : ip;
    }

    public static async Task<string> ResolveMacAddressAsync(HttpContext context, string ip)
    {
        var deviceId = DecodeHeader(context, "X-Device-Id");

        if (string.IsNullOrWhiteSpace(ip) || ip == "Unknown")
        {
            return !string.IsNullOrWhiteSpace(deviceId) ? deviceId : "Không xác định";
        }

        if (MacCache.TryGetValue(ip, out var cached) && cached.ExpiresAt > DateTime.UtcNow)
        {
            return !string.IsNullOrWhiteSpace(cached.Mac)
                ? cached.Mac
                : (!string.IsNullOrWhiteSpace(deviceId) ? deviceId : "Không xác định (Web)");
        }

        string resolvedMac = string.Empty;

        try
        {
            if (ip == "127.0.0.1" || ip == "::1")
            {
                resolvedMac = GetLocalMachineMac();
            }
            else if (IsPrivateLanIp(ip))
            {
                resolvedMac = await TryLookupArpMacAsync(ip);
            }
        }
        catch
        {
            resolvedMac = string.Empty;
        }

        MacCache[ip] = (resolvedMac, DateTime.UtcNow.AddMinutes(10));

        if (!string.IsNullOrWhiteSpace(resolvedMac))
        {
            return resolvedMac;
        }

        return !string.IsNullOrWhiteSpace(deviceId) ? deviceId : "Không xác định (Web)";
    }

    private static string GetLocalMachineMac()
    {
        try
        {
            var nic = NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(n =>
                    n.OperationalStatus == OperationalStatus.Up &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                    n.GetPhysicalAddress().GetAddressBytes().Length == 6);

            if (nic != null)
            {
                var bytes = nic.GetPhysicalAddress().GetAddressBytes();
                return string.Join(":", bytes.Select(b => b.ToString("X2")));
            }
        }
        catch
        {
            // Ignore
        }

        return string.Empty;
    }

    private static bool IsPrivateLanIp(string ip)
    {
        if (!IPAddress.TryParse(ip, out var addr)) return false;
        var bytes = addr.GetAddressBytes();
        if (bytes.Length != 4) return false;

        return bytes[0] == 10 ||
               (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
               (bytes[0] == 192 && bytes[1] == 168);
    }

    private static async Task<string> TryLookupArpMacAsync(string ip)
    {
        // Linux: check /proc/net/arp first (fast, no subprocess)
        if (File.Exists("/proc/net/arp"))
        {
            try
            {
                var lines = await File.ReadAllLinesAsync("/proc/net/arp");
                foreach (var line in lines.Skip(1))
                {
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 4 && parts[0] == ip && parts[3] != "00:00:00:00:00:00")
                    {
                        return NormalizeMac(parts[3]);
                    }
                }
            }
            catch
            {
                // Ignore
            }
        }

        // macOS / Unix fallback: arp -n <ip> with tight timeout
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "arp",
                    Arguments = $"-n {ip}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            if (!process.Start()) return string.Empty;

            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(350));
            var output = await process.StandardOutput.ReadToEndAsync(cts.Token);
            await process.WaitForExitAsync(cts.Token);

            var match = MacRegex.Match(output);
            if (match.Success)
            {
                var normalized = NormalizeMac(match.Value);
                if (normalized != "FF:FF:FF:FF:FF:FF" && normalized != "00:00:00:00:00:00")
                {
                    return normalized;
                }
            }
        }
        catch
        {
            // Ignore timeout / permission errors
        }

        return string.Empty;
    }

    private static string NormalizeMac(string mac)
    {
        var parts = mac.Split(new[] { ':', '-' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 6) return mac.ToUpperInvariant();
        return string.Join(":", parts.Select(p => p.PadLeft(2, '0').ToUpperInvariant()));
    }

    public static string ParseDeviceInfo(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent)) return "Unknown";

        var ua = userAgent;
        string os = "Khác";
        if (ua.Contains("iPhone", StringComparison.OrdinalIgnoreCase) || ua.Contains("iPad", StringComparison.OrdinalIgnoreCase)) os = "iOS";
        else if (ua.Contains("Android", StringComparison.OrdinalIgnoreCase)) os = "Android";
        else if (ua.Contains("Windows", StringComparison.OrdinalIgnoreCase)) os = "Windows";
        else if (ua.Contains("Mac OS X", StringComparison.OrdinalIgnoreCase) || ua.Contains("Macintosh", StringComparison.OrdinalIgnoreCase)) os = "macOS";
        else if (ua.Contains("Linux", StringComparison.OrdinalIgnoreCase)) os = "Linux";

        string browser = "Trình duyệt";
        if (ua.Contains("Edg/", StringComparison.OrdinalIgnoreCase)) browser = "Edge";
        else if (ua.Contains("OPR/", StringComparison.OrdinalIgnoreCase) || ua.Contains("Opera", StringComparison.OrdinalIgnoreCase)) browser = "Opera";
        else if (ua.Contains("Chrome/", StringComparison.OrdinalIgnoreCase) || ua.Contains("CriOS/", StringComparison.OrdinalIgnoreCase)) browser = "Chrome";
        else if (ua.Contains("Firefox/", StringComparison.OrdinalIgnoreCase)) browser = "Firefox";
        else if (ua.Contains("Safari/", StringComparison.OrdinalIgnoreCase)) browser = "Safari";
        else if (ua.Contains("curl/", StringComparison.OrdinalIgnoreCase)) browser = "curl";

        return $"{browser} / {os}";
    }

    public static string DecodeHeader(HttpContext context, string headerName)
    {
        var raw = context.Request.Headers[headerName].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        try
        {
            return Uri.UnescapeDataString(raw).Trim();
        }
        catch
        {
            return raw.Trim();
        }
    }

    private static string CombineLocations(string primary, string secondary)
    {
        if (string.IsNullOrWhiteSpace(primary)) return secondary ?? string.Empty;
        if (string.IsNullOrWhiteSpace(secondary)) return primary;
        if (primary.Contains(secondary, StringComparison.OrdinalIgnoreCase) ||
            secondary.Contains(primary, StringComparison.OrdinalIgnoreCase))
        {
            return primary.Length >= secondary.Length ? primary : secondary;
        }
        return $"{primary} ({secondary})";
    }

    public static (string Module, string ActionType) ResolveModuleAndAction(string method, string path, string? auditPage)
    {
        var lowerPath = (path ?? string.Empty).ToLowerInvariant();
        var segments = lowerPath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        // Expected: api/<controller>/...
        var controller = segments.Length >= 2 ? segments[1] : (segments.FirstOrDefault() ?? string.Empty);

        var module = controller switch
        {
            "auth" => "Đăng nhập",
            "nhanviens" => (auditPage ?? string.Empty).Contains("/phanquyen", StringComparison.OrdinalIgnoreCase)
                ? "Phân quyền"
                : "Nhân viên",
            "khohangs" => "Kho hàng",
            "layoutkhos" => "Layout kho",
            "sanphams" => "Sản phẩm",
            "tonkhodaukies" => "Tồn kho đầu kỳ",
            "tonkhohientais" => "Tồn kho hiện tại",
            "nhavantais" => "Nhà vận tải",
            "thenhathaus" => "Lái xe / Thẻ nhà thầu",
            "dangtais" => "Đăng tài",
            "danhsachxetrongkho" => "Xe trong sân / Điều độ",
            "phatsinhsanphams" => "Nhập / Xuất kho",
            "xuatkhotams" => "Xuất kho (Phiếu tạm)",
            "demkho" => "Đếm kho",
            "dieuchuyennoibo" => "Điều chuyển nội bộ",
            "pretripchecklistparams" => "Pre-Trip Checklist",
            "kiemtravesinhxeparams" or "dailykiemtravesinhxes" => "Kiểm tra vệ sinh xe",
            "dodrules" or "dodactions" => "DOD Rules",
            "pickerlist" => "Lái xe nâng / Phiếu cẩu",
            "tailieudinhkems" => "Tài liệu đính kèm",
            "sync" => "Đồng bộ dữ liệu",
            "products" => "Sản phẩm",
            "orders" => "Đơn hàng",
            _ => string.IsNullOrWhiteSpace(controller) ? "Hệ thống" : controller
        };

        var upperMethod = (method ?? string.Empty).ToUpperInvariant();
        string actionType;
        if (upperMethod == "DELETE" || lowerPath.Contains("/clear") || lowerPath.Contains("/delete"))
        {
            actionType = "Delete";
        }
        else if (upperMethod == "PUT" || upperMethod == "PATCH" ||
                 lowerPath.Contains("/update") || lowerPath.Contains("/complete") ||
                 lowerPath.Contains("/duyet") || lowerPath.Contains("/khongduyet") ||
                 lowerPath.Contains("/reject") || lowerPath.Contains("/status") ||
                 lowerPath.Contains("/extend") || lowerPath.Contains("/lock") ||
                 lowerPath.Contains("/toggle") || lowerPath.Contains("/hold") ||
                 lowerPath.Contains("/release") || lowerPath.Contains("/changbuoc") ||
                 lowerPath.Contains("/audit") || lowerPath.Contains("/sync"))
        {
            actionType = "Update";
        }
        else
        {
            actionType = "Create";
        }

        return (module, actionType);
    }

    public static string ExtractDocId(string path, IQueryCollection query, string? requestJson, string? responseJson)
    {
        // 1. Check query string for known doc keys
        foreach (var key in PreferredDocIdKeys)
        {
            var match = query.FirstOrDefault(q => q.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(match.Value.ToString()))
            {
                return match.Value.ToString();
            }
        }

        // 2. Check response JSON first (captures newly generated IDs / MaLenh / SoChungTu), then request JSON
        var fromRes = ExtractDocIdFromJson(responseJson);
        if (!string.IsNullOrWhiteSpace(fromRes)) return fromRes;

        var fromReq = ExtractDocIdFromJson(requestJson);
        if (!string.IsNullOrWhiteSpace(fromReq)) return fromReq;

        // 3. Fallback: extract meaningful route segment after /api/<controller>/
        var segments = (path ?? string.Empty).Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length >= 3)
        {
            // Skip known action words to find the ID segment
            var actionWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "status", "extend", "lock", "unlock", "create", "update", "delete", "clear",
                "complete", "duyet", "khongduyet", "reject", "batch", "bulk", "import",
                "upload", "hold", "release", "changbuoc", "audit", "toggle", "kho", "vitri"
            };

            for (int i = segments.Length - 1; i >= 2; i--)
            {
                var seg = segments[i];
                if (!actionWords.Contains(seg))
                {
                    return Uri.UnescapeDataString(seg);
                }
            }
        }

        return string.Empty;
    }

    private static string ExtractDocIdFromJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return string.Empty;
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.Array)
            {
                var count = root.GetArrayLength();
                if (count == 0) return string.Empty;
                var firstId = ExtractPreferredKey(root[0]);
                return !string.IsNullOrWhiteSpace(firstId)
                    ? $"{firstId} (+{count - 1} mục)"
                    : $"Batch ({count} mục)";
            }

            if (root.ValueKind == JsonValueKind.Object)
            {
                var direct = ExtractPreferredKey(root);
                if (!string.IsNullOrWhiteSpace(direct)) return direct;

                // Check nested "data" or "items" or "phieu" or "lenh"
                foreach (var prop in root.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.Object)
                    {
                        var nested = ExtractPreferredKey(prop.Value);
                        if (!string.IsNullOrWhiteSpace(nested)) return nested;
                    }
                    else if (prop.Value.ValueKind == JsonValueKind.Array && prop.Value.GetArrayLength() > 0)
                    {
                        var first = ExtractPreferredKey(prop.Value[0]);
                        var len = prop.Value.GetArrayLength();
                        if (!string.IsNullOrWhiteSpace(first))
                        {
                            return len > 1 ? $"{first} (+{len - 1} mục)" : first;
                        }
                    }
                }
            }
        }
        catch
        {
            // Ignore malformed JSON
        }

        return string.Empty;
    }

    private static string ExtractPreferredKey(JsonElement obj)
    {
        if (obj.ValueKind != JsonValueKind.Object) return string.Empty;

        foreach (var preferred in PreferredDocIdKeys)
        {
            foreach (var prop in obj.EnumerateObject())
            {
                if (prop.Name.Equals(preferred, StringComparison.OrdinalIgnoreCase))
                {
                    if (prop.Value.ValueKind == JsonValueKind.String)
                    {
                        var s = prop.Value.GetString();
                        if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                    }
                    else if (prop.Value.ValueKind == JsonValueKind.Number)
                    {
                        var n = prop.Value.GetRawText();
                        if (n != "0") return n;
                    }
                }
            }
        }

        return string.Empty;
    }

    public static string? SanitizeJson(string? rawJson, int maxLength = 8000)
    {
        if (string.IsNullOrWhiteSpace(rawJson)) return null;
        try
        {
            var node = JsonNode.Parse(rawJson);
            if (node == null) return null;
            RedactNode(node);
            var serialized = node.ToJsonString();
            return serialized.Length > maxLength
                ? serialized.Substring(0, maxLength) + "...(truncated)"
                : serialized;
        }
        catch
        {
            var trimmed = rawJson.Trim();
            return trimmed.Length > 1000 ? trimmed.Substring(0, 1000) + "..." : trimmed;
        }
    }

    private static void RedactNode(JsonNode? node)
    {
        if (node is JsonObject obj)
        {
            var keys = obj.Select(kvp => kvp.Key).ToList();
            foreach (var key in keys)
            {
                if (SensitiveKeys.Any(s => key.Contains(s, StringComparison.OrdinalIgnoreCase)))
                {
                    obj[key] = "***";
                }
                else
                {
                    RedactNode(obj[key]);
                }
            }
        }
        else if (node is JsonArray arr)
        {
            foreach (var item in arr)
            {
                RedactNode(item);
            }
        }
    }

    public static string BuildOperationSummary(string actionType, string module, string docId, bool isSuccess, int statusCode)
    {
        var actionLabel = actionType switch
        {
            "Create" => "Thêm mới",
            "Update" => "Cập nhật",
            "Delete" => "Xóa",
            _ => actionType
        };

        var docPart = !string.IsNullOrWhiteSpace(docId) ? $" (Doc/ID: {docId})" : string.Empty;
        var statusPart = isSuccess ? string.Empty : $" [Thất bại - HTTP {statusCode}]";
        return $"{actionLabel} {module}{docPart}{statusPart}";
    }

    private static string Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return value.Length <= maxLength ? value : value.Substring(0, maxLength);
    }
}
