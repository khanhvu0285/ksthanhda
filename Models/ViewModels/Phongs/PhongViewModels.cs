using System.ComponentModel.DataAnnotations;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.Phongs;

public class PhongSaveViewModel
{
    public Guid? PhongId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số phòng.")]
    [StringLength(20, ErrorMessage = "Số phòng tối đa 20 ký tự.")]
    [Display(Name = "Số phòng")]
    public string SoPhong { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tầng.")]
    [Range(0, 100, ErrorMessage = "Tầng phải từ 0 đến 100.")]
    [Display(Name = "Tầng")]
    public int Tang { get; set; } = 1;

    [Required(ErrorMessage = "Vui lòng chọn loại phòng.")]
    [Display(Name = "Loại phòng")]
    public Guid? LoaiPhongId { get; set; }

    [Display(Name = "Trạng thái khởi tạo")]
    public int TrangThaiPhong { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? GhiChu { get; set; }
}

public class PhongDoiTrangThaiViewModel
{
    [Required(ErrorMessage = "Mã phòng không hợp lệ.")]
    public Guid PhongId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn trạng thái mới.")]
    [Display(Name = "Trạng thái mới")]
    public int TrangThaiMoi { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    [Display(Name = "Ghi chú / Lý do")]
    public string? GhiChu { get; set; }
}

public sealed record PendingBookingInfo(
    Guid DatPhongId,
    Guid ChiTietDatPhongId,
    string MaDatPhong,
    Guid KhachHangId,
    string TenKhachHang,
    string? SoDienThoai,
    int HinhThucThue,
    decimal DonGiaDuKien,
    DateTime NgayNhanDuKien,
    DateTime NgayTraDuKien,
    decimal TongTienCoc);

public class PhongIndexViewModel
{
    public IReadOnlyList<Phong> Items { get; set; } = [];
    public Dictionary<Guid, LuuTru> ActiveStaysByPhong { get; set; } = [];
    public Dictionary<Guid, PendingBookingInfo> PendingBookingsByPhong { get; set; } = [];
    public Dictionary<Guid, LichSuTrangThaiPhong> LatestStatusLogsByPhong { get; set; } = [];
    public Dictionary<Guid, LichSuTrangThaiPhong> LatestCleanDoneLogsByPhong { get; set; } = [];
    public string? TuKhoa { get; set; }
    public Guid? LoaiPhongIdFilter { get; set; }
    public int? TrangThaiPhongFilter { get; set; }
    public int? TangFilter { get; set; }
    public bool CoQuyenQuanTri { get; set; }
    public bool CoQuyenXemGia { get; set; }
    public bool CoQuyenLeTan { get; set; }
    public bool ChiBuongPhong { get; set; }
    public IReadOnlyList<SelectOptionItem> LoaiPhongOptions { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> TrangThaiOptions { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> TangOptions { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> KhachHangOptions { get; set; } = [];
    public PhongSaveViewModel CreateForm { get; set; } = new();
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
    public Dictionary<int, int> FloorCounts { get; set; } = [];
}
