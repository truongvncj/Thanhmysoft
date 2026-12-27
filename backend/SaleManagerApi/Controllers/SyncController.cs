using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Helpers;
using SaleManagerApi.Models;

namespace SaleManagerApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SyncController : ControllerBase
{
    private readonly AppDbContext _context;

    public SyncController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("TonKho/{khohangId}")]
    public async Task<IActionResult> SyncTonKho(int khohangId)
    {
        // Load Sanphams for DinhLuong and TenSanPham resolution
        var allSanphams = await _context.Sanphams.ToListAsync();
        var sanphamByCode = allSanphams
            .GroupBy(p => p.MaSanPham)
            .ToDictionary(
                g => g.Key,
                g => g.FirstOrDefault(p => p.KhohangId == khohangId) ?? g.First());

        // 1. Capture existing Hold rows before deleting current TonKhoHienTai
        var current = await _context.TonKhoHienTais.Where(t => t.KhohangId == khohangId).ToListAsync();
        var savedHolds = new Dictionary<string, (int Total, DateTime? HoldAt, string? HoldBy, string? HoldNote)>();
        foreach (var tk in current.Where(t => t.IsHold))
        {
            string nsx = tk.NgaySanXuat?.ToString("yyyyMMdd") ?? "";
            string hsd = tk.HanSuDung?.ToString("yyyyMMdd") ?? "";
            string loaiHang = string.IsNullOrWhiteSpace(tk.LoaiHang) ? "Thành phẩm" : tk.LoaiHang.Trim();
            var sp = !string.IsNullOrWhiteSpace(tk.MaHang) && sanphamByCode.TryGetValue(tk.MaHang, out var foundSp) ? foundSp : null;
            int dinhLuong = (sp?.DinhLuong > 0) ? sp.DinhLuong.Value : (tk.DinhLuong ?? 0);
            int holdQty = InventoryQuantityHelper.GetTonKhoTotal(tk, dinhLuong);
            if (holdQty <= 0) continue;

            var holdKey = $"{tk.ViTri}_{tk.MaHang}_{nsx}_{hsd}_{loaiHang}";
            if (savedHolds.TryGetValue(holdKey, out var existing))
            {
                savedHolds[holdKey] = (
                    existing.Total + holdQty,
                    tk.HoldAt ?? existing.HoldAt,
                    !string.IsNullOrWhiteSpace(tk.HoldBy) ? tk.HoldBy : existing.HoldBy,
                    !string.IsNullOrWhiteSpace(tk.HoldNote) ? tk.HoldNote : existing.HoldNote
                );
            }
            else
            {
                savedHolds[holdKey] = (holdQty, tk.HoldAt, tk.HoldBy, tk.HoldNote);
            }
        }

        _context.TonKhoHienTais.RemoveRange(current);

        // 2. Get all TonKhoDauKy for this khohang
        var dauKy = await _context.TonKhoDauKies.Where(t => t.KhohangId == khohangId).ToListAsync();
        
        // 3. Map to TonKhoHienTai
        var hienTaiDict = new Dictionary<string, TonKhoHienTai>();
        
        foreach (var dk in dauKy)
        {
            string nsx = dk.NgaySanXuat?.ToString("yyyyMMdd") ?? "";
            string hsd = dk.HanSuDung?.ToString("yyyyMMdd") ?? "";
            string loaiHang = "Thành phẩm";
            var sp = !string.IsNullOrWhiteSpace(dk.MaHang) && sanphamByCode.TryGetValue(dk.MaHang, out var foundSp) ? foundSp : null;
            if (sp?.LoaiSanPham == "Vỏ") loaiHang = "Vỏ";
            int dinhLuong = (sp?.DinhLuong > 0) ? sp.DinhLuong.Value : (dk.DinhLuong ?? 0);
            int dkTotal = InventoryQuantityHelper.GetTonKhoDauKyTotal(dk, dinhLuong);

            var key = $"{dk.ViTri}_{dk.MaHang}_{nsx}_{hsd}_{loaiHang}";
            if (!hienTaiDict.ContainsKey(key))
            {
                var entry = new TonKhoHienTai
                {
                    KhohangId = dk.KhohangId,
                    ViTri = dk.ViTri,
                    MaHang = dk.MaHang,
                    TenSanPham = !string.IsNullOrWhiteSpace(dk.TenSanPham) ? dk.TenSanPham : sp?.TenSanPham,
                    HanSuDung = dk.HanSuDung,
                    PhanTramHanSuDung = dk.PhanTramHanSuDung,
                    DinhLuong = dinhLuong,
                    GhiChu = dk.GhiChu,
                    TrangThaiDOD = dk.TrangThaiDOD,
                    NgaySanXuat = dk.NgaySanXuat,
                    DayHang = dk.DayHang,
                    SttDayHang = dk.SttDayHang,
                    ThoiDiemGhiNhan = dk.ThoiDiemGhiNhan,
                    LoaiHang = loaiHang
                };
                InventoryQuantityHelper.ApplyTotalToTonKho(entry, dkTotal, dinhLuong);
                hienTaiDict[key] = entry;
            }
            else
            {
                var existing = hienTaiDict[key];
                int currentTotal = InventoryQuantityHelper.GetTonKhoTotal(existing, dinhLuong);
                InventoryQuantityHelper.ApplyTotalToTonKho(existing, currentTotal + dkTotal, dinhLuong);
            }
        }
        
        // 4. Get all PhatSinhSanPham for this khohang and apply them
        var now = DateTime.UtcNow.AddHours(7);
        var phatSinh = await _context.PhatSinhSanPhams
            .Where(p => (!p.KhohangId.HasValue || p.KhohangId == khohangId))
            .OrderBy(p => p.ThoiGian)
            .ThenBy(p => p.Id)
            .ToListAsync();
        
        foreach (var ps in phatSinh)
        {
            string nsx = ps.NgaySanXuat?.ToString("yyyyMMdd") ?? "";
            string hsd = ps.HanSuDung?.ToString("yyyyMMdd") ?? "";
            var sp = !string.IsNullOrWhiteSpace(ps.MaSanPham) && sanphamByCode.TryGetValue(ps.MaSanPham, out var foundSp) ? foundSp : null;
            
            string targetLoaiHang = "Thành phẩm";
            if ((!string.IsNullOrWhiteSpace(ps.LoaiNhapXuat) && ps.LoaiNhapXuat.Contains("vỏ", StringComparison.OrdinalIgnoreCase))
                || string.Equals(sp?.LoaiSanPham, "Vỏ", StringComparison.OrdinalIgnoreCase)) targetLoaiHang = "Vỏ";
            else if (ps.LoaiNhapXuat == "Hàng đổi 1-1") targetLoaiHang = "Hàng đổi 1-1";
            else if (ps.LoaiNhapXuat == "Hàng xuất nhầm") targetLoaiHang = "Hàng xuất nhầm";
            else if (ps.LoaiNhapXuat == "Nhập hàng trả về" || ps.LoaiNhapXuat == "Hàng trả về") targetLoaiHang = "Hàng trả về";

            int dinhLuong = (sp?.DinhLuong > 0) ? sp.DinhLuong.Value : 0;
            int psTotal = InventoryQuantityHelper.ComputeTotal(ps.SoLuong, ps.SoLuongChan, ps.SoLuongLe, dinhLuong);

            var key = $"{ps.ViTri}_{ps.MaSanPham}_{nsx}_{hsd}_{targetLoaiHang}";
            int beforeTotal = 0;
            int afterTotal = 0;
            int delta = ps.LoaiPhatSinh == "Nhập" ? Math.Abs(psTotal)
                      : ps.LoaiPhatSinh == "Xuất" ? -Math.Abs(psTotal)
                      : psTotal;
            
            if (hienTaiDict.ContainsKey(key))
            {
                var hienTai = hienTaiDict[key];
                int effectiveDinhLuong = dinhLuong > 0 ? dinhLuong : (hienTai.DinhLuong ?? 0);
                int currentTotal = InventoryQuantityHelper.GetTonKhoTotal(hienTai, effectiveDinhLuong);
                int effectivePsTotal = InventoryQuantityHelper.ComputeTotal(ps.SoLuong, ps.SoLuongChan, ps.SoLuongLe, effectiveDinhLuong);
                beforeTotal = currentTotal;
                
                if (ps.LoaiPhatSinh == "Nhập")
                {
                    afterTotal = currentTotal + effectivePsTotal;
                    InventoryQuantityHelper.ApplyTotalToTonKho(hienTai, afterTotal, effectiveDinhLuong);
                }
                else if (ps.LoaiPhatSinh == "Xuất")
                {
                    afterTotal = currentTotal - effectivePsTotal;
                    InventoryQuantityHelper.ApplyTotalToTonKho(hienTai, afterTotal, effectiveDinhLuong);
                }
                else if (ps.LoaiPhatSinh == "Đếm kho điều chỉnh")
                {
                    afterTotal = Math.Max(0, currentTotal + effectivePsTotal);
                    InventoryQuantityHelper.ApplyTotalToTonKho(hienTai, afterTotal, effectiveDinhLuong);
                }
            }
            else if (ps.LoaiPhatSinh == "Nhập" || (ps.LoaiPhatSinh == "Đếm kho điều chỉnh" && psTotal > 0))
            {
                beforeTotal = 0;
                afterTotal = psTotal;
                var newEntry = new TonKhoHienTai
                {
                    KhohangId = khohangId,
                    ViTri = ps.ViTri,
                    MaHang = ps.MaSanPham,
                    TenSanPham = !string.IsNullOrWhiteSpace(ps.TenSanPham) ? ps.TenSanPham : sp?.TenSanPham,
                    NgaySanXuat = ps.NgaySanXuat,
                    HanSuDung = ps.HanSuDung,
                    DinhLuong = dinhLuong,
                    LoaiHang = targetLoaiHang
                };
                InventoryQuantityHelper.ApplyTotalToTonKho(newEntry, psTotal, dinhLuong);
                hienTaiDict[key] = newEntry;
            }

            // Đồng bộ các cột hậu kiểm nếu phiếu chưa từng được đánh dấu khớp
            if (!ps.IsVerifiedExact || ps.StatusUpdateTonKho != "Updated" || ps.CheckStatus != "Matched")
            {
                ps.TonKhoTruocUpdate ??= beforeTotal;
                ps.SoLuongThayDoi ??= delta;
                ps.TonKhoKyVong ??= afterTotal;
                ps.TonKhoSauUpdate = afterTotal;
                ps.ChenhLechUpdate = 0;
                ps.StatusUpdateTonKho = "Updated";
                ps.CheckStatus = "Matched";
                ps.IsVerifiedExact = true;
                ps.Status = "ok";
                ps.LastUpdateTonKhoTime = now;
                ps.UpdateTonKhoNote = "Đã đồng bộ tồn kho từ SyncTonKho.";
                _context.Entry(ps).State = EntityState.Modified;
            }
        }
        
        // Fill missing product names from Sanphams
        var missingNames = hienTaiDict.Values.Where(t => string.IsNullOrWhiteSpace(t.TenSanPham)).ToList();
        foreach (var tk in missingNames)
        {
            if (!string.IsNullOrWhiteSpace(tk.MaHang) && sanphamByCode.TryGetValue(tk.MaHang, out var prod))
            {
                tk.TenSanPham = prod.TenSanPham;
            }
        }

        // 5. Re-apply preserved Hold splits so SyncTonKho never loses Hold rows
        var finalRows = new List<TonKhoHienTai>();
        foreach (var kv in hienTaiDict)
        {
            var normalEntry = kv.Value;
            if (savedHolds.TryGetValue(kv.Key, out var holdInfo) && holdInfo.Total > 0)
            {
                var sp = !string.IsNullOrWhiteSpace(normalEntry.MaHang) && sanphamByCode.TryGetValue(normalEntry.MaHang, out var foundSp) ? foundSp : null;
                int dinhLuong = (sp?.DinhLuong > 0) ? sp.DinhLuong.Value : (normalEntry.DinhLuong ?? 0);
                int totalInBucket = InventoryQuantityHelper.GetTonKhoTotal(normalEntry, dinhLuong);
                int effectiveHold = Math.Min(holdInfo.Total, Math.Max(0, totalInBucket));

                if (effectiveHold > 0)
                {
                    int remainingNormal = totalInBucket - effectiveHold;
                    InventoryQuantityHelper.ApplyTotalToTonKho(normalEntry, remainingNormal, dinhLuong);

                    var holdEntry = new TonKhoHienTai
                    {
                        KhohangId = normalEntry.KhohangId,
                        ViTri = normalEntry.ViTri,
                        MaHang = normalEntry.MaHang,
                        TenSanPham = normalEntry.TenSanPham,
                        HanSuDung = normalEntry.HanSuDung,
                        PhanTramHanSuDung = normalEntry.PhanTramHanSuDung,
                        DinhLuong = dinhLuong,
                        GhiChu = normalEntry.GhiChu,
                        TrangThaiDOD = normalEntry.TrangThaiDOD,
                        NgaySanXuat = normalEntry.NgaySanXuat,
                        DayHang = normalEntry.DayHang,
                        SttDayHang = normalEntry.SttDayHang,
                        ThoiDiemGhiNhan = normalEntry.ThoiDiemGhiNhan,
                        LoaiHang = normalEntry.LoaiHang,
                        IsHold = true,
                        HoldAt = holdInfo.HoldAt,
                        HoldBy = holdInfo.HoldBy,
                        HoldNote = holdInfo.HoldNote
                    };
                    InventoryQuantityHelper.ApplyTotalToTonKho(holdEntry, effectiveHold, dinhLuong);
                    finalRows.Add(holdEntry);
                }
            }

            finalRows.Add(normalEntry);
        }

        // 6. Save
        _context.TonKhoHienTais.AddRange(finalRows);
        await _context.SaveChangesAsync();
        
        return Ok(new { message = "Đồng bộ tồn kho thành công." });
    }
}
