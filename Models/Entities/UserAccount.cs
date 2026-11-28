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
    public string? CurrentUser { get; set; }
}
