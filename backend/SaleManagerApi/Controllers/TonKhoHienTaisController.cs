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
        // Get all locations where this product has available (non-Hold) stock
        var list = await _context.TonKhoHienTais
            .Where(t => t.MaHang == maSanPham && !t.IsHold && (t.SoLuongPalletChan > 0 || t.SoThungLe > 0 || t.Tong > 0))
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
            .ThenBy(t => t.IsHold)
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

            // Chỉ tính DOD cho Thành phẩm / hàng đổi-trả (không tính DOD cho Vỏ và Pallet)
            bool isVoOrPallet =
                (!string.IsNullOrWhiteSpace(tk.LoaiHang) && (tk.LoaiHang.Contains("vỏ", StringComparison.OrdinalIgnoreCase) || tk.LoaiHang.Contains("pallet", StringComparison.OrdinalIgnoreCase)))
                || (!string.IsNullOrWhiteSpace(prod?.LoaiSanPham) && !string.Equals(prod.LoaiSanPham, "Thành phẩm", StringComparison.OrdinalIgnoreCase));

            if (!isVoOrPallet)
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

    public class HoldInventoryRequest
    {
        public int TonKhoHienTaiId { get; set; }
        public int SoLuong { get; set; }
        public string? GhiChu { get; set; }
        public string? NguoiThucHien { get; set; }
    }

    public class UnHoldInventoryRequest
    {
        public int TonKhoHienTaiId { get; set; }
        public int? SoLuong { get; set; }
        public string? NguoiThucHien { get; set; }
    }

    [HttpPost("Hold")]
    public async Task<IActionResult> HoldInventory([FromBody] HoldInventoryRequest request)
    {
        if (request == null || request.TonKhoHienTaiId <= 0)
        {
            return BadRequest(new { message = "Thiếu thông tin dòng tồn kho cần Hold." });
        }

        if (request.SoLuong <= 0)
        {
            return BadRequest(new { message = "Số lượng Hold phải lớn hơn 0." });
        }

        var source = await _context.TonKhoHienTais.FindAsync(request.TonKhoHienTaiId);
        if (source == null)
        {
            return NotFound(new { message = "Không tìm thấy dòng tồn kho." });
        }

        if (source.IsHold)
        {
            return BadRequest(new { message = "Dòng tồn kho này đang ở trạng thái Hold." });
        }

        var product = !string.IsNullOrWhiteSpace(source.MaHang)
            ? (await _context.Sanphams.FirstOrDefaultAsync(p => p.MaSanPham == source.MaHang && p.KhohangId == source.KhohangId)
               ?? await _context.Sanphams.FirstOrDefaultAsync(p => p.MaSanPham == source.MaHang))
            : null;

        int dinhLuong = (product?.DinhLuong > 0) ? product.DinhLuong.Value : (source.DinhLuong ?? 0);
        int currentTotal = InventoryQuantityHelper.GetTonKhoTotal(source, dinhLuong);

        var tempPicks = await _context.XuatKhoTams
            .Where(x => x.MaSanPham == source.MaHang &&
                        x.ViTri == source.ViTri &&
                        x.NgaySanXuat == source.NgaySanXuat &&
                        x.HanSuDung == source.HanSuDung &&
                        x.KhohangId == source.KhohangId)
            .ToListAsync();

        int reservedTotal = tempPicks.Sum(x =>
            InventoryQuantityHelper.ComputeTotal(x.SoLuong > 0 ? x.SoLuong : null, x.SoLuongChan, x.SoLuongLe, dinhLuong));

        int availableToHold = Math.Max(0, currentTotal - reservedTotal);
        if (request.SoLuong > availableToHold)
        {
            return BadRequest(new
            {
                message = reservedTotal > 0
                    ? $"Số lượng Hold ({request.SoLuong}) vượt quá tồn khả dụng có thể Hold ({availableToHold}, đang giữ tạm xuất: {reservedTotal})."
                    : $"Số lượng Hold ({request.SoLuong}) vượt quá tồn hiện tại ({currentTotal})."
            });
        }

        var now = InventoryUpdateService.NowVn();
        string normalizedLoaiHang = string.IsNullOrWhiteSpace(source.LoaiHang) ? "Thành phẩm" : source.LoaiHang.Trim();

        using var tx = await _context.Database.BeginTransactionAsync();

        int remainingNormal = currentTotal - request.SoLuong;
        InventoryQuantityHelper.ApplyTotalToTonKho(source, remainingNormal, dinhLuong);
        _context.Entry(source).State = EntityState.Modified;

        var existingHold = await _context.TonKhoHienTais.FirstOrDefaultAsync(t =>
            t.IsHold &&
            t.KhohangId == source.KhohangId &&
            t.ViTri == source.ViTri &&
            t.MaHang == source.MaHang &&
            t.NgaySanXuat == source.NgaySanXuat &&
            t.HanSuDung == source.HanSuDung &&
            (t.LoaiHang == normalizedLoaiHang || (normalizedLoaiHang == "Thành phẩm" && t.LoaiHang == null)));

        TonKhoHienTai holdRow;
        if (existingHold != null)
        {
            int existingHoldTotal = InventoryQuantityHelper.GetTonKhoTotal(existingHold, dinhLuong);
            InventoryQuantityHelper.ApplyTotalToTonKho(existingHold, existingHoldTotal + request.SoLuong, dinhLuong);
            existingHold.HoldAt = now;
            if (!string.IsNullOrWhiteSpace(request.NguoiThucHien))
            {
                existingHold.HoldBy = request.NguoiThucHien.Trim();
            }
            if (!string.IsNullOrWhiteSpace(request.GhiChu))
            {
                existingHold.HoldNote = request.GhiChu.Trim();
            }
            _context.Entry(existingHold).State = EntityState.Modified;
            holdRow = existingHold;
        }
        else
        {
            holdRow = new TonKhoHienTai
            {
                KhohangId = source.KhohangId,
                ViTri = source.ViTri,
                MaHang = source.MaHang,
                TenSanPham = !string.IsNullOrWhiteSpace(source.TenSanPham) ? source.TenSanPham : product?.TenSanPham,
                HanSuDung = source.HanSuDung,
                PhanTramHanSuDung = source.PhanTramHanSuDung,
                DinhLuong = dinhLuong,
                GhiChu = source.GhiChu,
                TrangThaiDOD = source.TrangThaiDOD,
                NgaySanXuat = source.NgaySanXuat,
                DayHang = source.DayHang,
                SttDayHang = source.SttDayHang,
                ThoiDiemGhiNhan = now,
                LoaiHang = normalizedLoaiHang,
                IsHold = true,
                HoldAt = now,
                HoldBy = string.IsNullOrWhiteSpace(request.NguoiThucHien) ? null : request.NguoiThucHien.Trim(),
                HoldNote = string.IsNullOrWhiteSpace(request.GhiChu) ? null : request.GhiChu.Trim()
            };
            InventoryQuantityHelper.ApplyTotalToTonKho(holdRow, request.SoLuong, dinhLuong);
            _context.TonKhoHienTais.Add(holdRow);
        }

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        var (holdChan, holdLe) = InventoryQuantityHelper.SplitQuantity(request.SoLuong, dinhLuong);
        return Ok(new
        {
            message = $"Đã Hold {request.SoLuong} ({holdChan} chẵn / {holdLe} lẻ) tại vị trí {source.ViTri}.",
            holdId = holdRow.Id,
            sourceId = source.Id,
            remainingNormal
        });
    }

    [HttpPost("UnHold")]
    public async Task<IActionResult> UnHoldInventory([FromBody] UnHoldInventoryRequest request)
    {
        if (request == null || request.TonKhoHienTaiId <= 0)
        {
            return BadRequest(new { message = "Thiếu thông tin dòng tồn kho cần UnHold." });
        }

        var holdRow = await _context.TonKhoHienTais.FindAsync(request.TonKhoHienTaiId);
        if (holdRow == null)
        {
            return NotFound(new { message = "Không tìm thấy dòng tồn kho đang Hold." });
        }

        if (!holdRow.IsHold)
        {
            return BadRequest(new { message = "Dòng tồn kho này không ở trạng thái Hold." });
        }

        var product = !string.IsNullOrWhiteSpace(holdRow.MaHang)
            ? (await _context.Sanphams.FirstOrDefaultAsync(p => p.MaSanPham == holdRow.MaHang && p.KhohangId == holdRow.KhohangId)
               ?? await _context.Sanphams.FirstOrDefaultAsync(p => p.MaSanPham == holdRow.MaHang))
            : null;

        int dinhLuong = (product?.DinhLuong > 0) ? product.DinhLuong.Value : (holdRow.DinhLuong ?? 0);
        int holdTotal = InventoryQuantityHelper.GetTonKhoTotal(holdRow, dinhLuong);
        if (holdTotal <= 0)
        {
            _context.TonKhoHienTais.Remove(holdRow);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã UnHold thành công." });
        }

        int qtyToUnHold = (request.SoLuong.HasValue && request.SoLuong.Value > 0)
            ? request.SoLuong.Value
            : holdTotal;

        if (qtyToUnHold > holdTotal)
        {
            return BadRequest(new { message = $"Số lượng UnHold ({qtyToUnHold}) vượt quá số lượng đang Hold ({holdTotal})." });
        }

        var now = InventoryUpdateService.NowVn();
        string normalizedLoaiHang = string.IsNullOrWhiteSpace(holdRow.LoaiHang) ? "Thành phẩm" : holdRow.LoaiHang.Trim();

        using var tx = await _context.Database.BeginTransactionAsync();

        int remainingHold = holdTotal - qtyToUnHold;
        if (remainingHold <= 0)
        {
            _context.TonKhoHienTais.Remove(holdRow);
        }
        else
        {
            InventoryQuantityHelper.ApplyTotalToTonKho(holdRow, remainingHold, dinhLuong);
            _context.Entry(holdRow).State = EntityState.Modified;
        }

        var existingNormal = await _context.TonKhoHienTais.FirstOrDefaultAsync(t =>
            !t.IsHold &&
            t.KhohangId == holdRow.KhohangId &&
            t.ViTri == holdRow.ViTri &&
            t.MaHang == holdRow.MaHang &&
            t.NgaySanXuat == holdRow.NgaySanXuat &&
            t.HanSuDung == holdRow.HanSuDung &&
            (t.LoaiHang == normalizedLoaiHang || (normalizedLoaiHang == "Thành phẩm" && t.LoaiHang == null)));

        if (existingNormal != null)
        {
            int normalTotal = InventoryQuantityHelper.GetTonKhoTotal(existingNormal, dinhLuong);
            InventoryQuantityHelper.ApplyTotalToTonKho(existingNormal, normalTotal + qtyToUnHold, dinhLuong);
            _context.Entry(existingNormal).State = EntityState.Modified;
        }
        else
        {
            var newNormal = new TonKhoHienTai
            {
                KhohangId = holdRow.KhohangId,
                ViTri = holdRow.ViTri,
                MaHang = holdRow.MaHang,
                TenSanPham = !string.IsNullOrWhiteSpace(holdRow.TenSanPham) ? holdRow.TenSanPham : product?.TenSanPham,
                HanSuDung = holdRow.HanSuDung,
                PhanTramHanSuDung = holdRow.PhanTramHanSuDung,
                DinhLuong = dinhLuong,
                GhiChu = holdRow.GhiChu,
                TrangThaiDOD = holdRow.TrangThaiDOD,
                NgaySanXuat = holdRow.NgaySanXuat,
                DayHang = holdRow.DayHang,
                SttDayHang = holdRow.SttDayHang,
                ThoiDiemGhiNhan = now,
                LoaiHang = normalizedLoaiHang,
                IsHold = false
            };
            InventoryQuantityHelper.ApplyTotalToTonKho(newNormal, qtyToUnHold, dinhLuong);
            _context.TonKhoHienTais.Add(newNormal);
        }

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        var (unHoldChan, unHoldLe) = InventoryQuantityHelper.SplitQuantity(qtyToUnHold, dinhLuong);
        return Ok(new
        {
            message = $"Đã UnHold {qtyToUnHold} ({unHoldChan} chẵn / {unHoldLe} lẻ) tại vị trí {holdRow.ViTri}.",
            remainingHold
        });
    }
}
