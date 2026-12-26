using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagerApi.Models;

[Table("sanpham")]
public class Sanpham
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int KhohangId { get; set; }

    [ForeignKey("KhohangId")]
    public Khohang? Khohang { get; set; }

    [Required]
    [MaxLength(255)]
    public string MaSanPham { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string TenSanPham { get; set; } = string.Empty;

    public int? DinhLuong { get; set; }

    [MaxLength(50)]
    public string? DonViTinh { get; set; }

    [MaxLength(100)]
    public string? PackType { get; set; }

    [MaxLength(100)]
    public string? PackSize { get; set; }

    public int? ShelfLife { get; set; }

    [Column(TypeName = "numeric(10,2)")]
    public decimal? ShelfLifeMonths { get; set; }

    /// <summary>
    /// Số tầng xếp chồng tối đa cho phép trong 1 dãy hàng (VD: 1, 2, 2.5, 3).
    /// Hai đầu dãy luôn xếp 1 tầng để an toàn -> Sức chứa dãy dài L = L * H - 2 * (H - 1) khi H > 1.
    /// </summary>
    [Column(TypeName = "numeric(10,2)")]
    public decimal? BlockStacking { get; set; }

    /// <summary>
    /// Đánh dấu sản phẩm mùa vụ Can Tết
    /// </summary>
    public bool IsCanTet { get; set; }

    /// <summary>
    /// Đánh dấu nhóm PET chính (390ml, 600ml, 1.5L, 2.25L cho Coke, Sprite, Fanta Orange)
    /// </summary>
    public bool IsPetCore { get; set; }

    public int? DodRuleId { get; set; }

    [ForeignKey("DodRuleId")]
    public DodRule? DodRule { get; set; }

    [Required]
    [MaxLength(50)]
    public string LoaiSanPham { get; set; } = "Thành phẩm";

    [MaxLength(255)]
    public string? MaVo { get; set; }

    [MaxLength(500)]
    public string? TenVo { get; set; }

    [MaxLength(50)]
    public string? DonViTinhVo { get; set; }
}
