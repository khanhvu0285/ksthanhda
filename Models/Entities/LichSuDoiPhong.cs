namespace Hotel.Models.Entities;

public class LichSuDoiPhong
{
    public Guid? LichSuDoiPhongId { get; set; }
    public Guid? LuuTruId { get; set; }
    public Guid? TuPhongId { get; set; }
    public string? TuSoPhong { get; set; }
    public int? TuTang { get; set; }
    public Guid? DenPhongId { get; set; }
    public string? DenSoPhong { get; set; }
    public int? DenTang { get; set; }
    public string? LyDo { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CurrentUser { get; set; }
}
