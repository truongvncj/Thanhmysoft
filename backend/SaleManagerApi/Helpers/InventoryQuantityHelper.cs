using SaleManagerApi.Models;

namespace SaleManagerApi.Helpers;

public static class InventoryQuantityHelper
{
    public const string DonViThanhPham = "Két/Thùng";
    public const string DonViVo = "Két/Cái/Pallet";

    public static (int Chan, int Le) SplitQuantity(int total, int dinhLuong)
    {
        if (dinhLuong > 0)
        {
            return (total / dinhLuong, total % dinhLuong);
        }

        return (0, total);
    }

    public static int ComputeTotal(int? soLuong, int? soLuongChan, int? soLuongLe, int dinhLuong)
    {
        if (soLuong.HasValue && soLuong.Value != 0)
        {
            return soLuong.Value;
        }

        int chan = soLuongChan ?? 0;
        int le = soLuongLe ?? 0;
        if (dinhLuong > 0)
        {
            return (chan * dinhLuong) + le;
        }

        return chan + le;
    }

    public static int GetTonKhoTotal(TonKhoHienTai tonKho, int dinhLuong)
    {
        int effectiveDinhLuong = (tonKho.DinhLuong.HasValue && tonKho.DinhLuong.Value > 0)
            ? tonKho.DinhLuong.Value
            : dinhLuong;

        if (effectiveDinhLuong > 0)
        {
            int fromParts = ((tonKho.SoLuongPalletChan ?? 0) * effectiveDinhLuong) + (tonKho.SoThungLe ?? 0);
            if (fromParts != 0)
            {
                return fromParts;
            }
            return tonKho.Tong ?? 0;
        }

        if (tonKho.Tong.HasValue && tonKho.Tong.Value != 0)
        {
            return tonKho.Tong.Value;
        }

        return (tonKho.SoThungLe ?? 0) + (tonKho.SoLuongPalletChan ?? 0);
    }

    public static int GetTonKhoDauKyTotal(TonKhoDauKy dauKy, int dinhLuong)
    {
        int effectiveDinhLuong = (dauKy.DinhLuong.HasValue && dauKy.DinhLuong.Value > 0)
            ? dauKy.DinhLuong.Value
            : dinhLuong;

        if (effectiveDinhLuong > 0)
        {
            int fromParts = ((dauKy.SoLuongPalletChan ?? 0) * effectiveDinhLuong) + (dauKy.SoThungLe ?? 0);
            if (fromParts != 0)
            {
                return fromParts;
            }
            return dauKy.Tong ?? 0;
        }

        if (dauKy.Tong.HasValue && dauKy.Tong.Value != 0)
        {
            return dauKy.Tong.Value;
        }

        return (dauKy.SoThungLe ?? 0) + (dauKy.SoLuongPalletChan ?? 0);
    }

    public static void ApplyTotalToTonKho(TonKhoHienTai tonKho, int total, int dinhLuong)
    {
        if (dinhLuong > 0)
        {
            tonKho.DinhLuong = dinhLuong;
        }

        int effectiveDinhLuong = (tonKho.DinhLuong.HasValue && tonKho.DinhLuong.Value > 0)
            ? tonKho.DinhLuong.Value
            : 0;

        var (chan, le) = SplitQuantity(total, effectiveDinhLuong);
        tonKho.SoLuongPalletChan = chan;
        tonKho.SoThungLe = le;
        tonKho.Tong = total;
    }

    public static string GetDonViTinh(string? loaiSanPham, string? loaiNhapXuat = null, string? requestedDonViTinh = null, string? productDonViTinh = null)
    {
        if (!string.IsNullOrWhiteSpace(productDonViTinh))
        {
            return productDonViTinh.Trim();
        }

        if (!string.IsNullOrWhiteSpace(requestedDonViTinh))
        {
            return requestedDonViTinh.Trim();
        }

        bool isVo =
            string.Equals(loaiSanPham, "Vỏ", StringComparison.OrdinalIgnoreCase) ||
            (!string.IsNullOrWhiteSpace(loaiNhapXuat) && loaiNhapXuat.Contains("vỏ", StringComparison.OrdinalIgnoreCase));

        return isVo ? DonViVo : DonViThanhPham;
    }
}
