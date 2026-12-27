using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Helpers;
using SaleManagerApi.Models;

namespace SaleManagerApi.Services;

public class InventoryUpdateResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public PhatSinhSanPham? PhatSinh { get; set; }
    public TonKhoUpdateHistory? History { get; set; }
}

public class InventoryUpdateService
{
    private readonly AppDbContext _context;

    public InventoryUpdateService(AppDbContext context)
    {
        _context = context;
    }

    public static DateTime NowVn() => DateTime.UtcNow.AddHours(7);

    public static DateTime? NormalizeUtc(DateTime? dt)
    {
        return dt.HasValue ? DateTime.SpecifyKind(dt.Value, DateTimeKind.Utc) : null;
    }

    public static string ResolveTargetLoaiHang(string? loaiNhapXuat, string? lyDoTraVe, Sanpham? productInfo)
    {
        if ((!string.IsNullOrWhiteSpace(loaiNhapXuat) && loaiNhapXuat.Contains("vỏ", StringComparison.OrdinalIgnoreCase))
            || string.Equals(productInfo?.LoaiSanPham, "Vỏ", StringComparison.OrdinalIgnoreCase))
        {
            return "Vỏ";
        }

        if (string.Equals(loaiNhapXuat, "Nhập hàng trả về", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(lyDoTraVe, "Hàng đổi 1-1", StringComparison.OrdinalIgnoreCase)) return "Hàng đổi 1-1";
            if (string.Equals(lyDoTraVe, "Hàng xuất nhầm", StringComparison.OrdinalIgnoreCase)) return "Hàng xuất nhầm";
            return "Hàng trả về";
        }

        if (string.Equals(loaiNhapXuat, "Hàng đổi 1-1", StringComparison.OrdinalIgnoreCase)) return "Hàng đổi 1-1";
        if (string.Equals(loaiNhapXuat, "Hàng xuất nhầm", StringComparison.OrdinalIgnoreCase)) return "Hàng xuất nhầm";
        if (string.Equals(loaiNhapXuat, "Hàng trả về", StringComparison.OrdinalIgnoreCase)) return "Hàng trả về";

        return "Thành phẩm";
    }

    public static string BuildBucketKey(string? viTri, string? maHang, DateTime? nsx, DateTime? hsd, string loaiHang)
    {
        var vt = (viTri ?? string.Empty).Trim();
        var mh = (maHang ?? string.Empty).Trim();
        var nsxStr = nsx?.ToString("yyyyMMdd") ?? string.Empty;
        var hsdStr = hsd?.ToString("yyyyMMdd") ?? string.Empty;
        var lh = string.IsNullOrWhiteSpace(loaiHang) ? "Thành phẩm" : loaiHang.Trim();
        return $"{vt}_{mh}_{nsxStr}_{hsdStr}_{lh}";
    }

    public static int ComputeDelta(string? loaiPhatSinh, int? soLuong, int? soLuongChan, int? soLuongLe, int dinhLuong)
    {
        int total = InventoryQuantityHelper.ComputeTotal(soLuong, soLuongChan, soLuongLe, dinhLuong);
        if (string.Equals(loaiPhatSinh, "Nhập", StringComparison.OrdinalIgnoreCase))
        {
            return Math.Abs(total);
        }
        if (string.Equals(loaiPhatSinh, "Xuất", StringComparison.OrdinalIgnoreCase))
        {
            return -Math.Abs(total);
        }
        if (string.Equals(loaiPhatSinh, "Đếm kho điều chỉnh", StringComparison.OrdinalIgnoreCase))
        {
            return total;
        }
        return 0;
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

    private async Task<TonKhoHienTai?> FindMatchingTonKhoAsync(
        int? khohangId,
        string? maHang,
        string? viTri,
        DateTime? nsx,
        DateTime? hsd,
        string targetLoaiHang,
        bool allowFallbackWithoutBatch)
    {
        var exact = await _context.TonKhoHienTais.FirstOrDefaultAsync(t =>
            !t.IsHold &&
            t.MaHang == maHang &&
            t.ViTri == viTri &&
            (!khohangId.HasValue || t.KhohangId == khohangId.Value) &&
            t.NgaySanXuat == nsx &&
            t.HanSuDung == hsd &&
            (t.LoaiHang == targetLoaiHang || (targetLoaiHang == "Thành phẩm" && t.LoaiHang == null)));

        if (exact != null || !allowFallbackWithoutBatch)
        {
            return exact;
        }

        var batchOnly = await _context.TonKhoHienTais.FirstOrDefaultAsync(t =>
            !t.IsHold &&
            t.MaHang == maHang &&
            t.ViTri == viTri &&
            (!khohangId.HasValue || t.KhohangId == khohangId.Value) &&
            t.NgaySanXuat == nsx &&
            t.HanSuDung == hsd);

        if (batchOnly != null) return batchOnly;

        return await _context.TonKhoHienTais.FirstOrDefaultAsync(t =>
            !t.IsHold &&
            t.MaHang == maHang &&
            t.ViTri == viTri &&
            (!khohangId.HasValue || t.KhohangId == khohangId.Value));
    }

    /// <summary>
    /// Ghi nhận 1 dòng PhatSinhSanPham và cập nhật TonKhoHienTai + hậu kiểm 100% ở phía server.
    /// </summary>
    public async Task<InventoryUpdateResult> ProcessNewPhatSinhAsync(
        PhatSinhSanPham request,
        string loaiPhatSinh,
        string? nguoiThucHien = null,
        bool rejectOnValidationFail = true)
    {
        var now = NowVn();
        var productInfo = await GetSanphamAsync(request.MaSanPham, request.KhohangId);

        request.NgaySanXuat = NormalizeUtc(request.NgaySanXuat);
        if (string.Equals(loaiPhatSinh, "Nhập", StringComparison.OrdinalIgnoreCase)
            && request.NgaySanXuat.HasValue
            && !request.HanSuDung.HasValue
            && productInfo?.ShelfLife > 0)
        {
            request.HanSuDung = request.NgaySanXuat.Value.AddDays(productInfo.ShelfLife.Value);
        }
        request.HanSuDung = NormalizeUtc(request.HanSuDung);

        string targetLoaiHang = ResolveTargetLoaiHang(request.LoaiNhapXuat, request.LyDoTraVe, productInfo);
        bool isXuat = string.Equals(loaiPhatSinh, "Xuất", StringComparison.OrdinalIgnoreCase);
        bool isNhap = string.Equals(loaiPhatSinh, "Nhập", StringComparison.OrdinalIgnoreCase);
        bool isDemKho = string.Equals(loaiPhatSinh, "Đếm kho điều chỉnh", StringComparison.OrdinalIgnoreCase);

        // Pre-validate before creating voucher when rejectOnValidationFail == true
        var existingTonKho = await FindMatchingTonKhoAsync(
            request.KhohangId,
            request.MaSanPham,
            request.ViTri,
            request.NgaySanXuat,
            request.HanSuDung,
            targetLoaiHang,
            allowFallbackWithoutBatch: isXuat || isDemKho);

        if (existingTonKho != null && !string.IsNullOrWhiteSpace(existingTonKho.LoaiHang) && isXuat)
        {
            targetLoaiHang = existingTonKho.LoaiHang;
        }

        int dinhLuong = (productInfo?.DinhLuong > 0) ? productInfo.DinhLuong.Value : (existingTonKho?.DinhLuong ?? 0);
        int computedQty = InventoryQuantityHelper.ComputeTotal(request.SoLuong, request.SoLuongChan, request.SoLuongLe, dinhLuong);

        if ((isXuat || isNhap) && computedQty <= 0)
        {
            return new InventoryUpdateResult
            {
                Success = false,
                Message = isXuat ? "Số lượng xuất phải lớn hơn 0." : "Số lượng nhập phải lớn hơn 0."
            };
        }

        string donViTinh = InventoryQuantityHelper.GetDonViTinh(
            productInfo?.LoaiSanPham,
            targetLoaiHang,
            request.DonViTinh,
            productInfo?.DonViTinh);

        if (isXuat && rejectOnValidationFail)
        {
            if (existingTonKho == null)
            {
                return new InventoryUpdateResult
                {
                    Success = false,
                    Message = "Không tìm thấy sản phẩm tại vị trí này trong tồn kho hiện tại."
                };
            }

            int currentTotal = InventoryQuantityHelper.GetTonKhoTotal(existingTonKho, dinhLuong);
            if (computedQty > currentTotal)
            {
                return new InventoryUpdateResult
                {
                    Success = false,
                    Message = $"Số lượng xuất ({computedQty} {donViTinh}) vượt quá tồn kho hiện tại ({currentTotal} {donViTinh})."
                };
            }
        }

        int delta = ComputeDelta(loaiPhatSinh, computedQty, request.SoLuongChan, request.SoLuongLe, dinhLuong);
        var (chan, le) = InventoryQuantityHelper.SplitQuantity(computedQty, dinhLuong);

        // Giữ nguyên phân loại nghiệp vụ (Xuất khách hàng / Xuất trung chuyển / Nhập trung chuyển) trên PhatSinhSanPham
        // trong khi TonKhoHienTai vẫn dùng targetLoaiHang ("Thành phẩm" / "Vỏ" / "Hàng đổi 1-1" / ...) để đồng bộ sổ cái tồn kho.
        string preservedLoaiNhapXuat = targetLoaiHang;
        if (string.Equals(targetLoaiHang, "Thành phẩm", StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(request.LoaiNhapXuat))
        {
            var rawLoai = request.LoaiNhapXuat.Trim();
            if (string.Equals(rawLoai, "Xuất khách hàng", StringComparison.OrdinalIgnoreCase)
                || string.Equals(rawLoai, "Xuất trung chuyển", StringComparison.OrdinalIgnoreCase)
                || string.Equals(rawLoai, "Nhập trung chuyển", StringComparison.OrdinalIgnoreCase))
            {
                preservedLoaiNhapXuat = rawLoai;
            }
            else if (isXuat)
            {
                preservedLoaiNhapXuat = !string.IsNullOrWhiteSpace(request.SoSTO) ? "Xuất trung chuyển" : "Xuất khách hàng";
            }
            else if (isNhap)
            {
                preservedLoaiNhapXuat = "Nhập trung chuyển";
            }
        }

        // Reset/enforce all server-computed fields (ignore any client-tampered values)
        request.Id = 0;
        request.LoaiPhatSinh = loaiPhatSinh;
        request.LoaiNhapXuat = preservedLoaiNhapXuat;
        request.TenSanPham = !string.IsNullOrWhiteSpace(request.TenSanPham) ? request.TenSanPham : productInfo?.TenSanPham;
        request.SoLuong = computedQty;
        request.DonViTinh = donViTinh;
        request.SoLuongChan = isDemKho ? (request.SoLuongChan ?? chan) : chan;
        request.SoLuongLe = isDemKho ? (request.SoLuongLe ?? le) : le;
        request.ThoiGian = request.ThoiGian ?? now;
        request.Status = "pending";
        request.StatusUpdateTonKho = "Pending";
        request.CheckStatus = "Unchecked";
        request.IsVerifiedExact = false;
        request.SoLuongThayDoi = delta;
        request.TonKhoTruocUpdate = null;
        request.TonKhoKyVong = null;
        request.TonKhoSauUpdate = null;
        request.ChenhLechUpdate = null;
        request.TonKhoHienTaiId = null;
        request.LastUpdateTonKhoTime = null;
        request.UpdateTonKhoNote = null;

        bool startedOwnTx = _context.Database.CurrentTransaction == null;
        using var tx = startedOwnTx ? await _context.Database.BeginTransactionAsync() : null;

        // 1. Insert PhatSinhSanPham first as Pending
        _context.PhatSinhSanPhams.Add(request);
        await _context.SaveChangesAsync();

        // 2. Apply to TonKhoHienTai & Post-Verify directly from DB
        var applyResult = await ApplyAndVerifyPhatSinhCoreAsync(
            request,
            productInfo,
            targetLoaiHang,
            delta,
            "InitialUpdate",
            nguoiThucHien ?? request.TenNhanVien ?? request.User);

        if (tx != null)
        {
            await tx.CommitAsync();
        }

        return applyResult;
    }

    private async Task<InventoryUpdateResult> ApplyAndVerifyPhatSinhCoreAsync(
        PhatSinhSanPham ps,
        Sanpham? productInfo,
        string targetLoaiHang,
        int delta,
        string actionType,
        string? nguoiThucHien)
    {
        var now = NowVn();
        bool isXuat = string.Equals(ps.LoaiPhatSinh, "Xuất", StringComparison.OrdinalIgnoreCase);
        bool isNhap = string.Equals(ps.LoaiPhatSinh, "Nhập", StringComparison.OrdinalIgnoreCase);
        bool isDemKho = string.Equals(ps.LoaiPhatSinh, "Đếm kho điều chỉnh", StringComparison.OrdinalIgnoreCase);

        int tonKhoTruoc = 0;
        int tonKhoKyVong = 0;
        int tonKhoSau = 0;
        int? targetTonKhoId = null;

        try
        {
            var tonKho = await FindMatchingTonKhoAsync(
                ps.KhohangId,
                ps.MaSanPham,
                ps.ViTri,
                ps.NgaySanXuat,
                ps.HanSuDung,
                targetLoaiHang,
                allowFallbackWithoutBatch: isXuat || isDemKho);

            int dinhLuong = (productInfo?.DinhLuong > 0)
                ? productInfo.DinhLuong.Value
                : (tonKho?.DinhLuong ?? 0);

            tonKhoTruoc = tonKho != null ? InventoryQuantityHelper.GetTonKhoTotal(tonKho, dinhLuong) : 0;
            tonKhoKyVong = isDemKho ? Math.Max(0, tonKhoTruoc + delta) : (tonKhoTruoc + delta);

            if (isXuat && (tonKho == null || tonKhoKyVong < 0))
            {
                string errMsg = tonKho == null
                    ? "Không tìm thấy dòng tồn kho tại vị trí để trừ."
                    : $"Tồn kho tại vị trí không đủ để trừ (tồn trước: {tonKhoTruoc}, cần xuất: {Math.Abs(delta)}).";

                tonKhoSau = tonKhoTruoc;
                int diff = tonKhoSau - tonKhoKyVong;

                ps.TonKhoHienTaiId = tonKho?.Id;
                ps.TonKhoTruocUpdate = tonKhoTruoc;
                ps.SoLuongThayDoi = delta;
                ps.TonKhoKyVong = tonKhoKyVong;
                ps.TonKhoSauUpdate = tonKhoSau;
                ps.ChenhLechUpdate = diff;
                ps.StatusUpdateTonKho = "Failed";
                ps.CheckStatus = "Failed";
                ps.IsVerifiedExact = false;
                ps.Status = "error";
                ps.LastUpdateTonKhoTime = now;
                ps.UpdateTonKhoNote = errMsg;
                _context.Entry(ps).State = EntityState.Modified;

                var failHistory = BuildHistoryRow(ps, actionType, nguoiThucHien, now, errMsg);
                _context.TonKhoUpdateHistories.Add(failHistory);
                await _context.SaveChangesAsync();

                return new InventoryUpdateResult
                {
                    Success = false,
                    Message = errMsg,
                    PhatSinh = ps,
                    History = failHistory
                };
            }

            if (tonKho != null)
            {
                InventoryQuantityHelper.ApplyTotalToTonKho(tonKho, tonKhoKyVong, dinhLuong);
                if (isNhap)
                {
                    tonKho.LoaiHang = targetLoaiHang;
                }
                _context.Entry(tonKho).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                targetTonKhoId = tonKho.Id;
            }
            else if (isNhap || (isDemKho && tonKhoKyVong > 0))
            {
                tonKho = new TonKhoHienTai
                {
                    KhohangId = ps.KhohangId ?? 1,
                    ViTri = ps.ViTri,
                    MaHang = ps.MaSanPham,
                    TenSanPham = !string.IsNullOrWhiteSpace(ps.TenSanPham) ? ps.TenSanPham : productInfo?.TenSanPham,
                    NgaySanXuat = ps.NgaySanXuat,
                    HanSuDung = ps.HanSuDung,
                    DinhLuong = dinhLuong,
                    LoaiHang = targetLoaiHang,
                    ThoiDiemGhiNhan = now
                };
                InventoryQuantityHelper.ApplyTotalToTonKho(tonKho, tonKhoKyVong, dinhLuong);
                _context.TonKhoHienTais.Add(tonKho);
                await _context.SaveChangesAsync();
                targetTonKhoId = tonKho.Id;
            }

            // Hậu kiểm: đọc lại trực tiếp từ DB bằng AsNoTracking để xác nhận 100%
            TonKhoHienTai? verifiedRow = null;
            if (targetTonKhoId.HasValue)
            {
                verifiedRow = await _context.TonKhoHienTais
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == targetTonKhoId.Value);
            }

            tonKhoSau = verifiedRow != null ? InventoryQuantityHelper.GetTonKhoTotal(verifiedRow, dinhLuong) : 0;
            int chenhLech = tonKhoSau - tonKhoKyVong;
            bool isExact = (verifiedRow != null || (isDemKho && tonKhoKyVong == 0)) && chenhLech == 0;

            string note = isExact
                ? "Cập nhật tồn kho & hậu kiểm khớp 100%."
                : $"Hậu kiểm phát hiện lệch: kỳ vọng {tonKhoKyVong}, thực tế DB {tonKhoSau} (lệch {chenhLech}).";

            ps.TonKhoHienTaiId = targetTonKhoId;
            ps.TonKhoTruocUpdate = tonKhoTruoc;
            ps.SoLuongThayDoi = delta;
            ps.TonKhoKyVong = tonKhoKyVong;
            ps.TonKhoSauUpdate = tonKhoSau;
            ps.ChenhLechUpdate = chenhLech;
            ps.StatusUpdateTonKho = isExact ? "Updated" : "Mismatch";
            ps.CheckStatus = isExact ? "Matched" : "Mismatch";
            ps.IsVerifiedExact = isExact;
            ps.Status = isExact ? "ok" : "error";
            ps.LastUpdateTonKhoTime = now;
            ps.UpdateTonKhoNote = note;
            _context.Entry(ps).State = EntityState.Modified;

            var history = BuildHistoryRow(ps, actionType, nguoiThucHien, now, isExact ? null : note);
            _context.TonKhoUpdateHistories.Add(history);
            await _context.SaveChangesAsync();

            return new InventoryUpdateResult
            {
                Success = isExact,
                Message = note,
                PhatSinh = ps,
                History = history
            };
        }
        catch (Exception ex)
        {
            string errMsg = $"Lỗi cập nhật tồn kho: {ex.Message}";
            ps.TonKhoHienTaiId = targetTonKhoId;
            ps.TonKhoTruocUpdate = tonKhoTruoc;
            ps.SoLuongThayDoi = delta;
            ps.TonKhoKyVong = tonKhoKyVong;
            ps.TonKhoSauUpdate = tonKhoTruoc;
            ps.ChenhLechUpdate = tonKhoTruoc - tonKhoKyVong;
            ps.StatusUpdateTonKho = "Failed";
            ps.CheckStatus = "Failed";
            ps.IsVerifiedExact = false;
            ps.Status = "error";
            ps.LastUpdateTonKhoTime = now;
            ps.UpdateTonKhoNote = errMsg;
            _context.Entry(ps).State = EntityState.Modified;

            var history = BuildHistoryRow(ps, actionType, nguoiThucHien, now, errMsg);
            _context.TonKhoUpdateHistories.Add(history);
            await _context.SaveChangesAsync();

            return new InventoryUpdateResult
            {
                Success = false,
                Message = errMsg,
                PhatSinh = ps,
                History = history
            };
        }
    }

    private static TonKhoUpdateHistory BuildHistoryRow(
        PhatSinhSanPham ps,
        string actionType,
        string? nguoiThucHien,
        DateTime now,
        string? errorMessage)
    {
        return new TonKhoUpdateHistory
        {
            PhatSinhSanPhamId = ps.Id,
            TonKhoHienTaiId = ps.TonKhoHienTaiId,
            KhohangId = ps.KhohangId,
            MaSanPham = ps.MaSanPham,
            TenSanPham = ps.TenSanPham,
            ViTri = ps.ViTri,
            LoaiPhatSinh = ps.LoaiPhatSinh,
            LoaiNhapXuat = ps.LoaiNhapXuat,
            SoChungTu = !string.IsNullOrWhiteSpace(ps.SoSTO) ? ps.SoSTO : ps.SoShipment,
            ActionType = actionType,
            TonKhoTruocUpdate = ps.TonKhoTruocUpdate ?? 0,
            SoLuongThayDoi = ps.SoLuongThayDoi ?? 0,
            TonKhoKyVong = ps.TonKhoKyVong ?? 0,
            TonKhoSauUpdate = ps.TonKhoSauUpdate ?? 0,
            ChenhLech = ps.ChenhLechUpdate ?? 0,
            StatusUpdateTonKho = ps.StatusUpdateTonKho ?? "Pending",
            CheckStatus = ps.CheckStatus ?? "Unchecked",
            IsVerifiedExact = ps.IsVerifiedExact,
            ErrorMessage = errorMessage,
            NguoiThucHien = nguoiThucHien ?? ps.TenNhanVien ?? ps.User ?? "Hệ thống",
            ThoiGian = now
        };
    }

    /// <summary>
    /// Tính toán lại số tồn kho lý thuyết chuẩn từ TonKhoDauKy + toàn bộ PhatSinhSanPham cho kho.
    /// 100% thực hiện ở server.
    /// </summary>
    public async Task<Dictionary<string, int>> ComputeLedgerBalancesAsync(int khohangId)
    {
        var allSanphams = await _context.Sanphams.AsNoTracking().ToListAsync();
        var sanphamByCode = allSanphams
            .GroupBy(p => p.MaSanPham)
            .ToDictionary(
                g => g.Key,
                g => g.FirstOrDefault(p => p.KhohangId == khohangId) ?? g.First());

        var balances = new Dictionary<string, int>();

        var dauKies = await _context.TonKhoDauKies
            .AsNoTracking()
            .Where(t => t.KhohangId == khohangId)
            .ToListAsync();

        foreach (var dk in dauKies)
        {
            var sp = !string.IsNullOrWhiteSpace(dk.MaHang) && sanphamByCode.TryGetValue(dk.MaHang, out var foundSp) ? foundSp : null;
            string loaiHang = string.Equals(sp?.LoaiSanPham, "Vỏ", StringComparison.OrdinalIgnoreCase) ? "Vỏ" : "Thành phẩm";
            int dinhLuong = (sp?.DinhLuong > 0) ? sp.DinhLuong.Value : (dk.DinhLuong ?? 0);
            int total = InventoryQuantityHelper.GetTonKhoDauKyTotal(dk, dinhLuong);
            var key = BuildBucketKey(dk.ViTri, dk.MaHang, dk.NgaySanXuat, dk.HanSuDung, loaiHang);
            balances[key] = balances.GetValueOrDefault(key, 0) + total;
        }

        var phatSinhs = await _context.PhatSinhSanPhams
            .AsNoTracking()
            .Where(p => (!p.KhohangId.HasValue || p.KhohangId == khohangId))
            .OrderBy(p => p.ThoiGian)
            .ThenBy(p => p.Id)
            .ToListAsync();

        foreach (var ps in phatSinhs)
        {
            var sp = !string.IsNullOrWhiteSpace(ps.MaSanPham) && sanphamByCode.TryGetValue(ps.MaSanPham, out var foundSp) ? foundSp : null;
            string loaiHang = ResolveTargetLoaiHang(ps.LoaiNhapXuat, null, sp);
            int dinhLuong = (sp?.DinhLuong > 0) ? sp.DinhLuong.Value : 0;
            int delta = ComputeDelta(ps.LoaiPhatSinh, ps.SoLuong, ps.SoLuongChan, ps.SoLuongLe, dinhLuong);
            var key = BuildBucketKey(ps.ViTri, ps.MaSanPham, ps.NgaySanXuat, ps.HanSuDung, loaiHang);

            int cur = balances.GetValueOrDefault(key, 0);
            if (string.Equals(ps.LoaiPhatSinh, "Đếm kho điều chỉnh", StringComparison.OrdinalIgnoreCase))
            {
                balances[key] = Math.Max(0, cur + delta);
            }
            else
            {
                balances[key] = cur + delta;
            }
        }

        return balances;
    }

    /// <summary>
    /// Reupdate cho 1 phiếu PhatSinhSanPham bị lỗi / lệch / chưa cập nhật:
    /// Tính lại tồn kho lý thuyết chuẩn cho đúng vị trí + mã hàng + lô đó trên server,
    /// cập nhật TonKhoHienTai, hậu kiểm lại DB bằng AsNoTracking, và ghi lịch sử TonKhoUpdateHistory.
    /// Đảm bảo idempotent (không bị trừ/cộng trùng 2 lần).
    /// </summary>
    public async Task<InventoryUpdateResult> ReupdatePhatSinhAsync(int phatSinhId, string? nguoiThucHien)
    {
        var ps = await _context.PhatSinhSanPhams.FindAsync(phatSinhId);
        if (ps == null)
        {
            return new InventoryUpdateResult { Success = false, Message = "Không tìm thấy phiếu phát sinh." };
        }

        int khohangId = ps.KhohangId ?? 1;
        var now = NowVn();
        var productInfo = await GetSanphamAsync(ps.MaSanPham, khohangId);
        string targetLoaiHang = ResolveTargetLoaiHang(ps.LoaiNhapXuat, null, productInfo);
        int dinhLuong = (productInfo?.DinhLuong > 0) ? productInfo.DinhLuong.Value : 0;
        int delta = ComputeDelta(ps.LoaiPhatSinh, ps.SoLuong, ps.SoLuongChan, ps.SoLuongLe, dinhLuong);

        using var tx = await _context.Database.BeginTransactionAsync();

        try
        {
            var ledgerBalances = await ComputeLedgerBalancesAsync(khohangId);
            var bucketKey = BuildBucketKey(ps.ViTri, ps.MaSanPham, ps.NgaySanXuat, ps.HanSuDung, targetLoaiHang);
            int expectedLedgerTotal = ledgerBalances.GetValueOrDefault(bucketKey, 0);

            var holdRowsInBucket = await _context.TonKhoHienTais
                .AsNoTracking()
                .Where(t => t.IsHold &&
                            t.KhohangId == khohangId &&
                            t.MaHang == ps.MaSanPham &&
                            t.ViTri == ps.ViTri &&
                            t.NgaySanXuat == ps.NgaySanXuat &&
                            t.HanSuDung == ps.HanSuDung &&
                            (t.LoaiHang == targetLoaiHang || (targetLoaiHang == "Thành phẩm" && t.LoaiHang == null)))
                .ToListAsync();

            var tonKho = await FindMatchingTonKhoAsync(
                khohangId,
                ps.MaSanPham,
                ps.ViTri,
                ps.NgaySanXuat,
                ps.HanSuDung,
                targetLoaiHang,
                allowFallbackWithoutBatch: false);

            int effectiveDinhLuong = dinhLuong > 0 ? dinhLuong : (tonKho?.DinhLuong ?? 0);
            int currentHoldTotal = holdRowsInBucket.Sum(h => InventoryQuantityHelper.GetTonKhoTotal(h, effectiveDinhLuong));
            int expectedNormalTotal = Math.Max(0, expectedLedgerTotal - currentHoldTotal);
            int tonKhoTruoc = tonKho != null ? InventoryQuantityHelper.GetTonKhoTotal(tonKho, effectiveDinhLuong) : 0;

            if (expectedLedgerTotal < 0)
            {
                string errMsg = $"Không thể Reupdate vì tồn kho lý thuyết sau khi tính lại bị âm ({expectedLedgerTotal}). Vui lòng kiểm tra tồn kho đầu kỳ và các phiếu liên quan.";
                ps.TonKhoTruocUpdate = tonKhoTruoc;
                ps.SoLuongThayDoi = delta;
                ps.TonKhoKyVong = expectedLedgerTotal;
                ps.TonKhoSauUpdate = tonKhoTruoc;
                ps.ChenhLechUpdate = tonKhoTruoc - expectedLedgerTotal;
                ps.StatusUpdateTonKho = "Failed";
                ps.CheckStatus = "Failed";
                ps.IsVerifiedExact = false;
                ps.Status = "error";
                ps.LastUpdateTonKhoTime = now;
                ps.UpdateTonKhoNote = errMsg;
                _context.Entry(ps).State = EntityState.Modified;

                var failHist = BuildHistoryRow(ps, "Reupdate", nguoiThucHien, now, errMsg);
                _context.TonKhoUpdateHistories.Add(failHist);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return new InventoryUpdateResult
                {
                    Success = false,
                    Message = errMsg,
                    PhatSinh = ps,
                    History = failHist
                };
            }

            int? targetTonKhoId = tonKho?.Id;
            if (tonKho != null)
            {
                InventoryQuantityHelper.ApplyTotalToTonKho(tonKho, expectedNormalTotal, effectiveDinhLuong);
                tonKho.LoaiHang = targetLoaiHang;
                _context.Entry(tonKho).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                targetTonKhoId = tonKho.Id;
            }
            else if (expectedNormalTotal > 0)
            {
                tonKho = new TonKhoHienTai
                {
                    KhohangId = khohangId,
                    ViTri = ps.ViTri,
                    MaHang = ps.MaSanPham,
                    TenSanPham = !string.IsNullOrWhiteSpace(ps.TenSanPham) ? ps.TenSanPham : productInfo?.TenSanPham,
                    NgaySanXuat = ps.NgaySanXuat,
                    HanSuDung = ps.HanSuDung,
                    DinhLuong = effectiveDinhLuong,
                    LoaiHang = targetLoaiHang,
                    ThoiDiemGhiNhan = now
                };
                InventoryQuantityHelper.ApplyTotalToTonKho(tonKho, expectedNormalTotal, effectiveDinhLuong);
                _context.TonKhoHienTais.Add(tonKho);
                await _context.SaveChangesAsync();
                targetTonKhoId = tonKho.Id;
            }

            // Hậu kiểm đọc lại trực tiếp từ DB
            TonKhoHienTai? verifiedRow = null;
            if (targetTonKhoId.HasValue)
            {
                verifiedRow = await _context.TonKhoHienTais
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == targetTonKhoId.Value);
            }

            int tonKhoSau = (verifiedRow != null ? InventoryQuantityHelper.GetTonKhoTotal(verifiedRow, effectiveDinhLuong) : 0) + currentHoldTotal;
            int chenhLech = tonKhoSau - expectedLedgerTotal;
            bool isExact = (verifiedRow != null || expectedNormalTotal == 0) && chenhLech == 0;

            string note = isExact
                ? $"Reupdate thành công theo sổ cái tồn kho (trước: {tonKhoTruoc} -> sau: {tonKhoSau}, khớp 100%)."
                : $"Reupdate vẫn còn lệch: kỳ vọng {expectedLedgerTotal}, thực tế DB {tonKhoSau} (lệch {chenhLech}).";

            ps.TonKhoHienTaiId = targetTonKhoId;
            ps.TonKhoTruocUpdate = tonKhoTruoc;
            ps.SoLuongThayDoi = delta;
            ps.TonKhoKyVong = expectedLedgerTotal;
            ps.TonKhoSauUpdate = tonKhoSau;
            ps.ChenhLechUpdate = chenhLech;
            ps.StatusUpdateTonKho = isExact ? "Updated" : "Mismatch";
            ps.CheckStatus = isExact ? "Matched" : "Mismatch";
            ps.IsVerifiedExact = isExact;
            ps.Status = isExact ? "ok" : "error";
            ps.LastUpdateTonKhoTime = now;
            ps.UpdateTonKhoNote = note;
            _context.Entry(ps).State = EntityState.Modified;

            // Nếu đã khớp hoàn toàn cho bucket này, đồng bộ trạng thái cho các phiếu chưa kiểm/lỗi khác cùng bucket
            if (isExact)
            {
                var siblingUnverified = await _context.PhatSinhSanPhams
                    .Where(p => p.Id != ps.Id
                             && (!p.KhohangId.HasValue || p.KhohangId == khohangId)
                             && p.MaSanPham == ps.MaSanPham
                             && p.ViTri == ps.ViTri
                             && p.NgaySanXuat == ps.NgaySanXuat
                             && p.HanSuDung == ps.HanSuDung
                             && (!p.IsVerifiedExact || p.StatusUpdateTonKho != "Updated" || p.CheckStatus != "Matched"))
                    .ToListAsync();

                foreach (var sib in siblingUnverified)
                {
                    string sibLoai = ResolveTargetLoaiHang(sib.LoaiNhapXuat, null, productInfo);
                    if (sibLoai != targetLoaiHang) continue;

                    sib.TonKhoHienTaiId = targetTonKhoId;
                    sib.ChenhLechUpdate = 0;
                    sib.StatusUpdateTonKho = "Updated";
                    sib.CheckStatus = "Matched";
                    sib.IsVerifiedExact = true;
                    sib.Status = "ok";
                    sib.LastUpdateTonKhoTime = now;
                    sib.UpdateTonKhoNote = $"Đã đồng bộ khớp cùng phiếu #{ps.Id} (tồn hiện tại: {tonKhoSau}).";
                    _context.Entry(sib).State = EntityState.Modified;
                }
            }

            var history = BuildHistoryRow(ps, "Reupdate", nguoiThucHien, now, isExact ? null : note);
            _context.TonKhoUpdateHistories.Add(history);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return new InventoryUpdateResult
            {
                Success = isExact,
                Message = note,
                PhatSinh = ps,
                History = history
            };
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return new InventoryUpdateResult
            {
                Success = false,
                Message = $"Lỗi khi Reupdate: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Báo cáo cập nhật kho theo khoảng ngày (100% tính toán & đối chiếu lệch ở phía server).
    /// </summary>
    public async Task<object> GetUpdateReportAsync(int khohangId, DateTime fromDate, DateTime toDate)
    {
        var start = DateTime.SpecifyKind(fromDate.Date, DateTimeKind.Utc);
        var end = DateTime.SpecifyKind(toDate.Date.AddDays(1), DateTimeKind.Utc);

        var allSanphams = await _context.Sanphams.AsNoTracking().ToListAsync();
        var sanphamByCode = allSanphams
            .GroupBy(p => p.MaSanPham)
            .ToDictionary(
                g => g.Key,
                g => g.FirstOrDefault(p => p.KhohangId == khohangId) ?? g.First());

        var phatSinhs = await _context.PhatSinhSanPhams
            .AsNoTracking()
            .Where(p => (!p.KhohangId.HasValue || p.KhohangId == khohangId)
                     && p.ThoiGian >= start && p.ThoiGian < end)
            .OrderByDescending(p => p.ThoiGian)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

        var ledgerBalances = await ComputeLedgerBalancesAsync(khohangId);

        var currentTonKhos = await _context.TonKhoHienTais
            .AsNoTracking()
            .Where(t => t.KhohangId == khohangId)
            .ToListAsync();

        var actualByBucket = new Dictionary<string, int>();
        foreach (var tk in currentTonKhos)
        {
            var sp = !string.IsNullOrWhiteSpace(tk.MaHang) && sanphamByCode.TryGetValue(tk.MaHang, out var foundSp) ? foundSp : null;
            int dl = (sp?.DinhLuong > 0) ? sp.DinhLuong.Value : (tk.DinhLuong ?? 0);
            string lh = string.IsNullOrWhiteSpace(tk.LoaiHang) ? "Thành phẩm" : tk.LoaiHang;
            var key = BuildBucketKey(tk.ViTri, tk.MaHang, tk.NgaySanXuat, tk.HanSuDung, lh);
            actualByBucket[key] = actualByBucket.GetValueOrDefault(key, 0) + InventoryQuantityHelper.GetTonKhoTotal(tk, dl);
        }

        var psIds = phatSinhs.Select(p => p.Id).ToList();
        var historyCounts = await _context.TonKhoUpdateHistories
            .AsNoTracking()
            .Where(h => psIds.Contains(h.PhatSinhSanPhamId))
            .GroupBy(h => h.PhatSinhSanPhamId)
            .Select(g => new { PhatSinhSanPhamId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PhatSinhSanPhamId, x => x.Count);

        var items = new List<object>();
        int verifiedCount = 0;
        int errorCount = 0;

        foreach (var ps in phatSinhs)
        {
            var sp = !string.IsNullOrWhiteSpace(ps.MaSanPham) && sanphamByCode.TryGetValue(ps.MaSanPham, out var foundSp) ? foundSp : null;
            int dinhLuong = (sp?.DinhLuong > 0) ? sp.DinhLuong.Value : 0;
            string loaiHang = ResolveTargetLoaiHang(ps.LoaiNhapXuat, null, sp);
            int delta = ps.SoLuongThayDoi ?? ComputeDelta(ps.LoaiPhatSinh, ps.SoLuong, ps.SoLuongChan, ps.SoLuongLe, dinhLuong);
            var bucketKey = BuildBucketKey(ps.ViTri, ps.MaSanPham, ps.NgaySanXuat, ps.HanSuDung, loaiHang);

            int tonKhoLyThuyet = ledgerBalances.GetValueOrDefault(bucketKey, 0);
            int tonKhoHienTaiThucTe = actualByBucket.GetValueOrDefault(bucketKey, 0);
            int lechTonKhoHienTai = tonKhoHienTaiThucTe - tonKhoLyThuyet;

            string statusUpdate = string.IsNullOrWhiteSpace(ps.StatusUpdateTonKho) ? "Unchecked" : ps.StatusUpdateTonKho;
            string checkStatus = string.IsNullOrWhiteSpace(ps.CheckStatus) ? "Unchecked" : ps.CheckStatus;

            int lechSoVoiPhieu;
            if (ps.ChenhLechUpdate.HasValue && ps.ChenhLechUpdate.Value != 0)
            {
                lechSoVoiPhieu = ps.ChenhLechUpdate.Value;
            }
            else if (statusUpdate == "Pending" || statusUpdate == "Failed")
            {
                lechSoVoiPhieu = -delta;
            }
            else
            {
                lechSoVoiPhieu = lechTonKhoHienTai;
            }

            bool hasIssue = !ps.IsVerifiedExact
                || statusUpdate != "Updated"
                || checkStatus != "Matched"
                || (ps.ChenhLechUpdate.HasValue && ps.ChenhLechUpdate.Value != 0)
                || lechTonKhoHienTai != 0;

            if (hasIssue) errorCount++;
            else verifiedCount++;

            string effectiveCheckStatus = lechTonKhoHienTai != 0 ? "Mismatch" : checkStatus;
            string effectiveStatusUpdate = (statusUpdate == "Updated" && lechTonKhoHienTai != 0) ? "Mismatch" : statusUpdate;

            items.Add(new
            {
                ps.Id,
                ps.ThoiGian,
                ps.LoaiPhatSinh,
                ps.LoaiNhapXuat,
                ps.MaSanPham,
                TenSanPham = !string.IsNullOrWhiteSpace(ps.TenSanPham) ? ps.TenSanPham : sp?.TenSanPham,
                ps.ViTri,
                ps.NgaySanXuat,
                ps.HanSuDung,
                SoLuong = InventoryQuantityHelper.ComputeTotal(ps.SoLuong, ps.SoLuongChan, ps.SoLuongLe, dinhLuong),
                DonViTinh = InventoryQuantityHelper.GetDonViTinh(sp?.LoaiSanPham, loaiHang, ps.DonViTinh, sp?.DonViTinh),
                ps.SoLuongChan,
                ps.SoLuongLe,
                ps.Sothe,
                SoChungTu = !string.IsNullOrWhiteSpace(ps.SoSTO) ? ps.SoSTO : ps.SoShipment,
                ps.TenNhanVien,
                ps.User,
                ps.TonKhoTruocUpdate,
                SoLuongThayDoi = delta,
                ps.TonKhoKyVong,
                ps.TonKhoSauUpdate,
                ps.ChenhLechUpdate,
                TonKhoHienTaiThucTe = tonKhoHienTaiThucTe,
                TonKhoLyThuyet = tonKhoLyThuyet,
                LechTonKhoHienTai = lechTonKhoHienTai,
                LechSoVoiPhieu = lechSoVoiPhieu,
                StatusUpdateTonKho = effectiveStatusUpdate,
                CheckStatus = effectiveCheckStatus,
                IsVerifiedExact = !hasIssue,
                CanReupdate = hasIssue,
                ps.LastUpdateTonKhoTime,
                ps.UpdateTonKhoNote,
                HistoryCount = historyCounts.GetValueOrDefault(ps.Id, 0)
            });
        }

        var histories = await _context.TonKhoUpdateHistories
            .AsNoTracking()
            .Where(h => (!h.KhohangId.HasValue || h.KhohangId == khohangId)
                     && h.ThoiGian >= start && h.ThoiGian < end)
            .OrderByDescending(h => h.ThoiGian)
            .ThenByDescending(h => h.Id)
            .ToListAsync();

        return new
        {
            Summary = new
            {
                TotalCount = items.Count,
                VerifiedCount = verifiedCount,
                ErrorOrMismatchCount = errorCount
            },
            Items = items,
            Histories = histories
        };
    }
}
