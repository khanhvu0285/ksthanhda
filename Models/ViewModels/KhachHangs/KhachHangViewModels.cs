using System.ComponentModel.DataAnnotations;
using Hotel.Models.Entities;
using Microsoft.AspNetCore.Http;

namespace Hotel.Models.ViewModels.KhachHangs;

public class KhachHangSaveViewModel
{
    public Guid? KhachHangId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ tên khách hàng.")]
    [StringLength(120, ErrorMessage = "Họ tên tối đa 120 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime? NgaySinh { get; set; }

    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string? SoDienThoai { get; set; }

    [StringLength(30, ErrorMessage = "Số CCCD/giấy tờ tối đa 30 ký tự.")]
    [Display(Name = "Số CCCD / Giấy tờ")]
    public string? SoGiayTo { get; set; }

    [Display(Name = "Giới tính")]
    public int? GioiTinh { get; set; } = 1;

    [StringLength(60, ErrorMessage = "Quốc tịch tối đa 60 ký tự.")]
    [Display(Name = "Quốc tịch")]
    public string? QuocTich { get; set; } = "Việt Nam";

    [Display(Name = "Địa chỉ")]
    public string? DiaChi { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? GhiChu { get; set; }

    [Display(Name = "Trạng thái")]
    public int TrangThai { get; set; } = 1;

    [Display(Name = "Ảnh CCCD mặt trước")]
    public IFormFile? FileCccdMatTruoc { get; set; }

    [Display(Name = "Ảnh CCCD mặt sau")]
    public IFormFile? FileCccdMatSau { get; set; }
}

public class KhachHangIndexViewModel
{
    public IReadOnlyList<KhachHang> Items { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? TrangThaiFilter { get; set; }
    public bool CoQuyenQuanTri { get; set; }
    public KhachHangSaveViewModel CreateForm { get; set; } = new();
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
}
