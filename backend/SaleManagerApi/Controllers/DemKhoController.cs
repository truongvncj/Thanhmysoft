using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Helpers;
using SaleManagerApi.Models;
using SaleManagerApi.Services;

namespace SaleManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DemKhoController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly InventoryUpdateService _inventoryService;

    public DemKhoController(AppDbContext context, InventoryUpdateService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }

    [HttpGet("Kho/{khohangId}")]
    public async Task<ActionResult<IEnumerable<PhieuDemKho>>> GetPhieuDemKhos(int khohangId)
    {
        return await _context.PhieuDemKhos
            .Include(p => p.ChiTiets)
            .Where(p => p.KhohangId == khohangId && p.TrangThai != "Bảng tạm")
            .OrderByDescending(p => p.ThoiGianTao)
            .ToListAsync();
    }

    [HttpPost("Create")]
    public async Task<ActionResult<PhieuDemKho>> CreatePhieuDemKho([FromBody] PhieuDemKho phieu)
    {
        if (phieu == null || phieu.ChiTiets == null || !phieu.ChiTiets.Any())
        {
            return BadRequest("Dữ liệu phiếu đếm không hợp lệ.");
        }

        // Tính toán lại chênh lệch cho chắc chắn (Số đếm - Số hiện tại)
        foreach (var ct in phieu.ChiTiets)
        {
            ct.ChenhLechChan = ct.SoDemChan - ct.TonChanHienTai;
            ct.ChenhLechLe = ct.SoDemLe - ct.TonLeHienTai;
            
            // Xóa timestamp offset (chuyển sang UTC format nếu cần)
            if (ct.NgaySanXuat.HasValue)
            {
                ct.NgaySanXuat = DateTime.SpecifyKind(ct.NgaySanXuat.Value, DateTimeKind.Utc);
            }
            if (ct.HanSuDung.HasValue)
            {
                ct.HanSuDung = DateTime.SpecifyKind(ct.HanSuDung.Value, DateTimeKind.Utc);
            }
        }
        
        // Setup timezone
        phieu.ThoiGianTao = DateTime.UtcNow.AddHours(7);

        _context.PhieuDemKhos.Add(phieu);
        await _context.SaveChangesAsync();

        return Ok(phieu);
    }

    [HttpPost("Duyet/{id}")]
    public async Task<IActionResult> DuyetPhieu(int id, [FromQuery] string nguoiDuyet)
    {
        var phieu = await _context.PhieuDemKhos
            .Include(p => p.ChiTiets)
            .FirstOrDefaultAsync(p => p.Id == id);
            
        if (phieu == null) return NotFound("Không tìm thấy phiếu đếm kho.");
        if (phieu.TrangThai != "Chờ duyệt" && !string.IsNullOrEmpty(phieu.TrangThai)) 
            return BadRequest("Phiếu đếm kho đã được duyệt hoặc bị hủy.");

        using var tx = await _context.Database.BeginTransactionAsync();

        phieu.TrangThai = "Duyệt";
        phieu.NguoiDuyet = nguoiDuyet ?? "Hệ thống";
        phieu.ThoiGianDuyet = DateTime.UtcNow.AddHours(7);
        await _context.SaveChangesAsync();

        foreach (var ct in phieu.ChiTiets)
        {
            if (ct.ChenhLechChan == 0 && ct.ChenhLechLe == 0) continue;

            var psp = new PhatSinhSanPham
            {
                KhohangId = phieu.KhohangId,
                MaSanPham = ct.MaSanPham,
                TenSanPham = ct.TenSanPham,
                NgaySanXuat = ct.NgaySanXuat,
                HanSuDung = ct.HanSuDung,
                ViTri = phieu.ViTri,
                SoLuongChan = ct.ChenhLechChan,
                SoLuongLe = ct.ChenhLechLe,
                User = phieu.NguoiDuyet,
                TenNhanVien = phieu.NguoiDuyet,
                SoSTO = $"DK_{phieu.Id}",
                ThoiGian = phieu.ThoiGianDuyet.Value
            };

            await _inventoryService.ProcessNewPhatSinhAsync(
                psp,
                "Đếm kho điều chỉnh",
                phieu.NguoiDuyet,
                rejectOnValidationFail: false);
        }

        await tx.CommitAsync();
        return Ok(new { message = "Duyệt thành công" });
    }

    [HttpPost("KhongDuyet/{id}")]
    public async Task<IActionResult> KhongDuyetPhieu(int id, [FromQuery] string nguoiDuyet)
    {
        var phieu = await _context.PhieuDemKhos.FirstOrDefaultAsync(p => p.Id == id);
        if (phieu == null) return NotFound("Không tìm thấy phiếu đếm kho.");
        if (phieu.TrangThai != "Chờ duyệt" && !string.IsNullOrEmpty(phieu.TrangThai)) 
            return BadRequest("Phiếu đếm kho đã được duyệt hoặc bị hủy.");

        phieu.TrangThai = "Hủy";
        phieu.NguoiDuyet = nguoiDuyet ?? "Hệ thống";
        phieu.ThoiGianDuyet = DateTime.UtcNow.AddHours(7);

        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã hủy phiếu đếm kho" });
    }

    // --- CÁC API CHO BẢNG TẠM ĐẾM KHO (SERVER-SIDE) ---

    [HttpGet("Tam/{khohangId}")]
    public async Task<ActionResult<IEnumerable<PhieuDemKho>>> GetPhieuDemKhoTam(int khohangId)
    {
        return await _context.PhieuDemKhos
            .Include(p => p.ChiTiets)
            .Where(p => p.KhohangId == khohangId && p.TrangThai == "Bảng tạm")
            .OrderBy(p => p.ViTri)
            .ToListAsync();
    }

    [HttpPost("Tam/Save")]
    public async Task<ActionResult<PhieuDemKho>> SavePhieuDemKhoTam([FromBody] PhieuDemKho phieu)
    {
        if (phieu == null || phieu.ChiTiets == null)
            return BadRequest("Dữ liệu không hợp lệ.");

        // Tính toán lại chênh lệch cho chắc chắn (Số đếm - Số hiện tại)
        foreach (var ct in phieu.ChiTiets)
        {
            ct.ChenhLechChan = ct.SoDemChan - ct.TonChanHienTai;
            ct.ChenhLechLe = ct.SoDemLe - ct.TonLeHienTai;
            
            if (ct.NgaySanXuat.HasValue) ct.NgaySanXuat = DateTime.SpecifyKind(ct.NgaySanXuat.Value, DateTimeKind.Utc);
            if (ct.HanSuDung.HasValue) ct.HanSuDung = DateTime.SpecifyKind(ct.HanSuDung.Value, DateTimeKind.Utc);
        }

        // Kiểm tra xem vị trí này đã có trong bảng tạm của kho này chưa
        var existingPhieu = await _context.PhieuDemKhos
            .Include(p => p.ChiTiets)
            .FirstOrDefaultAsync(p => p.KhohangId == phieu.KhohangId && p.ViTri == phieu.ViTri && p.TrangThai == "Bảng tạm");

        if (existingPhieu != null)
            {
            // Cập nhật
            existingPhieu.NguoiDem = phieu.NguoiDem;
            existingPhieu.ThoiGianTao = DateTime.UtcNow.AddHours(7);
            
            // Xóa các chi tiết cũ và thêm mới (để tránh lằng nhằng cập nhật từng dòng)
            _context.ChiTietDemKhos.RemoveRange(existingPhieu.ChiTiets);
            
            foreach(var ct in phieu.ChiTiets) {
                ct.Id = 0; // Đảm bảo tạo mới
                existingPhieu.ChiTiets.Add(ct);
            }
            
            _context.Entry(existingPhieu).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(existingPhieu);
        }
        else
        {
            // Tạo mới
            phieu.Id = 0;
            phieu.TrangThai = "Bảng tạm";
            phieu.ThoiGianTao = DateTime.UtcNow.AddHours(7);
            foreach(var ct in phieu.ChiTiets) ct.Id = 0;

            _context.PhieuDemKhos.Add(phieu);
            await _context.SaveChangesAsync();
            return Ok(phieu);
        }
    }

    [HttpDelete("Tam/Clear/{khohangId}")]
    public async Task<IActionResult> ClearPhieuDemKhoTam(int khohangId)
    {
        var phieuTams = await _context.PhieuDemKhos
            .Include(p => p.ChiTiets)
            .Where(p => p.KhohangId == khohangId && p.TrangThai == "Bảng tạm")
            .ToListAsync();

        if (phieuTams.Any())
        {
            _context.PhieuDemKhos.RemoveRange(phieuTams);
            await _context.SaveChangesAsync();
        }

        return Ok(new { message = "Đã xóa toàn bộ bảng tạm đếm kho." });
    }

    [HttpPost("Tam/Complete/{khohangId}")]
    public async Task<IActionResult> CompletePhieuDemKhoTam(int khohangId, [FromQuery] string? nguoiHoanThanh)
    {
        var phieuTams = await _context.PhieuDemKhos
            .Include(p => p.ChiTiets)
            .Where(p => p.KhohangId == khohangId && p.TrangThai == "Bảng tạm")
            .ToListAsync();

        if (!phieuTams.Any())
        {
            return BadRequest("Bảng tạm trống, không có gì để hoàn thành.");
        }

        foreach (var phieu in phieuTams)
        {
            phieu.TrangThai = "Chờ duyệt";
            phieu.ThoiGianTao = DateTime.UtcNow.AddHours(7); // Cập nhật lại thời gian chốt phiếu
            if (!string.IsNullOrEmpty(nguoiHoanThanh))
            {
                phieu.NguoiDem = nguoiHoanThanh;
            }
            _context.Entry(phieu).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã hoàn thành phiên đếm kho và chuyển thành Chờ duyệt." });
    }
}
