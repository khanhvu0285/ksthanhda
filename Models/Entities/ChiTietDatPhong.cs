namespace Hotel.Models.Entities;

public class ChiTietDatPhong
{
    public Guid? ChiTietDatPhongId { get; set; }
    public Guid? DatPhongId { get; set; }
    public Guid? PhongId { get; set; }
    public string? SoPhong { get; set; }
    public int? Tang { get; set; }
    public string? TenLoaiPhong { get; set; }
    public int? HinhThucThue { get; set; }
    public decimal? DonGiaDuKien { get; set; }
    public int? TrangThai { get; set; }
    public string? CurrentUser { get; set; }
}
