namespace Hotel.Models.Entities;

public class CaThuNgan
{
    public Guid? CaThuNganId { get; set; }
    public string? NguoiDung { get; set; }
    public DateTime? ThoiGianMo { get; set; }
    public DateTime? ThoiGianDong { get; set; }
    public decimal? TienDauCa { get; set; }
    public decimal? TienMatDuKien { get; set; }
    public decimal? TienMatThucTe { get; set; }
    public decimal? ChenhLech { get; set; }
    public int? TrangThai { get; set; }
    public string? GhiChu { get; set; }
    public string? CurrentUser { get; set; }
}
