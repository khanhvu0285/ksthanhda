namespace Hotel.Models.Entities;

public class UserRole
{
    public Guid? UserRoleId { get; set; }
    public string? UserName { get; set; }
    public int? RoleId { get; set; }
    public string? RoleName { get; set; }
    public string? CurrentUser { get; set; }
}
