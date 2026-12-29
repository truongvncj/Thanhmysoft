using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;
using SaleManagerApi.Services;

namespace SaleManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PickerListController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PickerRealtimeService _realtime;

    public PickerListController(AppDbContext context, PickerRealtimeService realtime)
    {
        _context = context;
        _realtime = realtime;
    }

    [HttpGet("version")]
    public IActionResult GetVersion([FromQuery] int? khohangId)
    {
        var (version, lastEvent) = _realtime.GetVersion(khohangId);
        return Ok(new { version, lastEvent });
    }

    [HttpGet("stream")]
    public async Task StreamUpdates([FromQuery] int? khohangId, CancellationToken cancellationToken)
    {
        Response.Headers["Content-Type"] = "text/event-stream; charset=utf-8";
        Response.Headers["Cache-Control"] = "no-cache, no-store";
        Response.Headers["Connection"] = "keep-alive";
        Response.Headers["X-Accel-Buffering"] = "no";

        var (subId, reader) = _realtime.Subscribe(khohangId);
        try
        {
            var (curVersion, _) = _realtime.GetVersion(khohangId);
            await Response.WriteAsync($"event: connected\ndata: {{\"version\":{curVersion}}}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);

            while (!cancellationToken.IsCancellationRequested)
            {
                var readTask = reader.WaitToReadAsync(cancellationToken).AsTask();
                var delayTask = Task.Delay(TimeSpan.FromSeconds(20), cancellationToken);
                var completed = await Task.WhenAny(readTask, delayTask);

                if (completed == delayTask)
                {
                    await Response.WriteAsync(": keepalive\n\n", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                    continue;
                }

                if (!await readTask) break;

                while (reader.TryRead(out var ev))
                {
                    var payload = PickerRealtimeService.Serialize(ev);
                    await Response.WriteAsync($"event: picker-update\ndata: {payload}\n\n", cancellationToken);
                }
                await Response.Body.FlushAsync(cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Client disconnected normally
        }
        finally
        {
            _realtime.Unsubscribe(subId);
        }
    }

    private static bool IsVoLoai(string? loaiNhapXuat)
    {
        return !string.IsNullOrWhiteSpace(loaiNhapXuat)
            && loaiNhapXuat.Contains("vỏ", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsTraVeLoai(string? loaiNhapXuat)
    {
        if (string.IsNullOrWhiteSpace(loaiNhapXuat)) return false;
        return loaiNhapXuat.Contains("trả về", StringComparison.OrdinalIgnoreCase)
            || loaiNhapXuat.Contains("đổi 1-1", StringComparison.OrdinalIgnoreCase)
            || loaiNhapXuat.Contains("xuất nhầm", StringComparison.OrdinalIgnoreCase)
            || loaiNhapXuat.Contains("hàng lỗi", StringComparison.OrdinalIgnoreCase);
    }

    private static string ResolveTicketType(PhatSinhSanPham p)
    {
        if (string.Equals(p.LoaiPhatSinh, "Xuất", StringComparison.OrdinalIgnoreCase))
            return "xuat";
        if (IsVoLoai(p.LoaiNhapXuat))
            return "vo";
        if (IsTraVeLoai(p.LoaiNhapXuat))
            return "trave";
        return "nhap";
    }

    private static string ResolveTicketCategory(string? ticketType) => (ticketType ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "xuat" => "xuat",
        "dcnb" => "dcnb",
        _ => "nhap"
    };

    private static string GetTicketTypeLabel(string? ticketType) => (ticketType ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "xuat" => "Phiếu cẩu hàng xuất",
        "nhap" => "Phiếu cẩu hàng nhập",
        "vo" => "Phiếu cẩu vỏ",
        "trave" => "Phiếu cẩu hàng trả về",
        "dcnb" => "Phiếu điều chuyển nội bộ",
        _ => "Phiếu cẩu hàng"
    };

    private static int GetEffectiveQuantity(PhatSinhSanPham p, int dinhLuong)
    {
        if (p.SoLuong.HasValue && p.SoLuong.Value > 0) return p.SoLuong.Value;
        var chan = p.SoLuongChan ?? 0;
        var le = p.SoLuongLe ?? 0;
        return dinhLuong > 0 ? (chan * dinhLuong + le) : (chan + le);
    }

    private static (int SoCS, decimal SoPallet) ComputeCsAndPallet(int qty, int dinhLuong, string? donViTinh, string? loaiSanPham)
    {
        if (qty <= 0) return (0, 0m);
        if (dinhLuong > 0)
        {
            return (qty, Math.Round((decimal)qty / dinhLuong, 2));
        }

        if (string.Equals(loaiSanPham, "Pallet", StringComparison.OrdinalIgnoreCase)
            || (!string.IsNullOrWhiteSpace(donViTinh) && donViTinh.Trim().Equals("Pallet", StringComparison.OrdinalIgnoreCase)))
        {
            return (0, qty);
        }

        return (qty, 0m);
    }

    private async Task<PickerTicket?> FindActiveTicketForPickerAsync(string pickerMnv, int? excludeTicketId = null)
    {
        var mnvLower = pickerMnv.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(mnvLower)) return null;

        var query = _context.PickerTickets
            .Include(t => t.Participants)
            .Where(t => t.Status == "InProgress");

        if (excludeTicketId.HasValue)
        {
            query = query.Where(t => t.Id != excludeTicketId.Value);
        }

        return await query.FirstOrDefaultAsync(t =>
            t.PickerMnv.ToLower() == mnvLower ||
            t.Participants.Any(p => p.PickerMnv.ToLower() == mnvLower));
    }

    [HttpGet]
    public async Task<IActionResult> GetPickerList([FromQuery] int? khohangId, [FromQuery] string? bienSo)
    {
        var today = DateTime.UtcNow.AddHours(7).Date;
        var sevenDaysAgo = today.AddDays(-7);

        var xeQuery = _context.Danhsachxetrongkhos
            .Where(d => d.TrangThai < 3 || d.GioDangKy >= sevenDaysAgo);

        if (khohangId.HasValue)
        {
            xeQuery = xeQuery.Where(d => d.KhohangId == khohangId.Value);
        }

        var xeList = await xeQuery
            .OrderByDescending(d => d.GioDangKy)
            .ToListAsync();

        var sothes = xeList.Select(x => x.Sothe).Where(s => !string.IsNullOrEmpty(s)).Distinct().ToList();
        var minGio = xeList.Any() ? xeList.Min(x => x.GioDangKy) : sevenDaysAgo;

        var allTripsForWindow = await _context.Danhsachxetrongkhos
            .Where(d => sothes.Contains(d.Sothe) && d.GioDangKy >= minGio)
            .ToListAsync();

        var phatSinhQuery = _context.PhatSinhSanPhams
            .Where(p => p.Sothe != null && sothes.Contains(p.Sothe) && p.ThoiGian >= minGio);

        if (khohangId.HasValue)
        {
            phatSinhQuery = phatSinhQuery.Where(p => p.KhohangId == khohangId.Value);
        }

        var allPhatSinhs = await phatSinhQuery.ToListAsync();

        // Tải lệnh Điều chuyển nội bộ chờ thực hiện / gần đây
        var dcnbQuery = _context.LenhDieuChuyenNoiBos
            .Include(l => l.ChiTiets)
            .Where(l => (l.TrangThai == "Pending" || string.IsNullOrEmpty(l.TrangThai) || l.ThoiGianTao >= sevenDaysAgo));

        if (khohangId.HasValue)
        {
            dcnbQuery = dcnbQuery.Where(l => l.KhohangId == khohangId.Value);
        }

        var dcnbList = await dcnbQuery
            .OrderByDescending(l => l.ThoiGianTao)
            .ToListAsync();

        var sanphams = await _context.Sanphams
            .Where(s => !khohangId.HasValue || s.KhohangId == khohangId.Value)
            .ToListAsync();
        var sanphamMap = sanphams
            .GroupBy(s => s.MaSanPham, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var xeIds = xeList.Select(x => x.Id).ToList();
        var dcnbIds = dcnbList.Select(l => l.Id).ToList();

        var existingPickerTickets = await _context.PickerTickets
            .Include(t => t.Items)
            .Include(t => t.ConfirmLogs)
            .Include(t => t.Participants)
            .Where(t =>
                xeIds.Contains(t.DanhsachxetrongkhoId) ||
                (t.LenhDieuChuyenNoiBoId.HasValue && dcnbIds.Contains(t.LenhDieuChuyenNoiBoId.Value)) ||
                (t.Status == "InProgress" && (!khohangId.HasValue || t.KhohangId == khohangId.Value)) ||
                (t.Status == "Completed" && t.CompletedAt >= sevenDaysAgo && (!khohangId.HasValue || t.KhohangId == khohangId.Value)))
            .OrderByDescending(t => t.PickedAt)
            .ToListAsync();

        var existingVehicleKeySet = existingPickerTickets
            .Where(t => t.DanhsachxetrongkhoId != Guid.Empty)
            .Select(t => $"{t.DanhsachxetrongkhoId}_{t.TicketType}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var existingDcnbIdSet = existingPickerTickets
            .Where(t => t.LenhDieuChuyenNoiBoId.HasValue)
            .Select(t => t.LenhDieuChuyenNoiBoId!.Value)
            .ToHashSet();

        var bienSoFilter = bienSo?.Trim();
        var available = new List<object>();

        // 1. Phiếu Nhập & Phiếu Xuất từ danh sách xe trong kho
        foreach (var xe in xeList)
        {
            if (!string.IsNullOrEmpty(bienSoFilter) &&
                !(xe.BienSo ?? string.Empty).Contains(bienSoFilter, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var nextTrip = allTripsForWindow
                .Where(d => d.Sothe == xe.Sothe && d.GioDangKy > xe.GioDangKy)
                .OrderBy(d => d.GioDangKy)
                .FirstOrDefault();

            var xePhatSinhs = allPhatSinhs
                .Where(p => p.Sothe == xe.Sothe
                         && p.ThoiGian >= xe.GioDangKy
                         && (nextTrip == null || p.ThoiGian < nextTrip.GioDangKy))
                .ToList();

            if (!xePhatSinhs.Any()) continue;

            var byType = xePhatSinhs.GroupBy(ResolveTicketType);
            foreach (var group in byType)
            {
                var ticketType = group.Key;
                var key = $"{xe.Id}_{ticketType}";
                if (existingVehicleKeySet.Contains(key)) continue;

                var groupedItems = group
                    .GroupBy(p => new { Ma = p.MaSanPham ?? "", ViTri = p.ViTri ?? "", Nsx = p.NgaySanXuat?.Date })
                    .Select(g =>
                    {
                        var first = g.First();
                        var dl = sanphamMap.TryGetValue(g.Key.Ma, out var sp) ? (sp.DinhLuong ?? 0) : 0;
                        var totalQty = g.Sum(x => GetEffectiveQuantity(x, dl));
                        var chan = dl > 0 ? totalQty / dl : g.Sum(x => x.SoLuongChan ?? 0);
                        var le = dl > 0 ? totalQty % dl : g.Sum(x => x.SoLuongLe ?? 0);
                        var ghiChus = g
                            .Select(x => (x.GhiChu ?? string.Empty).Trim())
                            .Where(s => !string.IsNullOrEmpty(s))
                            .Distinct()
                            .ToList();
                        return new
                        {
                            maSanPham = g.Key.Ma,
                            tenSanPham = first.TenSanPham ?? "",
                            viTriDi = "",
                            viTriYeuCau = g.Key.ViTri,
                            ngaySanXuat = g.Key.Nsx,
                            soLuongYeuCau = totalQty,
                            soLuongChanYeuCau = chan,
                            soLuongLeYeuCau = le,
                            donViTinh = first.DonViTinh ?? "",
                            ghiChu = string.Join("; ", ghiChus)
                        };
                    })
                    .OrderBy(x => x.maSanPham)
                    .ThenBy(x => x.viTriYeuCau)
                    .ThenBy(x => x.ngaySanXuat)
                    .ToList();

                var ticketChuYList = group
                    .Select(p => (p.GhiChu ?? string.Empty).Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .ToList();

                available.Add(new
                {
                    danhsachxetrongkhoId = xe.Id,
                    lenhDieuChuyenNoiBoId = (int?)null,
                    ticketType,
                    ticketCategory = ResolveTicketCategory(ticketType),
                    ticketTypeLabel = GetTicketTypeLabel(ticketType),
                    bienSo = xe.BienSo,
                    sothe = xe.Sothe,
                    tenLaiXe = xe.TenLaiXe,
                    tenNhaThauVanTai = xe.TenNhaThauVanTai,
                    gioDangKy = xe.GioDangKy,
                    createdTime = group.Max(p => p.ThoiGian),
                    nguoiTao = group.FirstOrDefault(p => !string.IsNullOrEmpty(p.TenNhanVien))?.TenNhanVien ?? "",
                    chuYList = ticketChuYList,
                    items = groupedItems
                });
            }
        }

        // 2. Phiếu Điều chuyển nội bộ (Pending, chưa có xe nâng nào chọn)
        foreach (var lenh in dcnbList)
        {
            if (existingDcnbIdSet.Contains(lenh.Id)) continue;
            if (!string.IsNullOrEmpty(lenh.TrangThai)
                && !string.Equals(lenh.TrangThai, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            if (lenh.ChiTiets == null || !lenh.ChiTiets.Any()) continue;

            if (!string.IsNullOrEmpty(bienSoFilter) &&
                !(lenh.MaLenh ?? string.Empty).Contains(bienSoFilter, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var dcnbItems = lenh.ChiTiets
                .GroupBy(ct => new { Ma = ct.MaSanPham ?? "", Di = ct.ViTriDi ?? "", Den = ct.ViTriDen ?? "", Nsx = ct.NgaySanXuat?.Date })
                .Select(g =>
                {
                    var first = g.First();
                    sanphamMap.TryGetValue(g.Key.Ma, out var sp);
                    var dl = sp?.DinhLuong ?? 0;
                    var chan = g.Sum(x => x.SoLuongChan);
                    var le = g.Sum(x => x.SoLuongLe);
                    var totalQty = dl > 0 ? (chan * dl + le) : (chan + le);
                    return new
                    {
                        maSanPham = g.Key.Ma,
                        tenSanPham = first.TenSanPham ?? sp?.TenSanPham ?? "",
                        viTriDi = g.Key.Di,
                        viTriYeuCau = g.Key.Den,
                        ngaySanXuat = g.Key.Nsx,
                        soLuongYeuCau = totalQty,
                        soLuongChanYeuCau = chan,
                        soLuongLeYeuCau = le,
                        donViTinh = sp?.DonViTinh ?? "CS"
                    };
                })
                .Where(x => x.soLuongYeuCau > 0)
                .OrderBy(x => x.maSanPham)
                .ThenBy(x => x.viTriDi)
                .ThenBy(x => x.viTriYeuCau)
                .ToList();

            if (!dcnbItems.Any()) continue;

            available.Add(new
            {
                danhsachxetrongkhoId = Guid.Empty,
                lenhDieuChuyenNoiBoId = (int?)lenh.Id,
                ticketType = "dcnb",
                ticketCategory = "dcnb",
                ticketTypeLabel = GetTicketTypeLabel("dcnb"),
                bienSo = lenh.MaLenh,
                sothe = "",
                tenLaiXe = "",
                tenNhaThauVanTai = "Điều chuyển nội bộ",
                gioDangKy = lenh.ThoiGianTao,
                createdTime = (DateTime?)lenh.ThoiGianTao,
                nguoiTao = lenh.NguoiTao,
                items = dcnbItems
            });
        }

        IEnumerable<PickerTicket> filteredExisting = existingPickerTickets;
        if (!string.IsNullOrEmpty(bienSoFilter))
        {
            filteredExisting = filteredExisting.Where(t =>
                (t.BienSo ?? string.Empty).Contains(bienSoFilter, StringComparison.OrdinalIgnoreCase));
        }

        // Fallback NSX map cho các phiếu đã chọn trước khi lưu cột NgaySanXuat
        var fallbackNsxMap = allPhatSinhs
            .Where(p => p.NgaySanXuat.HasValue && !string.IsNullOrEmpty(p.Sothe) && !string.IsNullOrEmpty(p.MaSanPham))
            .GroupBy(p => $"{p.Sothe}|{p.MaSanPham}|{p.ViTri ?? ""}", StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.ThoiGian).First().NgaySanXuat, StringComparer.OrdinalIgnoreCase);

        object MapPickerTicket(PickerTicket t)
        {
            var confirmByItem = t.ConfirmLogs
                .GroupBy(c => c.PickerTicketItemId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.SoLuongDaCau));

            var itemNsxLookup = new Dictionary<int, DateTime?>();

            var mappedItems = t.Items.OrderBy(i => i.Id).Select(i =>
            {
                var daCau = confirmByItem.TryGetValue(i.Id, out var cVal) ? cVal : 0;
                var conLai = Math.Max(0, i.SoLuongYeuCau - daCau);
                var nsx = i.NgaySanXuat;
                if (!nsx.HasValue && !string.IsNullOrEmpty(t.Sothe))
                {
                    var key = $"{t.Sothe}|{i.MaSanPham}|{i.ViTriYeuCau ?? ""}";
                    if (fallbackNsxMap.TryGetValue(key, out var fbNsx))
                    {
                        nsx = fbNsx;
                    }
                }
                itemNsxLookup[i.Id] = nsx;

                return new
                {
                    i.Id,
                    i.MaSanPham,
                    i.TenSanPham,
                    i.ViTriDi,
                    i.ViTriYeuCau,
                    ngaySanXuat = nsx,
                    i.SoLuongYeuCau,
                    i.SoLuongChanYeuCau,
                    i.SoLuongLeYeuCau,
                    i.DonViTinh,
                    i.ViTriThucTe,
                    i.SoLuongThucTe,
                    ghiChu = i.GhiChu ?? "",
                    soLuongDaCau = daCau,
                    soLuongConLai = conLai
                };
            }).ToList();

            var participants = t.Participants
                .OrderByDescending(p => p.IsPrimary)
                .ThenBy(p => p.JoinedAt)
                .Select(p => new
                {
                    p.Id,
                    p.PickerMnv,
                    p.PickerName,
                    p.IsPrimary,
                    p.JoinedAt
                })
                .ToList();

            // Đảm bảo dữ liệu cũ (trước khi có bảng Participants) vẫn hiển thị người chọn chính
            if (participants.Count == 0 && !string.IsNullOrWhiteSpace(t.PickerMnv))
            {
                participants.Add(new
                {
                    Id = 0,
                    PickerMnv = t.PickerMnv,
                    PickerName = t.PickerName,
                    IsPrimary = true,
                    JoinedAt = t.PickedAt
                });
            }

            var mappedConfirmLogs = t.ConfirmLogs
                .OrderByDescending(c => c.ConfirmedAt)
                .ThenByDescending(c => c.Id)
                .Select(c =>
                {
                    sanphamMap.TryGetValue(c.MaSanPham ?? "", out var sp);
                    var dl = sp?.DinhLuong ?? 0;
                    var (soCS, soPallet) = ComputeCsAndPallet(c.SoLuongDaCau, dl, c.DonViTinh, sp?.LoaiSanPham);
                    return new
                    {
                        c.Id,
                        c.PickerTicketId,
                        c.PickerTicketItemId,
                        c.MaSanPham,
                        c.TenSanPham,
                        c.ViTriYeuCau,
                        c.ViTriThucTe,
                        ngaySanXuat = c.NgaySanXuat ?? (itemNsxLookup.TryGetValue(c.PickerTicketItemId, out var iNsx) ? iNsx : null),
                        c.SoLuongDaCau,
                        soCS,
                        soPallet,
                        dinhLuong = dl,
                        c.DonViTinh,
                        c.ConfirmedByMnv,
                        c.ConfirmedByName,
                        c.ConfirmedAt
                    };
                })
                .ToList();

            var driverBreakdown = mappedConfirmLogs
                .GroupBy(c => new
                {
                    Mnv = string.IsNullOrWhiteSpace(c.ConfirmedByMnv) ? t.PickerMnv : c.ConfirmedByMnv,
                    Name = string.IsNullOrWhiteSpace(c.ConfirmedByName) ? (string.IsNullOrWhiteSpace(c.ConfirmedByMnv) ? t.PickerName : c.ConfirmedByMnv) : c.ConfirmedByName
                })
                .Select(g => new
                {
                    pickerMnv = g.Key.Mnv,
                    pickerName = g.Key.Name,
                    totalCS = g.Sum(x => x.soCS),
                    totalPallets = Math.Round(g.Sum(x => x.soPallet), 2),
                    confirmCount = g.Count()
                })
                .OrderByDescending(x => x.totalCS)
                .ToList();

            var totalYeuCau = mappedItems.Sum(x => x.SoLuongYeuCau);
            var totalDaCau = mappedItems.Sum(x => x.soLuongDaCau);
            var totalConLai = mappedItems.Sum(x => x.soLuongConLai);
            var chuYList = mappedItems
                .Select(x => (x.ghiChu ?? string.Empty).Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .Distinct()
                .ToList();

            return new
            {
                t.Id,
                t.DanhsachxetrongkhoId,
                t.LenhDieuChuyenNoiBoId,
                t.TicketType,
                ticketCategory = ResolveTicketCategory(t.TicketType),
                ticketTypeLabel = GetTicketTypeLabel(t.TicketType),
                t.BienSo,
                t.Sothe,
                t.TenLaiXe,
                t.TenNhaThauVanTai,
                t.Status,
                t.PickerMnv,
                t.PickerName,
                t.PickedAt,
                t.CompletedAt,
                chuYList,
                totalYeuCau,
                totalDaCau,
                totalConLai,
                totalCSDaCau = mappedConfirmLogs.Sum(x => x.soCS),
                totalPalletDaCau = Math.Round(mappedConfirmLogs.Sum(x => x.soPallet), 2),
                isReadyToComplete = mappedItems.Count > 0 && totalConLai == 0 && t.ConfirmLogs.Count > 0,
                participants,
                driverBreakdown,
                items = mappedItems,
                confirmLogs = mappedConfirmLogs
            };
        }

        var inProgress = filteredExisting
            .Where(t => t.Status == "InProgress")
            .Select(MapPickerTicket)
            .ToList();

        var completed = filteredExisting
            .Where(t => t.Status == "Completed")
            .OrderByDescending(t => t.CompletedAt)
            .Select(MapPickerTicket)
            .ToList();

        return Ok(new { available, inProgress, completed });
    }

    public class SelectPickerTicketRequest
    {
        public Guid DanhsachxetrongkhoId { get; set; }
        public int? LenhDieuChuyenNoiBoId { get; set; }
        public string TicketType { get; set; } = string.Empty;
        public string PickerMnv { get; set; } = string.Empty;
        public string PickerName { get; set; } = string.Empty;
    }

    [HttpPost("select")]
    public async Task<IActionResult> SelectTicket([FromBody] SelectPickerTicketRequest req)
    {
        var ticketType = (req.TicketType ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(ticketType))
            return BadRequest(new { message = "Loại phiếu không hợp lệ." });

        var pickerMnv = (req.PickerMnv ?? string.Empty).Trim();
        var pickerName = (req.PickerName ?? string.Empty).Trim();

        if (!string.IsNullOrEmpty(pickerMnv))
        {
            var activeForPicker = await FindActiveTicketForPickerAsync(pickerMnv);
            if (activeForPicker != null)
            {
                return BadRequest(new
                {
                    message = $"Bạn đang thực hiện phiếu {GetTicketTypeLabel(activeForPicker.TicketType)} ({activeForPicker.BienSo}). Mỗi lần chỉ được thực hiện 1 phiếu — vui lòng hoàn thành phiếu hiện tại trước!"
                });
            }
        }

        var now = DateTime.UtcNow.AddHours(7);

        // Trường hợp 1: Phiếu Điều chuyển nội bộ (dcnb)
        if (ticketType == "dcnb" && req.LenhDieuChuyenNoiBoId.HasValue)
        {
            var lenhId = req.LenhDieuChuyenNoiBoId.Value;
            var existingDcnb = await _context.PickerTickets
                .FirstOrDefaultAsync(t => t.LenhDieuChuyenNoiBoId == lenhId);
            if (existingDcnb != null)
            {
                return Conflict(new { message = "Phiếu điều chuyển nội bộ này đã có xe nâng chọn thực hiện. Bạn có thể vào tab 'Phiếu đang cẩu hàng' để xem hoặc Thực hiện cùng!" });
            }

            var lenh = await _context.LenhDieuChuyenNoiBos
                .Include(l => l.ChiTiets)
                .FirstOrDefaultAsync(l => l.Id == lenhId);
            if (lenh == null)
                return NotFound(new { message = "Không tìm thấy lệnh điều chuyển nội bộ." });
            if (lenh.ChiTiets == null || !lenh.ChiTiets.Any())
                return BadRequest(new { message = "Lệnh điều chuyển không có chi tiết hàng hóa." });

            var sanphamsDcnb = await _context.Sanphams
                .Where(s => s.KhohangId == lenh.KhohangId)
                .ToListAsync();
            var spMapDcnb = sanphamsDcnb
                .GroupBy(s => s.MaSanPham, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var dcnbItems = lenh.ChiTiets
                .GroupBy(ct => new { Ma = ct.MaSanPham ?? "", Di = ct.ViTriDi ?? "", Den = ct.ViTriDen ?? "", Nsx = ct.NgaySanXuat?.Date })
                .Select(g =>
                {
                    var first = g.First();
                    spMapDcnb.TryGetValue(g.Key.Ma, out var sp);
                    var dl = sp?.DinhLuong ?? 0;
                    var chan = g.Sum(x => x.SoLuongChan);
                    var le = g.Sum(x => x.SoLuongLe);
                    var totalQty = dl > 0 ? (chan * dl + le) : (chan + le);
                    return new PickerTicketItem
                    {
                        MaSanPham = g.Key.Ma,
                        TenSanPham = first.TenSanPham ?? sp?.TenSanPham ?? "",
                        ViTriDi = g.Key.Di,
                        ViTriYeuCau = g.Key.Den,
                        NgaySanXuat = g.Key.Nsx,
                        SoLuongYeuCau = totalQty,
                        SoLuongChanYeuCau = chan,
                        SoLuongLeYeuCau = le,
                        DonViTinh = sp?.DonViTinh ?? "CS",
                        ViTriThucTe = "",
                        SoLuongThucTe = null
                    };
                })
                .Where(x => x.SoLuongYeuCau > 0)
                .OrderBy(x => x.MaSanPham)
                .ThenBy(x => x.ViTriDi)
                .ThenBy(x => x.ViTriYeuCau)
                .ToList();

            if (!dcnbItems.Any())
                return BadRequest(new { message = "Lệnh điều chuyển không có số lượng cần cẩu." });

            var dcnbTicket = new PickerTicket
            {
                DanhsachxetrongkhoId = Guid.Empty,
                LenhDieuChuyenNoiBoId = lenh.Id,
                KhohangId = lenh.KhohangId,
                TicketType = "dcnb",
                BienSo = lenh.MaLenh,
                Sothe = "",
                TenLaiXe = "",
                TenNhaThauVanTai = "Điều chuyển nội bộ",
                Status = "InProgress",
                PickerMnv = pickerMnv,
                PickerName = pickerName,
                PickedAt = now,
                Items = dcnbItems,
                Participants = new List<PickerTicketParticipant>
                {
                    new PickerTicketParticipant
                    {
                        PickerMnv = pickerMnv,
                        PickerName = pickerName,
                        IsPrimary = true,
                        JoinedAt = now
                    }
                }
            };

            _context.PickerTickets.Add(dcnbTicket);
            await _context.SaveChangesAsync();

            _realtime.Publish(
                dcnbTicket.KhohangId,
                dcnbTicket.Id,
                "select",
                dcnbTicket.BienSo,
                pickerMnv,
                pickerName,
                $"{(string.IsNullOrWhiteSpace(pickerName) ? pickerMnv : pickerName)} vừa chọn phiếu điều chuyển {dcnbTicket.BienSo}."
            );

            return Ok(new { message = "Đã chọn phiếu điều chuyển nội bộ vào mục Đang thực hiện", id = dcnbTicket.Id });
        }

        // Trường hợp 2: Phiếu Nhập / Phiếu Xuất theo xe trong kho
        var existing = await _context.PickerTickets
            .FirstOrDefaultAsync(t => t.DanhsachxetrongkhoId == req.DanhsachxetrongkhoId && t.TicketType == ticketType);
        if (existing != null)
        {
            return Conflict(new { message = "Phiếu này đã có xe nâng khác chọn thực hiện. Bạn có thể vào tab 'Phiếu đang cẩu hàng' để xem hoặc bấm Thực hiện cùng!" });
        }

        var xe = await _context.Danhsachxetrongkhos.FindAsync(req.DanhsachxetrongkhoId);
        if (xe == null)
            return NotFound(new { message = "Không tìm thấy thông tin chuyến xe." });

        var nextTrip = await _context.Danhsachxetrongkhos
            .Where(d => d.Sothe == xe.Sothe && d.GioDangKy > xe.GioDangKy)
            .OrderBy(d => d.GioDangKy)
            .FirstOrDefaultAsync();

        var phatSinhs = await _context.PhatSinhSanPhams
            .Where(p => p.Sothe == xe.Sothe
                     && p.ThoiGian >= xe.GioDangKy
                     && (nextTrip == null || p.ThoiGian < nextTrip.GioDangKy)
                     && (!xe.KhohangId.HasValue || p.KhohangId == xe.KhohangId.Value))
            .ToListAsync();

        var matched = phatSinhs.Where(p => ResolveTicketType(p) == ticketType).ToList();
        if (!matched.Any())
            return BadRequest(new { message = "Phiếu cẩu hàng không có chi tiết hàng hóa." });

        var sanphams = await _context.Sanphams
            .Where(s => !xe.KhohangId.HasValue || s.KhohangId == xe.KhohangId.Value)
            .ToListAsync();
        var dinhLuongMap = sanphams
            .GroupBy(s => s.MaSanPham, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().DinhLuong ?? 0, StringComparer.OrdinalIgnoreCase);

        var items = matched
            .GroupBy(p => new { Ma = p.MaSanPham ?? "", ViTri = p.ViTri ?? "", Nsx = p.NgaySanXuat?.Date })
            .Select(g =>
            {
                var first = g.First();
                var dl = dinhLuongMap.TryGetValue(g.Key.Ma, out var val) ? val : 0;
                var totalQty = g.Sum(x => GetEffectiveQuantity(x, dl));
                var chan = dl > 0 ? totalQty / dl : g.Sum(x => x.SoLuongChan ?? 0);
                var le = dl > 0 ? totalQty % dl : g.Sum(x => x.SoLuongLe ?? 0);
                var ghiChus = g
                    .Select(x => (x.GhiChu ?? string.Empty).Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .ToList();
                return new PickerTicketItem
                {
                    MaSanPham = g.Key.Ma,
                    TenSanPham = first.TenSanPham ?? "",
                    ViTriDi = "",
                    ViTriYeuCau = g.Key.ViTri,
                    NgaySanXuat = g.Key.Nsx,
                    SoLuongYeuCau = totalQty,
                    SoLuongChanYeuCau = chan,
                    SoLuongLeYeuCau = le,
                    DonViTinh = first.DonViTinh ?? "",
                    ViTriThucTe = "",
                    SoLuongThucTe = null,
                    GhiChu = ghiChus.Any() ? string.Join("; ", ghiChus) : null
                };
            })
            .OrderBy(x => x.MaSanPham)
            .ThenBy(x => x.ViTriYeuCau)
            .ThenBy(x => x.NgaySanXuat)
            .ToList();

        var pickerTicket = new PickerTicket
        {
            DanhsachxetrongkhoId = xe.Id,
            LenhDieuChuyenNoiBoId = null,
            KhohangId = xe.KhohangId ?? 0,
            TicketType = ticketType,
            BienSo = xe.BienSo,
            Sothe = xe.Sothe,
            TenLaiXe = xe.TenLaiXe,
            TenNhaThauVanTai = xe.TenNhaThauVanTai,
            Status = "InProgress",
            PickerMnv = pickerMnv,
            PickerName = pickerName,
            PickedAt = now,
            Items = items,
            Participants = new List<PickerTicketParticipant>
            {
                new PickerTicketParticipant
                {
                    PickerMnv = pickerMnv,
                    PickerName = pickerName,
                    IsPrimary = true,
                    JoinedAt = now
                }
            }
        };

        _context.PickerTickets.Add(pickerTicket);
        await _context.SaveChangesAsync();

        _realtime.Publish(
            pickerTicket.KhohangId,
            pickerTicket.Id,
            "select",
            pickerTicket.BienSo,
            pickerMnv,
            pickerName,
            $"{(string.IsNullOrWhiteSpace(pickerName) ? pickerMnv : pickerName)} vừa chọn {GetTicketTypeLabel(pickerTicket.TicketType)} ({pickerTicket.BienSo})."
        );

        return Ok(new { message = "Đã chọn phiếu vào mục Đang thực hiện", id = pickerTicket.Id });
    }

    public class JoinPickerTicketRequest
    {
        public string PickerMnv { get; set; } = string.Empty;
        public string PickerName { get; set; } = string.Empty;
    }

    [HttpPost("{id}/join")]
    public async Task<IActionResult> JoinTicket(int id, [FromBody] JoinPickerTicketRequest req)
    {
        var pickerMnv = (req?.PickerMnv ?? string.Empty).Trim();
        var pickerName = (req?.PickerName ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(pickerMnv))
            return BadRequest(new { message = "Không xác định được tài khoản lái xe nâng." });

        var ticketLock = _realtime.GetTicketLock(id);
        await ticketLock.WaitAsync();
        try
        {
            var ticket = await _context.PickerTickets
                .Include(t => t.Participants)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null) return NotFound(new { message = "Không tìm thấy phiếu cẩu hàng." });
            if (ticket.Status == "Completed")
                return BadRequest(new { message = "Phiếu này đã hoàn thành." });

            // Đảm bảo người chọn chính luôn có trong Participants (cho dữ liệu cũ)
            if (!string.IsNullOrWhiteSpace(ticket.PickerMnv) &&
                !ticket.Participants.Any(p => p.PickerMnv.Equals(ticket.PickerMnv, StringComparison.OrdinalIgnoreCase)))
            {
                ticket.Participants.Add(new PickerTicketParticipant
                {
                    PickerTicketId = ticket.Id,
                    PickerMnv = ticket.PickerMnv,
                    PickerName = ticket.PickerName,
                    IsPrimary = true,
                    JoinedAt = ticket.PickedAt
                });
            }

            // Nếu đã tham gia phiếu này rồi
            if (ticket.PickerMnv.Equals(pickerMnv, StringComparison.OrdinalIgnoreCase) ||
                ticket.Participants.Any(p => p.PickerMnv.Equals(pickerMnv, StringComparison.OrdinalIgnoreCase)))
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Bạn đang thực hiện phiếu này rồi.", alreadyJoined = true });
            }

            // Kiểm tra giới hạn tối đa 1 phiếu đang thực hiện cho mỗi lái xe nâng
            var otherActive = await FindActiveTicketForPickerAsync(pickerMnv, excludeTicketId: ticket.Id);
            if (otherActive != null)
            {
                return BadRequest(new
                {
                    message = $"Bạn đang thực hiện phiếu {GetTicketTypeLabel(otherActive.TicketType)} ({otherActive.BienSo}). Vui lòng hoàn thành phiếu hiện tại trước khi tham gia thực hiện cùng phiếu khác!"
                });
            }

            var displayName = string.IsNullOrWhiteSpace(pickerName) ? pickerMnv : pickerName;
            ticket.Participants.Add(new PickerTicketParticipant
            {
                PickerTicketId = ticket.Id,
                PickerMnv = pickerMnv,
                PickerName = displayName,
                IsPrimary = false,
                JoinedAt = DateTime.UtcNow.AddHours(7)
            });

            await _context.SaveChangesAsync();

            _realtime.Publish(
                ticket.KhohangId,
                ticket.Id,
                "join",
                ticket.BienSo,
                pickerMnv,
                displayName,
                $"{displayName} vừa tham gia thực hiện cùng phiếu {ticket.BienSo}."
            );

            return Ok(new { message = $"Đã tham gia thực hiện cùng phiếu {ticket.BienSo}!" });
        }
        finally
        {
            ticketLock.Release();
        }
    }

    public class UpdatePickerItemsRequest
    {
        public List<UpdatePickerItemDto> Items { get; set; } = new();
    }

    public class UpdatePickerItemDto
    {
        public int Id { get; set; }
        public string? ViTriThucTe { get; set; }
        public int? SoLuongThucTe { get; set; }
    }

    [HttpPut("{id}/items")]
    public async Task<IActionResult> UpdateItems(int id, [FromBody] UpdatePickerItemsRequest req)
    {
        var ticket = await _context.PickerTickets
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return NotFound(new { message = "Không tìm thấy phiếu." });
        if (ticket.Status == "Completed")
            return BadRequest(new { message = "Phiếu đã hoàn thành, không thể chỉnh sửa." });

        foreach (var dto in req.Items)
        {
            var item = ticket.Items.FirstOrDefault(i => i.Id == dto.Id);
            if (item != null)
            {
                item.ViTriThucTe = (dto.ViTriThucTe ?? string.Empty).Trim();
                item.SoLuongThucTe = dto.SoLuongThucTe;
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã lưu tiến độ thực hiện." });
    }

    public class ConfirmProgressRequest
    {
        public string? ConfirmedByMnv { get; set; }
        public string? ConfirmedByName { get; set; }
        public List<ConfirmProgressEntryDto> Entries { get; set; } = new();
    }

    public class ConfirmProgressEntryDto
    {
        public int PickerTicketItemId { get; set; }
        public string? ViTriThucTe { get; set; }
        public int SoLuong { get; set; }
    }

    private static void RecalculateItemAggregates(PickerTicket ticket)
    {
        foreach (var item in ticket.Items)
        {
            var itemLogs = ticket.ConfirmLogs
                .Where(c => c.PickerTicketItemId == item.Id)
                .OrderBy(c => c.ConfirmedAt)
                .ToList();

            var totalConfirmed = itemLogs.Sum(c => c.SoLuongDaCau);
            item.SoLuongThucTe = totalConfirmed > 0 ? totalConfirmed : null;
            item.ViTriThucTe = string.Join(", ", itemLogs
                .Select(c => c.ViTriThucTe.Trim())
                .Where(v => !string.IsNullOrEmpty(v))
                .Distinct(StringComparer.OrdinalIgnoreCase));
        }
    }

    [HttpPost("{id}/confirm-progress")]
    public async Task<IActionResult> ConfirmProgress(int id, [FromBody] ConfirmProgressRequest req)
    {
        if (req?.Entries == null || req.Entries.Count == 0)
            return BadRequest(new { message = "Vui lòng nhập ít nhất 1 dòng hàng (số lượng > 0 và vị trí đã xếp) để xác nhận tiến trình." });

        var ticketLock = _realtime.GetTicketLock(id);
        await ticketLock.WaitAsync();
        try
        {
            var ticket = await _context.PickerTickets
                .Include(t => t.Items)
                .Include(t => t.ConfirmLogs)
                .Include(t => t.Participants)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound(new { message = "Không tìm thấy phiếu." });
            if (ticket.Status == "Completed")
                return BadRequest(new { message = "Phiếu đã hoàn thành, không thể xác nhận thêm." });

            var validLayoutLocations = await _context.Layoutkhos
                .AsNoTracking()
                .Where(l => l.KhohangId == ticket.KhohangId
                         && l.ElementType != "line"
                         && l.ElementType != "text"
                         && !string.IsNullOrEmpty(l.MaLocal))
                .Select(l => l.MaLocal.Trim())
                .ToListAsync();

            var validLayoutMap = validLayoutLocations
                .Where(m => !m.StartsWith("LINE_", StringComparison.OrdinalIgnoreCase))
                .GroupBy(m => m, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var confirmedByItem = ticket.ConfirmLogs
                .GroupBy(c => c.PickerTicketItemId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.SoLuongDaCau));

            var now = DateTime.UtcNow.AddHours(7);
            var confirmedMnv = (req.ConfirmedByMnv ?? ticket.PickerMnv ?? string.Empty).Trim();
            var confirmedName = (req.ConfirmedByName ?? ticket.PickerName ?? string.Empty).Trim();
            var displayName = string.IsNullOrWhiteSpace(confirmedName) ? confirmedMnv : confirmedName;
            var addedLogs = new List<PickerTicketConfirmLog>();

            foreach (var entry in req.Entries)
            {
                var item = ticket.Items.FirstOrDefault(i => i.Id == entry.PickerTicketItemId);
                if (item == null)
                    return BadRequest(new { message = $"Không tìm thấy dòng hàng #{entry.PickerTicketItemId} trên phiếu." });

                var viTri = (entry.ViTriThucTe ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(viTri))
                    return BadRequest(new { message = $"Vui lòng nhập vị trí đã xếp cho sản phẩm {item.MaSanPham}." });

                if (validLayoutMap.Count > 0)
                {
                    if (!validLayoutMap.TryGetValue(viTri, out var canonicalViTri))
                    {
                        return BadRequest(new { message = $"Vị trí '{viTri}' không tồn tại trong Layout kho! Vui lòng chọn vị trí hợp lệ theo sơ đồ kho." });
                    }
                    viTri = canonicalViTri;
                }

                if (entry.SoLuong <= 0)
                    return BadRequest(new { message = $"Số lượng xác nhận của sản phẩm {item.MaSanPham} phải lớn hơn 0." });

                var alreadyConfirmed = confirmedByItem.TryGetValue(item.Id, out var cVal) ? cVal : 0;
                var remaining = item.SoLuongYeuCau - alreadyConfirmed;
                if (remaining <= 0)
                    return BadRequest(new { message = $"Sản phẩm {item.MaSanPham} (vị trí {item.ViTriYeuCau}) đã được cẩu và xác nhận đủ số lượng bởi người thực hiện cùng!" });

                if (entry.SoLuong > remaining)
                    return BadRequest(new { message = $"Sản phẩm {item.MaSanPham}: số lượng xác nhận ({entry.SoLuong}) vượt quá số lượng còn lại hiện tại ({remaining}) — có thể người thực hiện cùng vừa xác nhận trước đó." });

                confirmedByItem[item.Id] = alreadyConfirmed + entry.SoLuong;

                var log = new PickerTicketConfirmLog
                {
                    PickerTicketId = ticket.Id,
                    PickerTicketItemId = item.Id,
                    MaSanPham = item.MaSanPham,
                    TenSanPham = item.TenSanPham,
                    ViTriYeuCau = item.ViTriYeuCau,
                    ViTriThucTe = viTri,
                    NgaySanXuat = item.NgaySanXuat,
                    SoLuongDaCau = entry.SoLuong,
                    DonViTinh = item.DonViTinh,
                    ConfirmedByMnv = confirmedMnv,
                    ConfirmedByName = displayName,
                    ConfirmedAt = now
                };

                ticket.ConfirmLogs.Add(log);
                addedLogs.Add(log);
            }

            RecalculateItemAggregates(ticket);
            await _context.SaveChangesAsync();

            var totalRemaining = ticket.Items.Sum(i =>
            {
                var confirmed = confirmedByItem.TryGetValue(i.Id, out var v) ? v : 0;
                return Math.Max(0, i.SoLuongYeuCau - confirmed);
            });

            var totalAddedQty = addedLogs.Sum(l => l.SoLuongDaCau);
            var unitLabel = addedLogs.FirstOrDefault()?.DonViTinh;
            _realtime.Publish(
                ticket.KhohangId,
                ticket.Id,
                "confirm",
                ticket.BienSo,
                confirmedMnv,
                displayName,
                $"{displayName} vừa xác nhận cẩu {totalAddedQty} {(string.IsNullOrWhiteSpace(unitLabel) ? "đơn vị" : unitLabel)} (phiếu {ticket.BienSo}, còn lại {totalRemaining})."
            );

            return Ok(new
            {
                message = totalRemaining == 0
                    ? $"Đã xác nhận {addedLogs.Count} mục hàng. Toàn bộ hàng trên phiếu đã cẩu hết, có thể bấm Xác nhận hoàn thành!"
                    : $"Đã xác nhận tiến trình {addedLogs.Count} mục hàng và chuyển xuống phần đã cẩu.",
                confirmedCount = addedLogs.Count,
                totalRemaining
            });
        }
        finally
        {
            ticketLock.Release();
        }
    }

    [HttpDelete("{id}/confirm-logs/{logId}")]
    public async Task<IActionResult> DeleteConfirmLog(int id, int logId, [FromQuery] string? actorMnv = null, [FromQuery] string? actorName = null)
    {
        var ticketLock = _realtime.GetTicketLock(id);
        await ticketLock.WaitAsync();
        try
        {
            var ticket = await _context.PickerTickets
                .Include(t => t.Items)
                .Include(t => t.ConfirmLogs)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound(new { message = "Không tìm thấy phiếu." });
            if (ticket.Status == "Completed")
                return BadRequest(new { message = "Phiếu đã hoàn thành, không thể hoàn lại mục đã cẩu." });

            var log = ticket.ConfirmLogs.FirstOrDefault(c => c.Id == logId);
            if (log == null) return NotFound(new { message = "Không tìm thấy mục đã cẩu cần hoàn lại." });

            var undoneQty = log.SoLuongDaCau;
            var undoneSp = log.MaSanPham;
            ticket.ConfirmLogs.Remove(log);
            _context.PickerTicketConfirmLogs.Remove(log);
            RecalculateItemAggregates(ticket);

            await _context.SaveChangesAsync();

            var displayActor = string.IsNullOrWhiteSpace(actorName) ? (actorMnv ?? "Lái xe nâng") : actorName;
            _realtime.Publish(
                ticket.KhohangId,
                ticket.Id,
                "undo",
                ticket.BienSo,
                actorMnv,
                displayActor,
                $"{displayActor} vừa hoàn lại {undoneQty} {undoneSp} về phần hàng còn lại (phiếu {ticket.BienSo})."
            );

            return Ok(new { message = "Đã hoàn lại mục hàng về phần hàng còn lại." });
        }
        finally
        {
            ticketLock.Release();
        }
    }

    public class CompletePickerTicketRequest
    {
        public string? CompletedByMnv { get; set; }
        public string? CompletedByName { get; set; }
    }

    [HttpPost("{id}/complete")]
    public async Task<IActionResult> CompleteTicket(int id, [FromBody] CompletePickerTicketRequest? req = null)
    {
        var ticketLock = _realtime.GetTicketLock(id);
        await ticketLock.WaitAsync();
        try
        {
            var ticket = await _context.PickerTickets
                .Include(t => t.Items)
                .Include(t => t.ConfirmLogs)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null) return NotFound(new { message = "Không tìm thấy phiếu." });
            if (ticket.Status == "Completed")
                return BadRequest(new { message = "Phiếu đã hoàn thành trước đó." });

            if (!ticket.Items.Any())
                return BadRequest(new { message = "Phiếu không có dòng hàng nào." });

            var confirmByItem = ticket.ConfirmLogs
                .GroupBy(c => c.PickerTicketItemId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.SoLuongDaCau));

            var remainingItems = ticket.Items
                .Select(i => new
                {
                    Item = i,
                    Remaining = Math.Max(0, i.SoLuongYeuCau - (confirmByItem.TryGetValue(i.Id, out var cVal) ? cVal : 0))
                })
                .Where(x => x.Remaining > 0)
                .ToList();

            if (remainingItems.Any() || !ticket.ConfirmLogs.Any())
            {
                var totalRemaining = remainingItems.Sum(x => x.Remaining);
                return BadRequest(new
                {
                    message = $"Chưa thể hoàn thành phiếu! Vẫn còn {remainingItems.Count} dòng hàng ({totalRemaining} đơn vị) chưa cẩu và xác nhận hết."
                });
            }

            RecalculateItemAggregates(ticket);
            ticket.Status = "Completed";
            ticket.CompletedAt = DateTime.UtcNow.AddHours(7);
            await _context.SaveChangesAsync();

            var actorMnv = (req?.CompletedByMnv ?? ticket.PickerMnv ?? string.Empty).Trim();
            var actorName = string.IsNullOrWhiteSpace(req?.CompletedByName) ? (string.IsNullOrWhiteSpace(actorMnv) ? ticket.PickerName : actorMnv) : req!.CompletedByName!.Trim();
            _realtime.Publish(
                ticket.KhohangId,
                ticket.Id,
                "complete",
                ticket.BienSo,
                actorMnv,
                actorName,
                $"{actorName} vừa xác nhận hoàn thành phiếu {ticket.BienSo}!"
            );

            return Ok(new { message = "Đã hoàn thành phiếu cẩu hàng!" });
        }
        finally
        {
            ticketLock.Release();
        }
    }

    [HttpGet("report")]
    public async Task<IActionResult> GetPickerReport(
        [FromQuery] int? khohangId,
        [FromQuery] string? fromDate,
        [FromQuery] string? toDate,
        [FromQuery] string? bienSo,
        [FromQuery] string? sanPham,
        [FromQuery] string? pickerMnv,
        [FromQuery] string? ticketCategory)
    {
        var today = DateTime.UtcNow.AddHours(7).Date;
        var parsedFrom = DateTime.TryParse(fromDate, out var f) ? f.Date : today;
        var parsedTo = DateTime.TryParse(toDate, out var t) ? t.Date : today;
        if (parsedTo < parsedFrom) (parsedFrom, parsedTo) = (parsedTo, parsedFrom);

        var startInclusive = parsedFrom;
        var endExclusive = parsedTo.AddDays(1);

        var logsQuery = _context.PickerTicketConfirmLogs
            .AsNoTracking()
            .Include(c => c.PickerTicket)
            .Where(c => c.ConfirmedAt >= startInclusive && c.ConfirmedAt < endExclusive);

        if (khohangId.HasValue)
        {
            logsQuery = logsQuery.Where(c => c.PickerTicket != null && c.PickerTicket.KhohangId == khohangId.Value);
        }

        var rawLogs = await logsQuery
            .OrderByDescending(c => c.ConfirmedAt)
            .ThenByDescending(c => c.Id)
            .ToListAsync();

        var sanphams = await _context.Sanphams
            .AsNoTracking()
            .Where(s => !khohangId.HasValue || s.KhohangId == khohangId.Value)
            .ToListAsync();
        var sanphamMap = sanphams
            .GroupBy(s => s.MaSanPham, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        // Danh sách lái xe nâng có phát sinh trong khoảng ngày (cho dropdown lọc)
        var allDrivers = rawLogs
            .Select(c => new
            {
                mnv = string.IsNullOrWhiteSpace(c.ConfirmedByMnv) ? (c.PickerTicket?.PickerMnv ?? "") : c.ConfirmedByMnv,
                name = string.IsNullOrWhiteSpace(c.ConfirmedByName) ? (c.PickerTicket?.PickerName ?? c.ConfirmedByMnv) : c.ConfirmedByName
            })
            .Where(d => !string.IsNullOrWhiteSpace(d.mnv))
            .GroupBy(d => d.mnv, StringComparer.OrdinalIgnoreCase)
            .Select(g => new { pickerMnv = g.Key, pickerName = g.First().name })
            .OrderBy(d => d.pickerName)
            .ToList();

        var bienSoQ = (bienSo ?? string.Empty).Trim();
        var spQ = (sanPham ?? string.Empty).Trim();
        var driverQ = (pickerMnv ?? string.Empty).Trim();
        var catQ = (ticketCategory ?? string.Empty).Trim().ToLowerInvariant();

        var filtered = rawLogs.Where(c =>
        {
            var tk = c.PickerTicket;
            if (!string.IsNullOrEmpty(catQ) && catQ != "all")
            {
                if (ResolveTicketCategory(tk?.TicketType) != catQ) return false;
            }
            if (!string.IsNullOrEmpty(bienSoQ))
            {
                if (!(tk?.BienSo ?? string.Empty).Contains(bienSoQ, StringComparison.OrdinalIgnoreCase)) return false;
            }
            if (!string.IsNullOrEmpty(spQ))
            {
                var matchMa = (c.MaSanPham ?? string.Empty).Contains(spQ, StringComparison.OrdinalIgnoreCase);
                var matchTen = (c.TenSanPham ?? string.Empty).Contains(spQ, StringComparison.OrdinalIgnoreCase);
                if (!matchMa && !matchTen) return false;
            }
            if (!string.IsNullOrEmpty(driverQ) && !driverQ.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                var logMnv = string.IsNullOrWhiteSpace(c.ConfirmedByMnv) ? (tk?.PickerMnv ?? "") : c.ConfirmedByMnv;
                if (!logMnv.Equals(driverQ, StringComparison.OrdinalIgnoreCase)) return false;
            }
            return true;
        }).ToList();

        var details = filtered.Select(c =>
        {
            var tk = c.PickerTicket;
            sanphamMap.TryGetValue(c.MaSanPham ?? "", out var sp);
            var dl = sp?.DinhLuong ?? 0;
            var (soCS, soPallet) = ComputeCsAndPallet(c.SoLuongDaCau, dl, c.DonViTinh, sp?.LoaiSanPham);
            var mnv = string.IsNullOrWhiteSpace(c.ConfirmedByMnv) ? (tk?.PickerMnv ?? "") : c.ConfirmedByMnv;
            var name = string.IsNullOrWhiteSpace(c.ConfirmedByName) ? (tk?.PickerName ?? mnv) : c.ConfirmedByName;
            var tType = tk?.TicketType ?? "";

            return new
            {
                id = c.Id,
                pickerTicketId = c.PickerTicketId,
                ngay = c.ConfirmedAt.ToString("yyyy-MM-dd"),
                confirmedAt = c.ConfirmedAt,
                bienSo = tk?.BienSo ?? "",
                ticketType = tType,
                ticketCategory = ResolveTicketCategory(tType),
                ticketTypeLabel = GetTicketTypeLabel(tType),
                ticketStatus = tk?.Status ?? "",
                pickerMnv = mnv,
                pickerName = name,
                maSanPham = c.MaSanPham,
                tenSanPham = c.TenSanPham,
                ngaySanXuat = c.NgaySanXuat,
                viTriYeuCau = c.ViTriYeuCau,
                viTriThucTe = c.ViTriThucTe,
                soCS,
                soPallet,
                dinhLuong = dl,
                donViTinh = c.DonViTinh
            };
        }).ToList();

        var byDate = details
            .GroupBy(d => d.ngay)
            .Select(g => new
            {
                ngay = g.Key,
                totalCS = g.Sum(x => x.soCS),
                totalPallets = Math.Round(g.Sum(x => x.soPallet), 2),
                ticketCount = g.Select(x => x.pickerTicketId).Distinct().Count(),
                confirmCount = g.Count()
            })
            .OrderByDescending(x => x.ngay)
            .ToList();

        var byDriver = details
            .GroupBy(d => new { d.pickerMnv, d.pickerName })
            .Select(g => new
            {
                pickerMnv = g.Key.pickerMnv,
                pickerName = g.Key.pickerName,
                totalCS = g.Sum(x => x.soCS),
                totalPallets = Math.Round(g.Sum(x => x.soPallet), 2),
                ticketCount = g.Select(x => x.pickerTicketId).Distinct().Count(),
                confirmCount = g.Count()
            })
            .OrderByDescending(x => x.totalCS)
            .ToList();

        var byVehicle = details
            .GroupBy(d => new { d.bienSo, d.ticketType, d.ticketTypeLabel, d.ticketCategory })
            .Select(g => new
            {
                bienSo = g.Key.bienSo,
                ticketType = g.Key.ticketType,
                ticketTypeLabel = g.Key.ticketTypeLabel,
                ticketCategory = g.Key.ticketCategory,
                totalCS = g.Sum(x => x.soCS),
                totalPallets = Math.Round(g.Sum(x => x.soPallet), 2),
                confirmCount = g.Count()
            })
            .OrderByDescending(x => x.totalCS)
            .ToList();

        var byProduct = details
            .GroupBy(d => new { d.maSanPham, d.tenSanPham, d.dinhLuong, d.donViTinh })
            .Select(g => new
            {
                maSanPham = g.Key.maSanPham,
                tenSanPham = g.Key.tenSanPham,
                dinhLuong = g.Key.dinhLuong,
                donViTinh = g.Key.donViTinh,
                totalCS = g.Sum(x => x.soCS),
                totalPallets = Math.Round(g.Sum(x => x.soPallet), 2),
                confirmCount = g.Count()
            })
            .OrderByDescending(x => x.totalCS)
            .ToList();

        return Ok(new
        {
            fromDate = parsedFrom.ToString("yyyy-MM-dd"),
            toDate = parsedTo.ToString("yyyy-MM-dd"),
            summary = new
            {
                totalCS = details.Sum(x => x.soCS),
                totalPallets = Math.Round(details.Sum(x => x.soPallet), 2),
                totalConfirmations = details.Count,
                totalTickets = details.Select(x => x.pickerTicketId).Distinct().Count(),
                uniqueDrivers = details.Select(x => x.pickerMnv).Where(m => !string.IsNullOrEmpty(m)).Distinct(StringComparer.OrdinalIgnoreCase).Count()
            },
            drivers = allDrivers,
            byDate,
            byDriver,
            byVehicle,
            byProduct,
            details
        });
    }
}
