using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagerApi.Models;

[Table("system_logs")]
public class SystemLog
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Thời điểm thực hiện (giờ Việt Nam UTC+7, nhất quán với toàn hệ thống).
    /// </summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow.AddHours(7);

    /// <summary>
    /// Nhóm log: "Login" (Đăng nhập) hoặc "Operation" (Thao tác phần hành).
    /// </summary>
    [MaxLength(30)]
    [Column("log_category")]
    public string LogCategory { get; set; } = "Operation";

    /// <summary>
    /// Hành động: "Login", "LoginFailed", "Create", "Update", "Delete".
    /// </summary>
    [MaxLength(30)]
    [Column("action_type")]
    public string ActionType { get; set; } = string.Empty;

    /// <summary>
    /// Phần hành (VD: "Đăng nhập", "Nhân viên", "Phân quyền", "Nhập / Xuất kho", "Sản phẩm", ...).
    /// </summary>
    [MaxLength(100)]
    [Column("module")]
    public string Module { get; set; } = string.Empty;

    /// <summary>
    /// Username / Số thẻ / Mã NVT của người thực hiện.
    /// </summary>
    [MaxLength(120)]
    [Column("username")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Tên hiển thị của người dùng.
    /// </summary>
    [MaxLength(200)]
    [Column("user_display_name")]
    public string UserDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Chức danh / Vai trò (Admin, Thủ kho, Bảo Vệ, Lái xe, Nhà vận tải...).
    /// </summary>
    [MaxLength(80)]
    [Column("user_role")]
    public string UserRole { get; set; } = string.Empty;

    /// <summary>
    /// Vị trí (Kho làm việc, Cổng đăng nhập, tọa độ/khu vực nếu có).
    /// </summary>
    [MaxLength(255)]
    [Column("location")]
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ IP của client.
    /// </summary>
    [MaxLength(100)]
    [Column("ip_address")]
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ MAC máy (LAN ARP / Local NIC) hoặc Mã thiết bị trình duyệt.
    /// </summary>
    [MaxLength(120)]
    [Column("mac_address")]
    public string MacAddress { get; set; } = string.Empty;

    /// <summary>
    /// Thông tin trình duyệt / Hệ điều hành.
    /// </summary>
    [MaxLength(300)]
    [Column("device_info")]
    public string DeviceInfo { get; set; } = string.Empty;

    /// <summary>
    /// Số Doc / ID đối tượng bị tác động (VD: số chứng từ, mã lệnh, ID, Username, mã hàng...).
    /// </summary>
    [MaxLength(200)]
    [Column("doc_id")]
    public string DocId { get; set; } = string.Empty;

    [MaxLength(16)]
    [Column("http_method")]
    public string HttpMethod { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("request_path")]
    public string RequestPath { get; set; } = string.Empty;

    [Column("status_code")]
    public int StatusCode { get; set; }

    [Column("is_success")]
    public bool IsSuccess { get; set; } = true;

    /// <summary>
    /// Mô tả ngắn gọn tác động của thao tác.
    /// </summary>
    [MaxLength(1000)]
    [Column("summary")]
    public string Summary { get; set; } = string.Empty;

    /// <summary>
    /// Chi tiết dữ liệu JSON (đã ẩn mật khẩu/thông tin nhạy cảm).
    /// </summary>
    [Column("detail_json")]
    public string? DetailJson { get; set; }
}
