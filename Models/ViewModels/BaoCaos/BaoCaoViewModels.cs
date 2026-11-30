using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.BaoCaos;

public class KiemTraDotXuatPhongItem
{
    public Guid PhongId { get; set; }
    public string SoPhong { get; set; } = string.Empty;
    public int Tang { get; set; }
    public string TenLoaiPhong { get; set; } = string.Empty;
    public int TrangThaiPhong { get; set; }
    public Guid? LuuTruId { get; set; }
    public Guid? PhieuTinhTienId { get; set; }
    public string? TenKhachDaiDien { get; set; }
    public int SoKhachThucTe { get; set; }
    public int SucChuaToiDa { get; set; }
    public DateTime? GioNhanPhong { get; set; }
    public DateTime? GioTraDuKien { get; set; }
    public bool CoXuatHoaDon { get; set; }
    public decimal TongChiPhi { get; set; }
    public decimal TongDaThu { get; set; }
    public decimal ConNo { get; set; }
    public int SoCanhBaoDangMo { get; set; }
    public bool QuaGioTra { get; set; }
    public bool BatThuongDoiSoat { get; set; }
}

public class DoanhThuTheoLoaiItem
{
    public int LoaiDong { get; set; }
    public string TenLoai { get; set; } = string.Empty;
    public int SoDong { get; set; }
    public decimal TongTien { get; set; }
}

public class ThanhToanTheoPhuongThucItem
{
    public int PhuongThuc { get; set; }
    public string TenPhuongThuc { get; set; } = string.Empty;
    public decimal TongThu { get; set; }
    public decimal TongHoan { get; set; }
    public decimal ThucThu => TongThu - TongHoan;
}

public class BaoCaoCaThuNganItem
{
    public Guid CaThuNganId { get; set; }
    public string NguoiDung { get; set; } = string.Empty;
    public DateTime? ThoiGianMo { get; set; }
    public DateTime? ThoiGianDong { get; set; }
    public int TrangThai { get; set; }
    public decimal TienDauCa { get; set; }
    public decimal TienMatDuKien { get; set; }
    public decimal TienMatThucTe { get; set; }
    public decimal ChenhLech { get; set; }
}

public class LuuTruKhongHoaDonItem
{
    public Guid LuuTruId { get; set; }
    public Guid? PhieuTinhTienId { get; set; }
    public string SoPhong { get; set; } = string.Empty;
    public int? Tang { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public DateTime? GioNhanPhong { get; set; }
    public DateTime? GioTraThucTe { get; set; }
    public int TrangThai { get; set; }
    public decimal TongChiPhi { get; set; }
    public decimal TongDaThu { get; set; }
    public decimal ConNo { get; set; }
}

public class DieuChinhPhieuTinhTienItem
{
    public Guid PhieuTinhTienId { get; set; }
    public string SoPhong { get; set; } = string.Empty;
    public int? Tang { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public int LoaiDong { get; set; }
    public string DienGiai { get; set; } = string.Empty;
    public decimal ThanhTien { get; set; }
    public string? LyDoDieuChinh { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
}

public class BaoCaoIndexViewModel
{
    public DateTime TuNgay { get; set; }
    public DateTime DenNgay { get; set; }
    public string? Tab { get; set; }

    // KPI tong quan ky bao cao
    public decimal TongDoanhThuKy { get; set; }
    public decimal TongThucThuKy { get; set; }
    public decimal TongHoanTienKy { get; set; }
    public decimal TongCongNoHienTai { get; set; }
    public decimal TongTienMatKhauTruCocKy { get; set; }
    public int TongLuotCheckInKy { get; set; }
    public int TongLuotKhongHoaDonKy { get; set; }
    public int TongCanhBaoDangMo { get; set; }

    // Tab 1: Kiem tra dot xuat hien trang phong
    public IReadOnlyList<KiemTraDotXuatPhongItem> SpotCheckRooms { get; set; } = [];

    // Tab 2: Doanh thu & Thu chi & Ca thu ngan
    public IReadOnlyList<DoanhThuTheoLoaiItem> DoanhThuTheoLoais { get; set; } = [];
    public IReadOnlyList<ThanhToanTheoPhuongThucItem> ThanhToanTheoPhuongThucs { get; set; } = [];
    public IReadOnlyList<BaoCaoCaThuNganItem> CaThuNgans { get; set; } = [];

    // Tab 3: Kiem soat chong that thoat (Khong hoa don, Giam gia/Dieu chinh, Canh bao mo)
    public IReadOnlyList<LuuTruKhongHoaDonItem> LuuTruKhongHoaDons { get; set; } = [];
    public IReadOnlyList<DieuChinhPhieuTinhTienItem> DieuChinhPhieuTinhTiens { get; set; } = [];
    public IReadOnlyList<CanhBaoDoiSoat> OpenAlerts { get; set; } = [];
}
