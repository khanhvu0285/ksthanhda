namespace Hotel.Models.Entities;

public class DatPhong
{
    public Guid? DatPhongId { get; set; }
    public string? MaDatPhong { get; set; }
    public Guid? KhachHangId { get; set; }
    public string? TenKhachHang { get; set; }
    public string? SoDienThoai { get; set; }
    public int? NguonDat { get; set; }
    public DateTime? NgayNhanDuKien { get; set; }
    public DateTime? NgayTraDuKien { get; set; }
    public decimal? TongTienCoc { get; set; }
    public int? SoPhongDuKien { get; set; }
    public int? SoNguoiDuKien { get; set; }
    public int? HinhThucThueDuKien { get; set; }
    public int? TrangThai { get; set; }
    public string? LyDoHuy { get; set; }
    public string? GhiChu { get; set; }
    public string? CurrentUser { get; set; }
}
