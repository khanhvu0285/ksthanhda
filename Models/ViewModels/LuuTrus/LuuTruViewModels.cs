using System.ComponentModel.DataAnnotations;
using Hotel.Common;
using Hotel.Models.Entities;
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

    public bool XacNhanVuotSucChua { get; set; }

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

    public bool XacNhanVuotSucChua { get; set; }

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

    public IFormFile? FileCccdMatTruoc { get; set; }
    public IFormFile? FileCccdMatSau { get; set; }
}

public class LuuTruIndexViewModel
{
    public IReadOnlyList<LuuTru> Items { get; set; } = [];
    public Dictionary<Guid, Folio> FolioByLuuTru { get; set; } = [];
    public Dictionary<Guid, List<LuuTruKhach>> KhachByLuuTru { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? TrangThaiFilter { get; set; }
    public bool? CoXuatHoaDonFilter { get; set; }
    public IReadOnlyList<SelectOptionItem> PhongTrongOptions { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> KhachHangOptions { get; set; } = [];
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
    public string ReturnUrl { get; set; } = "/Phong";
}
