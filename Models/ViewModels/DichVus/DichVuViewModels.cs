using System.ComponentModel.DataAnnotations;
using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.DichVus;

public class DichVuSaveViewModel
{
    public Guid? DichVuId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên dịch vụ.")]
    [StringLength(100, ErrorMessage = "Tên dịch vụ tối đa 100 ký tự.")]
    [Display(Name = "Tên dịch vụ")]
    public string TenDichVu { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "Đơn vị tính tối đa 30 ký tự.")]
    [Display(Name = "Đơn vị tính")]
    public string? DonViTinh { get; set; }

    [Range(0, 999999999, ErrorMessage = "Đơn giá không hợp lệ.")]
    [Display(Name = "Đơn giá (VNĐ)")]
    public decimal DonGia { get; set; }

    [Display(Name = "Nhóm dịch vụ")]
    public int NhomDichVu { get; set; } = 1;

    [Display(Name = "Trạng thái")]
    public int TrangThai { get; set; } = 1;
}

public class DichVuIndexViewModel
{
    public IReadOnlyList<DichVu> Items { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? NhomDichVuFilter { get; set; }
    public int? TrangThaiFilter { get; set; }
    public bool CoQuyenQuanTri { get; set; }
    public DichVuSaveViewModel CreateForm { get; set; } = new();
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
    public Dictionary<int, int> GroupCounts { get; set; } = [];
}
