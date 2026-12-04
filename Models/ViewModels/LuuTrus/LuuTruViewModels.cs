using System.ComponentModel.DataAnnotations;
using Hotel.Common;
using Hotel.Models.Entities;
using Hotel.Services;
using Microsoft.AspNetCore.Http;

namespace Hotel.Models.ViewModels.LuuTrus;

public class CheckInViewModel
{
    public Guid? DatPhongId { get; set; }
    public Guid? ChiTietDatPhongId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phòng nhận.")]
    public Guid PhongId { get; set; }

    public Guid? KhachHangId { get; set; }

    // Khach di cung o chung phong (co the chon tu danh sach hoac nhap moi day du thong tin + CCCD)
    public List<Guid> KhachCungPhongIds { get; set; } = [];

    public List<KhachDiCungCheckInDto> KhachDiCung { get; set; } = [];

    // Ho tro tao nhanh khach moi ngay luc Check-in
    [StringLength(120)]
    public string? TenKhachMoi { get; set; }

    [StringLength(20)]
    public string? SoDienThoaiMoi { get; set; }

    [StringLength(30)]
    public string? SoGiayToMoi { get; set; }

    public int? GioiTinhMoi { get; set; }

    public DateTime? NgaySinhMoi { get; set; }

    [Range(1900, 2100, ErrorMessage = "Năm sinh không hợp lệ (1900-2100).")]
    public int? NamSinhMoi { get; set; }

    public IFormFile? FileCccdMatTruoc { get; set; }
    public IFormFile? FileCccdMatSau { get; set; }

    [Range(1, 3, ErrorMessage = "Hình thức thuê không hợp lệ.")]
    public int HinhThucThue { get; set; } = 3;

    [Range(0, 999999999, ErrorMessage = "Đơn giá áp dụng không hợp lệ.")]
    public decimal? DonGiaTuyChinh { get; set; }

    public DateTime? GioTraDuKien { get; set; }

    [Range(1, 20, ErrorMessage = "Số người ở từ 1 đến 20.")]
    public int SoNguoiO { get; set; } = 1;

    public bool CoXuatHoaDon { get; set; }

    [StringLength(200)]
    public string? TenDonVi { get; set; }

    [StringLength(30)]
    public string? MaSoThue { get; set; }

    [StringLength(300)]
    public string? DiaChi { get; set; }

    [StringLength(150)]
    public string? EmailNhan { get; set; }

    public bool XacNhanVuotSucChua { get; set; }
    public bool XacNhanBoQuaCanhBao { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

public class DoiPhongViewModel
{
    [Required]
    public Guid LuuTruId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phòng mới.")]
    public Guid DenPhongId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do đổi phòng.")]
    [StringLength(500)]
    public string LyDo { get; set; } = string.Empty;

    public bool GiuNguyenGiaCu { get; set; } = true;

    public bool XacNhanVuotSucChua { get; set; }
}

public class CheckOutViewModel
{
    [Required]
    public Guid LuuTruId { get; set; }

    [Range(0, 999999999)]
    public decimal PhuThuQuaGio { get; set; }

    [Range(0, 999999999)]
    public decimal ThuThemTien { get; set; }

    public int PhuongThucThanhToan { get; set; } = 1;

    public bool CoXuatHoaDon { get; set; }

    [StringLength(200)]
    public string? TenDonVi { get; set; }

    [StringLength(30)]
    public string? MaSoThue { get; set; }

    [StringLength(300)]
    public string? DiaChi { get; set; }

    [StringLength(150)]
    public string? EmailNhan { get; set; }

    public bool XacNhanVuotSucChua { get; set; }
    public bool XacNhanBoQuaCanhBao { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

public class KhachDiCungCheckInDto
{
    public Guid? KhachHangId { get; set; }

    [StringLength(120)]
    public string? HoTen { get; set; }

    [StringLength(20)]
    public string? SoDienThoai { get; set; }

    [StringLength(30)]
    public string? SoGiayTo { get; set; }

    public int? GioiTinh { get; set; }

    public DateTime? NgaySinh { get; set; }

    [Range(1900, 2100, ErrorMessage = "Năm sinh không hợp lệ (1900-2100).")]
    public int? NamSinh { get; set; }

    public IFormFile? FileCccdMatTruoc { get; set; }
    public IFormFile? FileCccdMatSau { get; set; }

    public bool XacNhanVuotSucChua { get; set; }
}

public class ThemKhachOGhepViewModel
{
    [Required]
    public Guid LuuTruId { get; set; }

    public Guid? KhachHangId { get; set; }

    [StringLength(120)]
    public string? TenKhachMoi { get; set; }

    [StringLength(20)]
    public string? SoDienThoaiMoi { get; set; }

    [StringLength(30)]
    public string? SoGiayToMoi { get; set; }

    public int? GioiTinhMoi { get; set; }

    public DateTime? NgaySinhMoi { get; set; }

    [Range(1900, 2100, ErrorMessage = "Năm sinh không hợp lệ (1900-2100).")]
    public int? NamSinhMoi { get; set; }

    public IFormFile? FileCccdMatTruoc { get; set; }
    public IFormFile? FileCccdMatSau { get; set; }

    public bool XacNhanVuotSucChua { get; set; }
}

public class DoiNguoiDaiDienViewModel
{
    [Required]
    public Guid LuuTruId { get; set; }

    public Guid? KhachHangId { get; set; }

    [StringLength(120)]
    public string? TenKhachMoi { get; set; }

    [StringLength(20)]
    public string? SoDienThoaiMoi { get; set; }

    [StringLength(30)]
    public string? SoGiayToMoi { get; set; }

    public int? GioiTinhMoi { get; set; }

    public DateTime? NgaySinhMoi { get; set; }

    [Range(1900, 2100, ErrorMessage = "Năm sinh không hợp lệ (1900-2100).")]
    public int? NamSinhMoi { get; set; }

    public IFormFile? FileCccdMatTruoc { get; set; }
    public IFormFile? FileCccdMatSau { get; set; }

    public bool XacNhanVuotSucChua { get; set; }
}

public class LuuTruIndexViewModel
{
    public IReadOnlyList<LuuTru> Items { get; set; } = [];
    public Dictionary<Guid, PhieuTinhTien> PhieuTinhTienByLuuTru { get; set; } = [];
    public Dictionary<Guid, List<LuuTruKhach>> KhachByLuuTru { get; set; } = [];
    public Dictionary<Guid, StayDurationSummary> DurationByLuuTru { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? TrangThaiFilter { get; set; }
    public bool? CoXuatHoaDonFilter { get; set; }
    public IReadOnlyList<SelectOptionItem> PhongTrongOptions { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> KhachHangOptions { get; set; } = [];
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
    public decimal TongConNoAll { get; set; }
}

public class LuuTruNhanPhongViewModel
{
    public Phong Phong { get; set; } = new();
    public LoaiPhong? LoaiPhong { get; set; }
    public DatPhong? Booking { get; set; }
    public ChiTietDatPhong? ChiTietBooking { get; set; }
    public int HinhThucThueMacDinh { get; set; } = 3;
    public decimal DonGiaMacDinh { get; set; }
    public DateTime? GioTraDuKienMacDinh { get; set; }
    public IReadOnlyList<SelectOptionItem> KhachHangOptions { get; set; } = [];
    public Dictionary<string, KhachHangOptionMeta> KhachHangMeta { get; set; } = [];
    public LuuTruCheckInScheduleWarningViewModel? ScheduleWarning { get; set; }
    public int BusinessDayStartHour { get; set; } = 6;
    public string ReturnUrl { get; set; } = "/Phong";
}

public class LuuTruCheckInScheduleWarningViewModel
{
    public bool HasConflict { get; set; }
    public bool HasHardRoomConflict { get; set; }
    public bool HasTightScheduleNotice { get; set; }
    public DateTime? RecommendedCheckoutBefore { get; set; }
    public int? RemainingSlotsAtNextCheckIn { get; set; }
    public string? Message { get; set; }
    public IReadOnlyList<Hotel.Models.ViewModels.DatPhongs.WindowBookingConflictItem> UpcomingBookings { get; set; } = [];
}

public sealed record KhachHangOptionMeta(
    string GioiTinhText,
    string NamSinh,
    string SoDienThoai,
    string SoGiayTo);

public sealed record CheckOutPreviewViewModel(
    Guid LuuTruId,
    Guid PhieuTinhTienId,
    string RoomLabel,
    string TenKhachHang,
    string HinhThucThueText,
    string DonViText,
    string GioNhanPhongText,
    string? GioTraDuKienText,
    string ThoiGianDaO,
    decimal SoLuongTinhTien,
    decimal DonGiaPhong,
    decimal TienPhongTamTinh,
    decimal TienDichVuKhac,
    decimal TongChiPhi,
    decimal TongDaThu,
    decimal ConNo,
    bool IsOvertime,
    string QuaGioText,
    decimal GiaPhuThuQuaGio,
    decimal GoiYPhuThuQuaGio,
    bool ApDungMienTangDonViViQuaGio,
    bool CoXuatHoaDon,
    string? TenDonVi = null,
    string? MaSoThue = null,
    string? DiaChi = null,
    string? EmailNhan = null);
