using System.Text;
using System.Text.Json;
using SaleManagerApi.Models;
using SaleManagerApi.Services;

namespace SaleManagerApi.Middleware;

public class SystemAuditMiddleware
{
    private const int MaxBodyBytes = 64 * 1024;
    private static readonly HashSet<string> MutatingMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "POST", "PUT", "PATCH", "DELETE"
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<SystemAuditMiddleware> _logger;

    public SystemAuditMiddleware(RequestDelegate next, ILogger<SystemAuditMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var method = context.Request.Method;

        // Chỉ ghi log thao tác thêm/sửa/xóa trên /api/*, bỏ qua /api/auth/* (đã log chi tiết trong AuthController) và /api/systemlogs/*
        if (!path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase) ||
            !MutatingMethods.Contains(method) ||
            path.StartsWith("/api/auth/", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/api/systemlogs", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        string? requestBodyText = null;
        var contentType = context.Request.ContentType ?? string.Empty;

        if (contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            context.Request.EnableBuffering();
            requestBodyText = await ReadStreamBoundedAsync(context.Request.Body, MaxBodyBytes);
            context.Request.Body.Position = 0;
        }
        else if (contentType.Contains("multipart/form-data", StringComparison.OrdinalIgnoreCase))
        {
            requestBodyText = "{\"multipart\":true}";
        }

        var originalResponseBody = context.Response.Body;
        using var responseBuffer = new MemoryStream();
        context.Response.Body = responseBuffer;

        try
        {
            await _next(context);
        }
        finally
        {
            responseBuffer.Position = 0;
            string? responseBodyText = null;

            var resContentType = context.Response.ContentType ?? string.Empty;
            if (resContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase) && responseBuffer.Length <= MaxBodyBytes)
            {
                using var reader = new StreamReader(responseBuffer, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
                responseBodyText = await reader.ReadToEndAsync();
                responseBuffer.Position = 0;
            }

            await responseBuffer.CopyToAsync(originalResponseBody);
            context.Response.Body = originalResponseBody;

            // Ghi log an toàn, không làm gián đoạn phản hồi
            try
            {
                var logService = context.RequestServices.GetRequiredService<SystemLogService>();
                var auditPage = SystemLogService.DecodeHeader(context, "X-Audit-Page");
                var (module, actionType) = SystemLogService.ResolveModuleAndAction(method, path, auditPage);

                var username = SystemLogService.DecodeHeader(context, "X-Audit-User");
                var displayName = SystemLogService.DecodeHeader(context, "X-Audit-UserName");
                var role = SystemLogService.DecodeHeader(context, "X-Audit-Role");
                var location = SystemLogService.DecodeHeader(context, "X-Audit-Location");

                // Fallback tìm user từ query hoặc payload nếu frontend chưa gửi header
                if (string.IsNullOrWhiteSpace(username))
                {
                    username = TryExtractUserFromRequest(context.Request.Query, requestBodyText);
                }

                var docId = SystemLogService.ExtractDocId(path, context.Request.Query, requestBodyText, responseBodyText);
                var ip = SystemLogService.GetClientIp(context);
                var mac = await SystemLogService.ResolveMacAddressAsync(context, ip);
                var deviceInfo = SystemLogService.ParseDeviceInfo(context.Request.Headers.UserAgent.ToString());
                var statusCode = context.Response.StatusCode;
                var isSuccess = statusCode >= 200 && statusCode < 400;

                var summary = SystemLogService.BuildOperationSummary(actionType, module, docId, isSuccess, statusCode);
                var detailPayload = BuildDetailJson(requestBodyText, responseBodyText, auditPage, context.Request.QueryString.Value);

                await logService.WriteLogAsync(new SystemLog
                {
                    CreatedAt = SystemLogService.GetVietnamNow(),
                    LogCategory = "Operation",
                    ActionType = actionType,
                    Module = module,
                    Username = string.IsNullOrWhiteSpace(username) ? "Hệ thống" : username,
                    UserDisplayName = displayName,
                    UserRole = role,
                    Location = string.IsNullOrWhiteSpace(location) ? (string.IsNullOrWhiteSpace(auditPage) ? "API" : auditPage) : location,
                    IpAddress = ip,
                    MacAddress = mac,
                    DeviceInfo = deviceInfo,
                    DocId = docId,
                    HttpMethod = method,
                    RequestPath = path,
                    StatusCode = statusCode,
                    IsSuccess = isSuccess,
                    Summary = summary,
                    DetailJson = detailPayload
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi ghi audit middleware cho {Method} {Path}", method, path);
            }
        }
    }

    private static async Task<string?> ReadStreamBoundedAsync(Stream stream, int maxBytes)
    {
        var buffer = new byte[maxBytes];
        int totalRead = 0;
        int bytesRead;
        while (totalRead < maxBytes && (bytesRead = await stream.ReadAsync(buffer.AsMemory(totalRead, maxBytes - totalRead))) > 0)
        {
            totalRead += bytesRead;
        }
        return totalRead == 0 ? null : Encoding.UTF8.GetString(buffer, 0, totalRead);
    }

    private static string TryExtractUserFromRequest(IQueryCollection query, string? requestJson)
    {
        string[] userKeys = { "maNhanVien", "nguoiDuyet", "nguoiTao", "user", "username", "mnv", "nguoiThucHien" };
        foreach (var key in userKeys)
        {
            var qVal = query.FirstOrDefault(q => q.Key.Equals(key, StringComparison.OrdinalIgnoreCase)).Value.ToString();
            if (!string.IsNullOrWhiteSpace(qVal)) return qVal.Trim();
        }

        if (!string.IsNullOrWhiteSpace(requestJson))
        {
            try
            {
                using var doc = JsonDocument.Parse(requestJson);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var key in userKeys)
                    {
                        foreach (var prop in doc.RootElement.EnumerateObject())
                        {
                            if (prop.Name.Equals(key, StringComparison.OrdinalIgnoreCase) && prop.Value.ValueKind == JsonValueKind.String)
                            {
                                var val = prop.Value.GetString();
                                if (!string.IsNullOrWhiteSpace(val)) return val.Trim();
                            }
                        }
                    }
                }
            }
            catch
            {
                // Ignore
            }
        }

        return string.Empty;
    }

    private static string? BuildDetailJson(string? reqJson, string? resJson, string? auditPage, string? queryString)
    {
        var sanitizedReq = SystemLogService.SanitizeJson(reqJson, 5000);
        var sanitizedRes = SystemLogService.SanitizeJson(resJson, 2500);

        var detail = new Dictionary<string, object?>();
        if (!string.IsNullOrWhiteSpace(auditPage)) detail["page"] = auditPage;
        if (!string.IsNullOrWhiteSpace(queryString)) detail["query"] = queryString;
        if (!string.IsNullOrWhiteSpace(sanitizedReq)) detail["request"] = sanitizedReq;
        if (!string.IsNullOrWhiteSpace(sanitizedRes)) detail["response"] = sanitizedRes;

        if (detail.Count == 0) return null;
        return JsonSerializer.Serialize(detail);
    }
}
