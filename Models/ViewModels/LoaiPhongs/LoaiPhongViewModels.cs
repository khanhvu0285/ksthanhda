using System.ComponentModel.DataAnnotations;
using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.LoaiPhongs;

public class LoaiPhongSaveViewModel
{
    public Guid? LoaiPhongId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên loại phòng.")]
    [StringLength(100, ErrorMessage = "Tên loại phòng tối đa 100 ký tự.")]
    [Display(Name = "Tên loại phòng")]
    public string TenLoaiPhong { get; set; } = string.Empty;

    [Range(0, 999999999, ErrorMessage = "Giá giờ không hợp lệ.")]
    [Display(Name = "Giá theo giờ (VNĐ)")]
    public decimal GiaGio { get; set; }

    [Range(0, 999999999, ErrorMessage = "Giá qua đêm không hợp lệ.")]
    [Display(Name = "Giá qua đêm (VNĐ)")]
    public decimal GiaQuaDem { get; set; }

    [Range(0, 999999999, ErrorMessage = "Giá theo ngày không hợp lệ.")]
    [Display(Name = "Giá theo ngày (VNĐ)")]
    public decimal GiaNgay { get; set; }

    [Range(0, 999999999, ErrorMessage = "Giá phụ thu quá giờ không hợp lệ.")]
    [Display(Name = "Phụ thu quá giờ (VNĐ)")]
    public decimal GiaPhuThuQuaGio { get; set; }

    [Range(0, 999999999, ErrorMessage = "Giá 1/3 đơn giá qua đêm không hợp lệ.")]
    [Display(Name = "1/3 đơn giá qua đêm (VNĐ)")]
    public decimal Gia1Phan3QuaDem { get; set; }

    [Range(0, 999999999, ErrorMessage = "Giá 1/2 đơn giá qua đêm không hợp lệ.")]
    [Display(Name = "1/2 đơn giá qua đêm (VNĐ)")]
    public decimal Gia1Phan2QuaDem { get; set; }

    [Range(1, 50, ErrorMessage = "Số khách tối đa từ 1 đến 50.")]
    [Display(Name = "Số khách tối đa")]
    public int SoKhachToiDa { get; set; } = 2;

    [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Trạng thái")]
    public int TrangThai { get; set; } = 1;
}

public class LoaiPhongIndexViewModel
{
    public IReadOnlyList<LoaiPhong> Items { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? TrangThaiFilter { get; set; }
    public bool CoQuyenQuanTri { get; set; }
    public LoaiPhongSaveViewModel CreateForm { get; set; } = new();
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
}
