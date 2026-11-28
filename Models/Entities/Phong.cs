namespace Hotel.Models.Entities;

public class Phong
{
    public Guid? PhongId { get; set; }
    public string? SoPhong { get; set; }
    public int? Tang { get; set; }
    public Guid? LoaiPhongId { get; set; }
    public string? TenLoaiPhong { get; set; }
    public decimal? GiaGio { get; set; }
    public decimal? GiaQuaDem { get; set; }
    public decimal? GiaNgay { get; set; }
    public int? TrangThaiPhong { get; set; }
    public string? GhiChu { get; set; }
    public string? CurrentUser { get; set; }
}
