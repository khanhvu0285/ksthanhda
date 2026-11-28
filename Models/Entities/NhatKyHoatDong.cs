namespace Hotel.Models.Entities;

public class NhatKyHoatDong
{
    public Guid? NhatKyId { get; set; }
    public string? TenBang { get; set; }
    public Guid? BanGhiId { get; set; }
    public string? HanhDong { get; set; }
    public string? NoiDung { get; set; }
    public string? DuLieuCu { get; set; }
    public string? DuLieuMoi { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CurrentUser { get; set; }
}
