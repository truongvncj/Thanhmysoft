using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagerApi.Models;

[Table("picker_tickets")]
public class PickerTicket
{
    [Key]
    public int Id { get; set; }

    public Guid DanhsachxetrongkhoId { get; set; }

    public int? LenhDieuChuyenNoiBoId { get; set; }

    public int KhohangId { get; set; }

    [MaxLength(50)]
    public string TicketType { get; set; } = string.Empty; // nhap | xuat | vo | trave | dcnb

    [MaxLength(100)]
    public string BienSo { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Sothe { get; set; } = string.Empty;

    [MaxLength(255)]
    public string TenLaiXe { get; set; } = string.Empty;

    [MaxLength(255)]
    public string TenNhaThauVanTai { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Status { get; set; } = "InProgress"; // InProgress | Completed

    [MaxLength(100)]
    public string PickerMnv { get; set; } = string.Empty;

    [MaxLength(255)]
    public string PickerName { get; set; } = string.Empty;

    public DateTime PickedAt { get; set; } = DateTime.UtcNow.AddHours(7);

    public DateTime? CompletedAt { get; set; }

    public ICollection<PickerTicketItem> Items { get; set; } = new List<PickerTicketItem>();

    public ICollection<PickerTicketConfirmLog> ConfirmLogs { get; set; } = new List<PickerTicketConfirmLog>();

    public ICollection<PickerTicketParticipant> Participants { get; set; } = new List<PickerTicketParticipant>();
}

[Table("picker_ticket_items")]
public class PickerTicketItem
{
    [Key]
    public int Id { get; set; }

    public int PickerTicketId { get; set; }

    [ForeignKey(nameof(PickerTicketId))]
    public PickerTicket? PickerTicket { get; set; }

    [MaxLength(255)]
    public string MaSanPham { get; set; } = string.Empty;

    [MaxLength(500)]
    public string TenSanPham { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ViTriDi { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ViTriYeuCau { get; set; } = string.Empty;

    public DateTime? NgaySanXuat { get; set; }

    public int SoLuongYeuCau { get; set; }

    public int SoLuongChanYeuCau { get; set; }

    public int SoLuongLeYeuCau { get; set; }

    [MaxLength(50)]
    public string DonViTinh { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ViTriThucTe { get; set; } = string.Empty;

    public int? SoLuongThucTe { get; set; }

    [MaxLength(1000)]
    public string? GhiChu { get; set; }
}

[Table("picker_ticket_confirm_logs")]
public class PickerTicketConfirmLog
{
    [Key]
    public int Id { get; set; }

    public int PickerTicketId { get; set; }

    [ForeignKey(nameof(PickerTicketId))]
    public PickerTicket? PickerTicket { get; set; }

    public int PickerTicketItemId { get; set; }

    [ForeignKey(nameof(PickerTicketItemId))]
    public PickerTicketItem? PickerTicketItem { get; set; }

    [MaxLength(255)]
    public string MaSanPham { get; set; } = string.Empty;

    [MaxLength(500)]
    public string TenSanPham { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ViTriDi { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ViTriYeuCau { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ViTriThucTe { get; set; } = string.Empty;

    public DateTime? NgaySanXuat { get; set; }

    public int SoLuongDaCau { get; set; }

    [MaxLength(50)]
    public string DonViTinh { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ConfirmedByMnv { get; set; } = string.Empty;

    [MaxLength(255)]
    public string ConfirmedByName { get; set; } = string.Empty;

    public DateTime ConfirmedAt { get; set; } = DateTime.UtcNow.AddHours(7);
}

[Table("picker_ticket_participants")]
public class PickerTicketParticipant
{
    [Key]
    public int Id { get; set; }

    public int PickerTicketId { get; set; }

    [ForeignKey(nameof(PickerTicketId))]
    public PickerTicket? PickerTicket { get; set; }

    [MaxLength(100)]
    public string PickerMnv { get; set; } = string.Empty;

    [MaxLength(255)]
    public string PickerName { get; set; } = string.Empty;

    public bool IsPrimary { get; set; } = false;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow.AddHours(7);
}
