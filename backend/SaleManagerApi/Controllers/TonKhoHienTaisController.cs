using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Helpers;
using SaleManagerApi.Models;
using SaleManagerApi.Services;

namespace SaleManagerApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TonKhoHienTaisController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly DodCalculationService _dodService;

    public TonKhoHienTaisController(AppDbContext context, DodCalculationService dodService)
    {
        _context = context;
        _dodService = dodService;
    }

    [HttpGet("BySanPham/{maSanPham}")]
    public async Task<ActionResult<IEnumerable<TonKhoHienTai>>> GetTonKhoBySanPham(string maSanPham)
    {
        // Get all locations where this product has stock
        var list = await _context.TonKhoHienTais
            .Where(t => t.MaHang == maSanPham && (t.SoLuongPalletChan > 0 || t.SoThungLe > 0 || t.Tong > 0))
            .OrderBy(t => t.HanSuDung ?? DateTime.MaxValue) // Null HSD goes last
            .ThenBy(t => t.KhohangId)
            .ThenBy(t => t.ViTri)
            .ToListAsync();

        var products = await _context.Sanphams
            .Where(p => p.MaSanPham == maSanPham)
            .ToListAsync();

        var missingNames = list.Where(t => string.IsNullOrWhiteSpace(t.TenSanPham)).ToList();
        if (missingNames.Any())
        {
            bool changed = false;
            foreach (var tk in missingNames)
            {
                var product = products.FirstOrDefault(p => p.KhohangId == tk.KhohangId) ?? products.FirstOrDefault();
                if (product != null)
                {
                    tk.TenSanPham = product.TenSanPham;
                    _context.Entry(tk).State = EntityState.Modified;
                    changed = true;
                }
            }
            if (changed)
            {
                await _context.SaveChangesAsync();
            }
        }

        var tempPicks = await _context.XuatKhoTams
            .Where(x => x.MaSanPham == maSanPham)
            .ToListAsync();

        var result = new List<TonKhoHienTai>();

        foreach (var tk in list)
        {
            var product = products.FirstOrDefault(p => p.KhohangId == tk.KhohangId) ?? products.FirstOrDefault();
            int dinhLuong = (product?.DinhLuong > 0) ? product.DinhLuong.Value : (tk.DinhLuong ?? 0);

            var matchedPicks = tempPicks.Where(x =>
                x.ViTri == tk.ViTri &&
                x.NgaySanXuat == tk.NgaySanXuat &&
                x.HanSuDung == tk.HanSuDung &&
                x.KhohangId == tk.KhohangId);

            int reservedTotal = matchedPicks.Sum(x =>
                InventoryQuantityHelper.ComputeTotal(x.SoLuong > 0 ? x.SoLuong : null, x.SoLuongChan, x.SoLuongLe, dinhLuong));

            int tonKhoTotal = InventoryQuantityHelper.GetTonKhoTotal(tk, dinhLuong);
            int availableTotal = tonKhoTotal - reservedTotal;

            // Only return locations that still have positive available stock
            if (availableTotal > 0)
            {
                InventoryQuantityHelper.ApplyTotalToTonKho(tk, availableTotal, dinhLuong);
                result.Add(tk);
            }
        }

        return result;
    }

    [HttpGet("ByKhohang/{khohangId}")]
    public async Task<ActionResult<IEnumerable<TonKhoHienTai>>> GetTonKhoByKhohang(int khohangId)
    {
        // Get all products with stock in a specific warehouse
        var list = await _context.TonKhoHienTais
            .Where(t => t.KhohangId == khohangId && (t.SoLuongPalletChan > 0 || t.SoThungLe > 0 || t.Tong > 0))
            .OrderBy(t => t.ViTri)
            .ThenBy(t => t.MaHang)
            .ToListAsync();

        var productCodes = list
            .Where(t => !string.IsNullOrWhiteSpace(t.MaHang))
            .Select(t => t.MaHang!)
            .Distinct()
            .ToList();

        var activeRules = await _context.DodRules
            .AsNoTracking()
            .Where(r => r.IsActive)
            .ToListAsync();
        var statusDefs = await _dodService.GetDefinitionsFromDbAsync(_context);

        var tonKhoIds = list.Select(t => t.Id).ToList();
        var latestActionByTonKhoId = (await _context.DodActions
            .AsNoTracking()
            .Where(a => a.KhohangId == khohangId && a.TonKhoHienTaiId != null && tonKhoIds.Contains(a.TonKhoHienTaiId.Value))
            .OrderByDescending(a => a.UpdatedAt)
            .ToListAsync())
            .GroupBy(a => a.TonKhoHienTaiId!.Value)
            .ToDictionary(g => g.Key, g => g.First());

        var productsByCode = new Dictionary<string, Sanpham>(StringComparer.OrdinalIgnoreCase);
        if (productCodes.Any())
        {
            var products = await _context.Sanphams
                .AsNoTracking()
                .Where(p => productCodes.Contains(p.MaSanPham))
                .ToListAsync();

            foreach (var g in products.GroupBy(p => p.MaSanPham))
            {
                productsByCode[g.Key] = g.FirstOrDefault(p => p.KhohangId == khohangId) ?? g.First();
            }
        }

        bool changed = false;
        foreach (var tk in list)
        {
            Sanpham? prod = null;
            if (!string.IsNullOrWhiteSpace(tk.MaHang))
            {
                productsByCode.TryGetValue(tk.MaHang, out prod);
            }

            if (prod != null)
            {
                tk.ShelfLife = prod.ShelfLife;

                if (string.IsNullOrWhiteSpace(tk.TenSanPham) && !string.IsNullOrWhiteSpace(prod.TenSanPham))
                {
                    tk.TenSanPham = prod.TenSanPham;
                    _context.Entry(tk).State = EntityState.Modified;
                    changed = true;
                }
            }

            // Compute live DOD status & colors for non-Vỏ items (Thành phẩm, Hàng đổi 1-1, Hàng trả về, Hàng xuất nhầm)
            if (!string.Equals(tk.LoaiHang, "Vỏ", StringComparison.OrdinalIgnoreCase))
            {
                var calc = _dodService.Calculate(tk.MaHang, tk.TenSanPham, tk.NgaySanXuat, tk.HanSuDung, tk.ShelfLife, activeRules, null, prod?.DodRuleId, statusDefs, prod?.PackType, prod?.PackSize);
                tk.TrangThaiDOD = calc.TrangThaiDOD;
                tk.DodLevel = calc.DodLevel;
                tk.DodBgColor = calc.BgColor;
                tk.DodTextColor = calc.TextColor;
                if (!tk.ShelfLife.HasValue && calc.ShelfLifeDays.HasValue)
                {
                    tk.ShelfLife = calc.ShelfLifeDays;
                }
            }

            if (latestActionByTonKhoId.TryGetValue(tk.Id, out var act))
            {
                tk.DodActionId = act.Id;
                tk.DodMarked = act.IsMarked;
                tk.DodNhan = act.NhanDod;
                tk.DodDeXuat = !string.IsNullOrWhiteSpace(act.NoiDungDeXuat)
                    ? act.NoiDungDeXuat
                    : act.LoaiDeXuat;
                tk.DodTrangThaiXuLy = act.TrangThaiXuLy;
            }
        }
        if (changed)
        {
            await _context.SaveChangesAsync();
        }

        return list;
    }
}
