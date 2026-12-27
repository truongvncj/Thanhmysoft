using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagerApi.Models;

[Table("tailieudinhkem")]
public class TaiLieuDinhKem
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("danhsachxetrongkho_id")]
    public Guid DanhsachxetrongkhoId { get; set; }

    [ForeignKey(nameof(DanhsachxetrongkhoId))]
    public Danhsachxetrongkho? Danhsachxetrongkho { get; set; }

    [Column("loai_chung_tu")]
    [MaxLength(100)]
    public string? LoaiChungTu { get; set; }

    [Column("so_chung_tu")]
    [MaxLength(200)]
    public string? SoChungTu { get; set; }

    [Column("ten_file")]
    [MaxLength(500)]
    public string TenFile { get; set; } = string.Empty;

    [Column("content_type")]
    [MaxLength(150)]
    public string ContentType { get; set; } = string.Empty;

    [Column("kich_thuoc")]
    public long KichThuoc { get; set; }

    [Column("du_lieu_file")]
    public byte[] DuLieuFile { get; set; } = Array.Empty<byte>();

    [Column("gio_dinh_kem")]
    public DateTime GioDinhKem { get; set; }

    [Column("user_dinh_kem")]
    [MaxLength(200)]
    public string UserDinhKem { get; set; } = string.Empty;

    // "LaiXe" hoặc "NhanVien"
    [Column("loai_nguoi_dinh_kem")]
    [MaxLength(30)]
    public string LoaiNguoiDinhKem { get; set; } = "LaiXe";

    [Column("ghi_chu")]
    [MaxLength(500)]
    public string? GhiChu { get; set; }
}
