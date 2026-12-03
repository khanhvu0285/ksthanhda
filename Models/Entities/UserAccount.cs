namespace Hotel.Models.Entities;

public class UserAccount
{
    public string? UserName { get; set; }
    public string? PasswordHash { get; set; }
    public int? Status { get; set; }
    public Guid? SecurityStamp { get; set; }
    public DateTime? LastLogin { get; set; }
    public int? AccessFailedCount { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public DateTime? LastFailedLoginAt { get; set; }
    public DateTime? PasswordChangedAt { get; set; }
    public string? HoTen { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? SoGiayTo { get; set; }
    public DateTime? NgaySinh { get; set; }
    public int? GioiTinh { get; set; }
    public string? DiaChi { get; set; }
    public string? GhiChu { get; set; }
    public string? CurrentUser { get; set; }
}
