namespace Hotel.Models.Entities;

public class HoaDonTaiChinh
{
    public Guid? HoaDonTaiChinhId { get; set; }
    public Guid? PhieuTinhTienId { get; set; }
    public Guid? LuuTruId { get; set; }
    public string? SoPhong { get; set; }
    public int? Tang { get; set; }
    public string? TenKhachHang { get; set; }
    public DateTime? GioNhanPhong { get; set; }
    public DateTime? GioTraDuKien { get; set; }
    public DateTime? GioTraThucTe { get; set; }
    public bool CoXuatHoaDon { get; set; }
    public string? SoHoaDon { get; set; }
    public string? KyHieuMau { get; set; }
    public DateTime? NgayLap { get; set; }
    public DateTime? NgayNghiepVu { get; set; }
    public string? TenDonVi { get; set; }
    public string? MaSoThue { get; set; }
    public string? DiaChi { get; set; }
    public string? EmailNhan { get; set; }
    public string? HinhThucThanhToanText { get; set; }
    public decimal? ThueSuatVat { get; set; }
    public bool GiaDaGomVat { get; set; } = true;
    public decimal TienTruocThue { get; set; }
    public decimal TienThueVat { get; set; }
    public decimal TongThanhToan { get; set; }
    public int? TrangThai { get; set; }
    public string? LyDoHuy { get; set; }
    public string? GhiChu { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? ModifyBy { get; set; }
    public DateTime? ModifyDate { get; set; }
    public string? CurrentUser { get; set; }
}
