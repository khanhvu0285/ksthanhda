namespace Hotel.Models.Dtos.Users;

public sealed class UserListItemDto
{
    public string UserName { get; set; } = string.Empty;
    public int Status { get; set; }
    public DateTime? LastLogin { get; set; }
    public int AccessFailedCount { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public DateTime? PasswordChangedAt { get; set; }
    public string RoleNames { get; set; } = string.Empty;
    public string? HoTen { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? SoGiayTo { get; set; }
    public DateTime? NgaySinh { get; set; }
    public int? GioiTinh { get; set; }
    public string? DiaChi { get; set; }
    public string? GhiChu { get; set; }
}
