namespace Hotel.Models.Entities;

public class LuuTru
{
    public Guid? LuuTruId { get; set; }
    public Guid? DatPhongId { get; set; }
    public string? MaDatPhong { get; set; }
    public Guid? PhongId { get; set; }
    public string? SoPhong { get; set; }
    public int? Tang { get; set; }
    public string? TenLoaiPhong { get; set; }
    public Guid? KhachHangId { get; set; }
    public string? TenKhachHang { get; set; }
    public string? SoDienThoai { get; set; }
    public int? HinhThucThue { get; set; }
    public decimal? DonGiaApDung { get; set; }
    public DateTime? GioNhanPhong { get; set; }
    public DateTime? GioTraDuKien { get; set; }
    public DateTime? GioTraThucTe { get; set; }
    public int? SoNguoiO { get; set; }
    public bool CoXuatHoaDon { get; set; }
    public int? TrangThai { get; set; }
    public string? GhiChu { get; set; }
    public string? CurrentUser { get; set; }
}
