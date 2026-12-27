using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Helpers;
using SaleManagerApi.Models;
using SaleManagerApi.Services;

namespace SaleManagerApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PhatSinhSanPhamsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly InventoryUpdateService _inventoryService;

    public PhatSinhSanPhamsController(AppDbContext context, InventoryUpdateService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }

    private async Task<Sanpham?> GetSanphamAsync(string? maSanPham, int? khohangId)
    {
        if (string.IsNullOrWhiteSpace(maSanPham)) return null;

        if (khohangId.HasValue)
        {
            var inKho = await _context.Sanphams.FirstOrDefaultAsync(p =>
                p.MaSanPham == maSanPham && p.KhohangId == khohangId.Value);
            if (inKho != null) return inKho;
        }

        return await _context.Sanphams.FirstOrDefaultAsync(p => p.MaSanPham == maSanPham);
    }

    [HttpGet("ByDateAndKhohang")]
    public async Task<IActionResult> GetByDateAndKhohang([FromQuery] int khohangId, [FromQuery] string date)
    {
        if (!DateTime.TryParse(date, out var parsedDate))
        {
            return BadRequest(new { message = "Ngày không hợp lệ" });
        }
        
        var targetDate = DateTime.SpecifyKind(parsedDate.Date, DateTimeKind.Utc);
        var nextDate = targetDate.AddDays(1);

        var data = await _context.PhatSinhSanPhams
            .Where(p => p.KhohangId == khohangId && p.ThoiGian >= targetDate && p.ThoiGian < nextDate)
            .OrderByDescending(p => p.ThoiGian)
            .ToListAsync();

        return Ok(data);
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

    [HttpGet("BySothe")]
    public async Task<IActionResult> GetBySothe(
        [FromQuery] string sothe,
        [FromQuery] string? loai,
        [FromQuery] Guid? xeId = null,
        [FromQuery] string? ticketType = null)
    {
        IQueryable<PhatSinhSanPham> query;

        if (xeId.HasValue)
        {
            var dt = await _context.Danhsachxetrongkhos.FindAsync(xeId.Value);
            if (dt != null)
            {
                var nextDt = await _context.Danhsachxetrongkhos
                    .Where(d => d.Sothe == dt.Sothe && d.GioDangKy > dt.GioDangKy)
                    .OrderBy(d => d.GioDangKy)
                    .FirstOrDefaultAsync();

                query = _context.PhatSinhSanPhams
                    .Where(p => p.Sothe == dt.Sothe
                             && p.ThoiGian >= dt.GioDangKy
                             && (nextDt == null || p.ThoiGian < nextDt.GioDangKy)
                             && (!dt.KhohangId.HasValue || p.KhohangId == dt.KhohangId.Value));
            }
            else
            {
                var todayFallback = DateTime.UtcNow.AddHours(7).Date;
                var tomorrowFallback = todayFallback.AddDays(1);
                query = _context.PhatSinhSanPhams
                    .Where(p => p.Sothe == sothe && p.ThoiGian >= todayFallback && p.ThoiGian < tomorrowFallback);
            }
        }
        else
        {
            var today = DateTime.UtcNow.AddHours(7).Date;
            var tomorrow = today.AddDays(1);
            query = _context.PhatSinhSanPhams
                .Where(p => p.Sothe == sothe && p.ThoiGian >= today && p.ThoiGian < tomorrow);
        }

        var list = await query
            .OrderBy(p => p.MaSanPham).ThenBy(p => p.ViTri)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(ticketType))
        {
            var normalized = ticketType.Trim().ToLowerInvariant();
            list = normalized switch
            {
                "xuat" => list.Where(p => p.LoaiPhatSinh == "Xuất").ToList(),
                "nhap" => list.Where(p => p.LoaiPhatSinh == "Nhập" && !IsVoLoai(p.LoaiNhapXuat) && !IsTraVeLoai(p.LoaiNhapXuat)).ToList(),
                "vo" => list.Where(p => IsVoLoai(p.LoaiNhapXuat)).ToList(),
                "trave" => list.Where(p => IsTraVeLoai(p.LoaiNhapXuat)).ToList(),
                _ => list
            };
        }
        else if (!string.IsNullOrEmpty(loai))
        {
            list = list.Where(p => p.LoaiPhatSinh == loai).ToList();
        }

        return Ok(list);
    }

    [HttpPost("XuatKho")]
    public async Task<IActionResult> XuatKho([FromBody] PhatSinhSanPham request)
    {
        var result = await _inventoryService.ProcessNewPhatSinhAsync(
            request,
            "Xuất",
            request.TenNhanVien ?? request.User,
            rejectOnValidationFail: true);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message, data = result.PhatSinh });
        }

        return Ok(new { message = "Xuất kho thành công.", data = result.PhatSinh });
    }

    [HttpPost("NhapKho")]
    public async Task<IActionResult> NhapKho([FromBody] PhatSinhSanPham request)
    {
        var result = await _inventoryService.ProcessNewPhatSinhAsync(
            request,
            "Nhập",
            request.TenNhanVien ?? request.User,
            rejectOnValidationFail: true);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message, data = result.PhatSinh });
        }

        return Ok(new { message = "Nhập kho thành công.", data = result.PhatSinh });
    }

    [HttpGet("UpdateReport")]
    public async Task<IActionResult> GetUpdateReport(
        [FromQuery] int khohangId,
        [FromQuery] string fromDate,
        [FromQuery] string toDate)
    {
        if (!DateTime.TryParse(fromDate, out var parsedFrom) || !DateTime.TryParse(toDate, out var parsedTo))
        {
            return BadRequest(new { message = "Khoảng ngày không hợp lệ." });
        }

        var report = await _inventoryService.GetUpdateReportAsync(khohangId, parsedFrom, parsedTo);
        return Ok(report);
    }

    [HttpGet("History/{id}")]
    public async Task<IActionResult> GetUpdateHistoryByPhatSinh(int id)
    {
        var histories = await _context.TonKhoUpdateHistories
            .AsNoTracking()
            .Where(h => h.PhatSinhSanPhamId == id)
            .OrderByDescending(h => h.ThoiGian)
            .ThenByDescending(h => h.Id)
            .ToListAsync();

        return Ok(histories);
    }

    [HttpPost("Reupdate/{id}")]
    public async Task<IActionResult> Reupdate(int id, [FromQuery] string? nguoiThucHien = null)
    {
        var result = await _inventoryService.ReupdatePhatSinhAsync(id, nguoiThucHien);
        if (!result.Success)
        {
            return BadRequest(new { message = result.Message, data = result.PhatSinh, history = result.History });
        }

        return Ok(new { message = result.Message, data = result.PhatSinh, history = result.History });
    }

    [HttpGet("BaoCaoNhapXuatFilterOptions")]
    public async Task<IActionResult> GetBaoCaoNhapXuatFilterOptions()
    {
        var khohangs = await _context.Khohangs
            .AsNoTracking()
            .OrderBy(k => k.TenKho)
            .Select(k => new { k.Id, k.TenKho })
            .ToListAsync();

        var sanphamsRaw = await _context.Sanphams
            .AsNoTracking()
            .OrderBy(s => s.MaSanPham)
            .Select(s => new { s.MaSanPham, s.TenSanPham, s.LoaiSanPham, s.DonViTinh })
            .ToListAsync();

        var sanphams = sanphamsRaw
            .Where(s => !string.IsNullOrWhiteSpace(s.MaSanPham))
            .GroupBy(s => s.MaSanPham.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .OrderBy(s => s.MaSanPham)
            .ToList();

        var soXes = await _context.Danhsachxetrongkhos
            .AsNoTracking()
            .Where(x => x.BienSo != null && x.BienSo != "")
            .Select(x => x.BienSo!.Trim().ToUpper())
            .Distinct()
            .OrderBy(b => b)
            .ToListAsync();

        return Ok(new
        {
            khohangs,
            sanphams,
            soXes
        });
    }

    private static bool IsReturnOrVoLoai(string? loaiNhapXuat)
    {
        if (string.IsNullOrWhiteSpace(loaiNhapXuat)) return false;
        var v = loaiNhapXuat.Trim();
        return v.Contains("trả về", StringComparison.OrdinalIgnoreCase)
            || v.Contains("đổi 1-1", StringComparison.OrdinalIgnoreCase)
            || v.Contains("xuất nhầm", StringComparison.OrdinalIgnoreCase)
            || v.Contains("hàng lỗi", StringComparison.OrdinalIgnoreCase)
            || v.Contains("vỏ", StringComparison.OrdinalIgnoreCase);
    }

    private static (string TransferOut, string Sto) SplitTransferOutAndSto(string? combined)
    {
        if (string.IsNullOrWhiteSpace(combined)) return (string.Empty, string.Empty);
        var parts = combined.Split(" - ", 2, StringSplitOptions.TrimEntries);
        if (parts.Length == 2) return (parts[0], parts[1]);
        return (string.Empty, combined.Trim());
    }

    [HttpGet("BaoCaoNhapXuat")]
    public async Task<IActionResult> GetBaoCaoNhapXuat(
        [FromQuery] string reportType,
        [FromQuery] string fromDate,
        [FromQuery] string toDate,
        [FromQuery] string? khohangIds = null,
        [FromQuery] string? maSanPhams = null,
        [FromQuery] string? soXe = null)
    {
        if (string.IsNullOrWhiteSpace(reportType))
        {
            return BadRequest(new { message = "Vui lòng chọn loại báo cáo." });
        }

        if (!DateTime.TryParse(fromDate, out var parsedFrom) || !DateTime.TryParse(toDate, out var parsedTo))
        {
            return BadRequest(new { message = "Khoảng thời gian không hợp lệ." });
        }

        var normalizedType = reportType.Trim().ToLowerInvariant();
        bool isXuatReport = normalizedType is "xuat-khach-hang" or "xuat-trung-chuyen";
        bool isNhapReport = normalizedType is "nhap-khach-hang" or "nhap-trung-chuyen";
        if (!isXuatReport && !isNhapReport)
        {
            return BadRequest(new { message = "Loại báo cáo không hợp lệ." });
        }

        var start = DateTime.SpecifyKind(parsedFrom.Date, DateTimeKind.Utc);
        var end = DateTime.SpecifyKind(parsedTo.Date.AddDays(1), DateTimeKind.Utc);
        if (end <= start)
        {
            return BadRequest(new { message = "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu." });
        }

        var selectedKhoIds = new HashSet<int>();
        if (!string.IsNullOrWhiteSpace(khohangIds))
        {
            foreach (var part in khohangIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (int.TryParse(part, out var id)) selectedKhoIds.Add(id);
            }
        }

        var selectedProductCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(maSanPhams))
        {
            foreach (var part in maSanPhams.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                selectedProductCodes.Add(part);
            }
        }

        var targetLoaiPhatSinh = isXuatReport ? "Xuất" : "Nhập";

        var query = _context.PhatSinhSanPhams
            .AsNoTracking()
            .Where(p => p.ThoiGian >= start && p.ThoiGian < end && p.LoaiPhatSinh == targetLoaiPhatSinh);

        if (selectedKhoIds.Count > 0)
        {
            query = query.Where(p => p.KhohangId.HasValue && selectedKhoIds.Contains(p.KhohangId.Value));
        }

        var rawList = await query
            .OrderBy(p => p.ThoiGian)
            .ThenBy(p => p.Id)
            .ToListAsync();

        if (selectedProductCodes.Count > 0)
        {
            rawList = rawList
                .Where(p => !string.IsNullOrWhiteSpace(p.MaSanPham) && selectedProductCodes.Contains(p.MaSanPham.Trim()))
                .ToList();
        }

        // Phân loại báo cáo theo LoaiPhatSinh, LoaiNhapXuat và chứng từ (SoSTO / SoShipment)
        var filteredPhatSinhs = rawList.Where(p =>
        {
            var loai = p.LoaiNhapXuat?.Trim() ?? string.Empty;
            bool hasSto = !string.IsNullOrWhiteSpace(p.SoSTO);
            bool hasShipment = !string.IsNullOrWhiteSpace(p.SoShipment);

            return normalizedType switch
            {
                "xuat-trung-chuyen" =>
                    string.Equals(loai, "Xuất trung chuyển", StringComparison.OrdinalIgnoreCase)
                    || hasSto,
                "xuat-khach-hang" =>
                    !string.Equals(loai, "Xuất trung chuyển", StringComparison.OrdinalIgnoreCase)
                    && !hasSto,
                "nhap-khach-hang" =>
                    IsReturnOrVoLoai(loai)
                    || (!string.Equals(loai, "Nhập trung chuyển", StringComparison.OrdinalIgnoreCase) && hasShipment && !hasSto),
                "nhap-trung-chuyen" =>
                    !IsReturnOrVoLoai(loai)
                    && (string.Equals(loai, "Nhập trung chuyển", StringComparison.OrdinalIgnoreCase) || hasSto || !hasShipment),
                _ => false
            };
        }).ToList();

        var khohangMap = await _context.Khohangs
            .AsNoTracking()
            .ToDictionaryAsync(k => k.Id, k => k.TenKho);

        var allSanphams = await _context.Sanphams
            .AsNoTracking()
            .ToListAsync();
        var sanphamByCodeAndKho = allSanphams
            .GroupBy(s => s.MaSanPham, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        var distinctSothes = filteredPhatSinhs
            .Where(p => !string.IsNullOrWhiteSpace(p.Sothe))
            .Select(p => p.Sothe!.Trim())
            .Distinct()
            .ToList();

        var vehicleWindowStart = start.AddDays(-2);
        var vehicleWindowEnd = end.AddDays(1);

        var xeRecords = distinctSothes.Count > 0
            ? await _context.Danhsachxetrongkhos
                .AsNoTracking()
                .Where(x => distinctSothes.Contains(x.Sothe)
                         && x.GioDangKy >= vehicleWindowStart
                         && x.GioDangKy < vehicleWindowEnd)
                .OrderBy(x => x.GioDangKy)
                .ToListAsync()
            : new List<Danhsachxetrongkho>();

        var xeBySothe = xeRecords
            .GroupBy(x => x.Sothe)
            .ToDictionary(g => g.Key, g => g.ToList());

        var chungTuRecords = distinctSothes.Count > 0
            ? await _context.ChungTuVaoKhos
                .AsNoTracking()
                .Where(c => distinctSothes.Contains(c.Sothe)
                         && c.NgayDangKy >= vehicleWindowStart
                         && c.NgayDangKy < vehicleWindowEnd)
                .OrderByDescending(c => c.NgayDangKy)
                .ToListAsync()
            : new List<ChungTuVaoKho>();

        var chungTuBySothe = chungTuRecords
            .GroupBy(c => c.Sothe)
            .ToDictionary(g => g.Key, g => g.ToList());

        var soXeFilter = (soXe ?? string.Empty).Trim();
        bool hasSoXeFilter = !string.IsNullOrWhiteSpace(soXeFilter)
            && !string.Equals(soXeFilter, "all", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(soXeFilter, "tất cả", StringComparison.OrdinalIgnoreCase);

        var todayVn = InventoryUpdateService.NowVn().Date;
        var rows = new List<object>();
        long totalSoLuongThung = 0;
        long totalSoThungThucTe = 0;
        var distinctDocs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var ps in filteredPhatSinhs)
        {
            Danhsachxetrongkho? matchedXe = null;
            if (!string.IsNullOrWhiteSpace(ps.Sothe) && xeBySothe.TryGetValue(ps.Sothe.Trim(), out var xeList))
            {
                matchedXe = xeList
                    .Where(x => !ps.ThoiGian.HasValue || x.GioDangKy <= ps.ThoiGian.Value.AddMinutes(5))
                    .OrderByDescending(x => x.GioDangKy)
                    .FirstOrDefault()
                    ?? xeList.OrderBy(x => Math.Abs(((ps.ThoiGian ?? x.GioDangKy) - x.GioDangKy).TotalMinutes)).FirstOrDefault();
            }

            string bienSo = matchedXe?.BienSo?.Trim() ?? string.Empty;
            if (hasSoXeFilter)
            {
                bool matchBienSo = !string.IsNullOrWhiteSpace(bienSo)
                    && bienSo.Contains(soXeFilter, StringComparison.OrdinalIgnoreCase);
                bool matchSothe = !string.IsNullOrWhiteSpace(ps.Sothe)
                    && ps.Sothe.Contains(soXeFilter, StringComparison.OrdinalIgnoreCase);
                if (!matchBienSo && !matchSothe) continue;
            }

            ChungTuVaoKho? matchedCt = null;
            if (!string.IsNullOrWhiteSpace(ps.Sothe) && chungTuBySothe.TryGetValue(ps.Sothe.Trim(), out var ctList))
            {
                if (!string.IsNullOrWhiteSpace(ps.SoShipment))
                {
                    matchedCt = ctList.FirstOrDefault(c =>
                        string.Equals(c.SoShipment?.Trim(), ps.SoShipment.Trim(), StringComparison.OrdinalIgnoreCase));
                }
                if (matchedCt == null && !string.IsNullOrWhiteSpace(ps.SoSTO))
                {
                    var (toPart, stoPart) = SplitTransferOutAndSto(ps.SoSTO);
                    matchedCt = ctList.FirstOrDefault(c =>
                        (!string.IsNullOrWhiteSpace(stoPart) && string.Equals(c.SoSTO?.Trim(), stoPart, StringComparison.OrdinalIgnoreCase))
                        || (!string.IsNullOrWhiteSpace(toPart) && string.Equals(c.SoTransferOut?.Trim(), toPart, StringComparison.OrdinalIgnoreCase)));
                }
            }

            var (splitTo, splitSto) = SplitTransferOutAndSto(ps.SoSTO);
            string soPhieuXuat = !string.IsNullOrWhiteSpace(matchedCt?.SoTransferOut) ? matchedCt.SoTransferOut.Trim() : splitTo;
            string soPO = !string.IsNullOrWhiteSpace(matchedCt?.SoSTO) ? matchedCt.SoSTO.Trim() : splitSto;
            string soShipment = ps.SoShipment?.Trim() ?? string.Empty;

            Sanpham? sp = null;
            if (!string.IsNullOrWhiteSpace(ps.MaSanPham) && sanphamByCodeAndKho.TryGetValue(ps.MaSanPham.Trim(), out var spList))
            {
                sp = (ps.KhohangId.HasValue ? spList.FirstOrDefault(s => s.KhohangId == ps.KhohangId.Value) : null) ?? spList.FirstOrDefault();
            }

            int dinhLuong = sp?.DinhLuong > 0 ? sp.DinhLuong.Value : 0;
            int qtyTotal = InventoryQuantityHelper.ComputeTotal(ps.SoLuong, ps.SoLuongChan, ps.SoLuongLe, dinhLuong);

            string tenKho = (ps.KhohangId.HasValue && khohangMap.TryGetValue(ps.KhohangId.Value, out var kName)) ? kName : string.Empty;
            string caLamViec = ps.ThoiGian.HasValue
                ? (ps.ThoiGian.Value.Hour >= 6 && ps.ThoiGian.Value.Hour < 18 ? "CA 1" : "CA 2")
                : string.Empty;

            string kiemTraDate = string.Empty;
            if (ps.HanSuDung.HasValue)
            {
                kiemTraDate = ps.HanSuDung.Value.Date < todayVn ? "Đã hết hạn" : "OK";
            }

            string docKey = !string.IsNullOrWhiteSpace(soShipment)
                ? soShipment
                : (!string.IsNullOrWhiteSpace(ps.SoSTO) ? ps.SoSTO.Trim() : string.Empty);
            if (!string.IsNullOrWhiteSpace(docKey))
            {
                distinctDocs.Add(docKey);
            }

            totalSoLuongThung += qtyTotal;
            totalSoThungThucTe += qtyTotal;

            rows.Add(new
            {
                id = ps.Id,
                ngay = ps.ThoiGian,
                caLamViec,
                dms = matchedCt?.MaKhachHang?.Trim() ?? string.Empty,
                soXe = !string.IsNullOrWhiteSpace(bienSo) ? bienSo : (ps.Sothe ?? string.Empty),
                sothe = ps.Sothe ?? string.Empty,
                nvt = matchedXe?.TenNhaThauVanTai?.Trim() ?? string.Empty,
                nguoiLayLoad = matchedXe?.TenLaiXe?.Trim() ?? string.Empty,
                shipDaTra = string.Empty,
                soShipment,
                soPO,
                soPhieuXuat,
                soPhieuNhap = string.Empty,
                khoXuat = isXuatReport ? tenKho : string.Empty,
                khoNhap = isNhapReport ? tenKho : string.Empty,
                wh = tenKho,
                khohangId = ps.KhohangId,
                maHang = ps.MaSanPham ?? string.Empty,
                tenHang = !string.IsNullOrWhiteSpace(ps.TenSanPham) ? ps.TenSanPham : (sp?.TenSanPham ?? string.Empty),
                ngaySanXuat = ps.NgaySanXuat,
                hanSuDung = ps.HanSuDung,
                soLuongThung = qtyTotal,
                soThungThucTe = qtyTotal,
                donViTinh = ps.DonViTinh ?? sp?.DonViTinh ?? "Thùng",
                viTri = ps.ViTri ?? string.Empty,
                hang11 = !string.IsNullOrWhiteSpace(matchedCt?.LyDoTraVe)
                    ? matchedCt.LyDoTraVe.Trim()
                    : (IsReturnOrVoLoai(ps.LoaiNhapXuat) ? ps.LoaiNhapXuat : string.Empty),
                kiemTraDate,
                loaiPhatSinh = ps.LoaiPhatSinh ?? string.Empty,
                loaiNhapXuat = ps.LoaiNhapXuat ?? string.Empty,
                tenNhanVien = !string.IsNullOrWhiteSpace(ps.TenNhanVien) ? ps.TenNhanVien : (ps.User ?? string.Empty)
            });
        }

        return Ok(new
        {
            reportType = normalizedType,
            fromDate = parsedFrom.ToString("yyyy-MM-dd"),
            toDate = parsedTo.ToString("yyyy-MM-dd"),
            items = rows,
            summary = new
            {
                totalRows = rows.Count,
                totalSoLuongThung,
                totalSoThungThucTe,
                distinctDocuments = distinctDocs.Count
            }
        });
    }
}
