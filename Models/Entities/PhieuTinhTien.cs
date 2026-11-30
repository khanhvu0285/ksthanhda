namespace Hotel.Models.Entities;

public class PhieuTinhTien
{
    public Guid? PhieuTinhTienId { get; set; }
    public Guid? LuuTruId { get; set; }
    public Guid? PhongId { get; set; }
    public string? SoPhong { get; set; }
    public int? Tang { get; set; }
    public string? TenKhachHang { get; set; }
    public bool CoXuatHoaDon { get; set; }
    public DateTime? NgayNghiepVu { get; set; }
    public int? TrangThai { get; set; }
    public string? GhiChu { get; set; }
    public decimal TongChiPhi { get; set; }
    public decimal TongDaThu { get; set; }
    public decimal ConNo => TongChiPhi - TongDaThu;
    public string? CurrentUser { get; set; }
}

public class ChiTietPhieuTinhTien
{
    public Guid? ChiTietPhieuTinhTienId { get; set; }
    public Guid? PhieuTinhTienId { get; set; }
    public int? LoaiDong { get; set; }
    public Guid? DichVuId { get; set; }
    public string? TenDichVu { get; set; }
    public string? DonViTinh { get; set; }
    public int? NhomDichVu { get; set; }
    public string? DienGiai { get; set; }
    public decimal? SoLuong { get; set; }
    public decimal? DonGia { get; set; }
    public decimal? ThanhTien { get; set; }
    public string? LyDoDieuChinh { get; set; }
    public DateTime? NgayNghiepVu { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CurrentUser { get; set; }
}

public class ThanhToan
{
    public Guid? ThanhToanId { get; set; }
    public Guid? PhieuTinhTienId { get; set; }
    public Guid? DatPhongId { get; set; }
    public Guid? CaThuNganId { get; set; }
    public int? LoaiGiaoDich { get; set; }
    public int? PhuongThuc { get; set; }
    public decimal? SoTien { get; set; }
    public Guid? GiaoDichGocId { get; set; }
    public string? GhiChu { get; set; }
    public DateTime? NgayNghiepVu { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CurrentUser { get; set; }
}

public class PhanBoCoc
{
    public Guid? PhanBoCocId { get; set; }
    public Guid? DatPhongId { get; set; }
    public string? MaDatPhong { get; set; }
    public Guid? PhieuTinhTienId { get; set; }
    public decimal? SoTien { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? CurrentUser { get; set; }
}
