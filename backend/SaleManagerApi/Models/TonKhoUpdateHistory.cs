using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagerApi.Models;

[Table("tonkhoupdatehistory")]
public class TonKhoUpdateHistory
{
    [Key]
    public int Id { get; set; }

    public int PhatSinhSanPhamId { get; set; }

    public int? TonKhoHienTaiId { get; set; }

    public int? KhohangId { get; set; }

    [MaxLength(255)]
    public string? MaSanPham { get; set; }

    [MaxLength(500)]
    public string? TenSanPham { get; set; }

    [MaxLength(255)]
    public string? ViTri { get; set; }

    [MaxLength(50)]
    public string? LoaiPhatSinh { get; set; }

    [MaxLength(50)]
    public string? LoaiNhapXuat { get; set; }

    [MaxLength(255)]
    public string? SoChungTu { get; set; }

    [MaxLength(50)]
    public string ActionType { get; set; } = "InitialUpdate"; // InitialUpdate / Reupdate / Sync

    public int TonKhoTruocUpdate { get; set; }

    public int SoLuongThayDoi { get; set; }

    public int TonKhoKyVong { get; set; }

    public int TonKhoSauUpdate { get; set; }

    public int ChenhLech { get; set; }

    [MaxLength(50)]
    public string StatusUpdateTonKho { get; set; } = "Pending"; // Updated / Mismatch / Failed

    [MaxLength(50)]
    public string CheckStatus { get; set; } = "Unchecked"; // Matched / Mismatch / Failed

    public bool IsVerifiedExact { get; set; } = false;

    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }

    [MaxLength(255)]
    public string? NguoiThucHien { get; set; }

    public DateTime ThoiGian { get; set; }
}
