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
}
