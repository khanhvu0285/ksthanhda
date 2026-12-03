namespace Hotel.Models.Entities;

public class KhachHang
{
    public Guid? KhachHangId { get; set; }
    public string? HoTen { get; set; }
    public DateTime? NgaySinh { get; set; }
    public string? SoDienThoai { get; set; }
    public string? SoGiayTo { get; set; }
    public int? GioiTinh { get; set; }
    public string? QuocTich { get; set; }
    public string? DiaChi { get; set; }
    public byte[]? CccdMatTruoc { get; set; }
    public byte[]? CccdMatSau { get; set; }
    public bool CoCccdMatTruoc { get; set; }
    public bool CoCccdMatSau { get; set; }
    public string? GhiChu { get; set; }
    public int? TrangThai { get; set; }
    public string? CurrentUser { get; set; }
}
