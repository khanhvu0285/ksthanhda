namespace Hotel.Models.Entities;

public class LichSuTrangThaiPhong
{
    public Guid? LichSuId { get; set; }
    public Guid? PhongId { get; set; }
    public string? SoPhong { get; set; }
    public int? Tang { get; set; }
    public int? TuTrangThai { get; set; }
    public int? DenTrangThai { get; set; }
    public string? HanhDongNguon { get; set; }
    public Guid? LuuTruId { get; set; }
    public Guid? DatPhongId { get; set; }
    public string? GhiChu { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CurrentUser { get; set; }
}
