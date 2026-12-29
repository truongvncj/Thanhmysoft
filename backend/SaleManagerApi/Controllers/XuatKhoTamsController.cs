using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Helpers;
using SaleManagerApi.Models;

namespace SaleManagerApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class XuatKhoTamsController : ControllerBase
{
    private readonly AppDbContext _context;

    public XuatKhoTamsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<XuatKhoTam>>> GetXuatKhoTams(
        [FromQuery] string soChungTu, 
        [FromQuery] string maNhanVien)
    {
        return await _context.XuatKhoTams
            .Where(x => x.SoChungTu == soChungTu && x.MaNhanVien == maNhanVien)
            .OrderBy(x => x.MaSanPham)
            .ThenBy(x => x.ViTri)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> AddOrUpdateXuatKhoTam([FromBody] XuatKhoTam request)
    {
        if (request.NgaySanXuat.HasValue)
        {
            request.NgaySanXuat = DateTime.SpecifyKind(request.NgaySanXuat.Value, DateTimeKind.Utc);
        }
        if (request.HanSuDung.HasValue)
        {
            request.HanSuDung = DateTime.SpecifyKind(request.HanSuDung.Value, DateTimeKind.Utc);
        }

        // Find existing available (non-Hold) inventory in TonKhoHienTai
        var tonKho = await _context.TonKhoHienTais.FirstOrDefaultAsync(t =>
            !t.IsHold &&
            t.MaHang == request.MaSanPham &&
            t.ViTri == request.ViTri &&
            t.NgaySanXuat == request.NgaySanXuat &&
            t.HanSuDung == request.HanSuDung &&
            t.KhohangId == request.KhohangId);

        if (tonKho == null)
        {
            return BadRequest(new { message = "Không tìm thấy sản phẩm này trong tồn kho." });
        }

        var productInfo = await _context.Sanphams.FirstOrDefaultAsync(p =>
            p.MaSanPham == request.MaSanPham && (!request.KhohangId.HasValue || p.KhohangId == request.KhohangId.Value))
            ?? await _context.Sanphams.FirstOrDefaultAsync(p => p.MaSanPham == request.MaSanPham);

        int dinhLuong = (productInfo?.DinhLuong > 0) ? productInfo.DinhLuong.Value : (tonKho.DinhLuong ?? 0);
        int requestSoLuong = InventoryQuantityHelper.ComputeTotal(
            request.SoLuong > 0 ? request.SoLuong : null,
            request.SoLuongChan,
            request.SoLuongLe,
            dinhLuong);

        if (requestSoLuong <= 0)
        {
            return BadRequest(new { message = "Số lượng xuất phải lớn hơn 0." });
        }

        // Calculate other users' / other documents' reservations in base unit
        var otherReservations = await _context.XuatKhoTams
            .Where(x => x.MaSanPham == request.MaSanPham &&
                        x.ViTri == request.ViTri &&
                        x.NgaySanXuat == request.NgaySanXuat &&
                        x.HanSuDung == request.HanSuDung &&
                        x.KhohangId == request.KhohangId &&
                        !(x.MaNhanVien == request.MaNhanVien && x.SoChungTu == request.SoChungTu))
            .ToListAsync();

        int reservedTotal = otherReservations.Sum(x =>
            InventoryQuantityHelper.ComputeTotal(x.SoLuong > 0 ? x.SoLuong : null, x.SoLuongChan, x.SoLuongLe, dinhLuong));

        int tonKhoTotal = InventoryQuantityHelper.GetTonKhoTotal(tonKho, dinhLuong);
        int availableTotal = tonKhoTotal - reservedTotal;

        // Find existing entry for this user and document
        var existing = await _context.XuatKhoTams.FirstOrDefaultAsync(x =>
            x.MaNhanVien == request.MaNhanVien &&
            x.SoChungTu == request.SoChungTu &&
            x.MaSanPham == request.MaSanPham &&
            x.ViTri == request.ViTri &&
            x.NgaySanXuat == request.NgaySanXuat &&
            x.HanSuDung == request.HanSuDung &&
            x.KhohangId == request.KhohangId);

        int existingTotal = existing == null
            ? 0
            : InventoryQuantityHelper.ComputeTotal(existing.SoLuong > 0 ? existing.SoLuong : null, existing.SoLuongChan, existing.SoLuongLe, dinhLuong);

        int newTotal = existingTotal + requestSoLuong;
        string donViTinh = InventoryQuantityHelper.GetDonViTinh(productInfo?.LoaiSanPham, tonKho.LoaiHang, request.DonViTinh, productInfo?.DonViTinh);

        if (newTotal > availableTotal)
        {
            return BadRequest(new { message = $"Không đủ tồn kho khả dụng tại vị trí {request.ViTri}. Tồn khả dụng: {availableTotal} {donViTinh}. Số lượng yêu cầu: {newTotal} {donViTinh}." });
        }

        var (newChan, newLe) = InventoryQuantityHelper.SplitQuantity(newTotal, dinhLuong);

        if (existing != null)
        {
            existing.SoLuong = newTotal;
            existing.DonViTinh = donViTinh;
            existing.SoLuongChan = newChan;
            existing.SoLuongLe = newLe;
            if (!string.IsNullOrWhiteSpace(request.GhiChu))
            {
                existing.GhiChu = request.GhiChu.Trim();
            }
            _context.Entry(existing).State = EntityState.Modified;
        }
        else
        {
            request.SoLuong = newTotal;
            request.DonViTinh = donViTinh;
            request.SoLuongChan = newChan;
            request.SoLuongLe = newLe;
            request.GhiChu = string.IsNullOrWhiteSpace(request.GhiChu) ? null : request.GhiChu.Trim();
            _context.XuatKhoTams.Add(request);
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Thêm vào phiếu Load thành công.", data = existing ?? request });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteXuatKhoTam(int id)
    {
        var item = await _context.XuatKhoTams.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        _context.XuatKhoTams.Remove(item);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Xóa mặt hàng tạm tính thành công." });
    }

    [HttpPost("Clear")]
    public async Task<IActionResult> ClearXuatKhoTams(
        [FromQuery] string soChungTu, 
        [FromQuery] string maNhanVien)
    {
        var items = await _context.XuatKhoTams
            .Where(x => x.SoChungTu == soChungTu && x.MaNhanVien == maNhanVien)
            .ToListAsync();

        if (items.Any())
        {
            _context.XuatKhoTams.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        return Ok(new { message = "Đã dọn dẹp các mặt hàng tạm tính." });
    }
}
