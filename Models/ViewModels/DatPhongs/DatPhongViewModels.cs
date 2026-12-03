using System.ComponentModel.DataAnnotations;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.DatPhongs;

public class DatPhongCreateViewModel
{
    public Guid? KhachHangId { get; set; }

    [StringLength(120, ErrorMessage = "Họ tên tối đa 120 ký tự.")]
    [Display(Name = "Tên khách hàng (nếu tạo mới nhanh)")]
    public string? TenKhachMoi { get; set; }

    [StringLength(20, ErrorMessage = "SĐT tối đa 20 ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string? SoDienThoaiMoi { get; set; }

    [StringLength(30, ErrorMessage = "CCCD tối đa 30 ký tự.")]
    [Display(Name = "Số CCCD")]
    public string? SoGiayToMoi { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime? NgaySinhMoi { get; set; }

    [Display(Name = "Giới tính")]
    public int? GioiTinhMoi { get; set; }

    [Display(Name = "Địa chỉ")]
    public string? DiaChiMoi { get; set; }

    public bool DatChuaXepPhong { get; set; }

    [Range(1, 50, ErrorMessage = "Số phòng dự kiến phải từ 1 đến 50.")]
    public int? SoPhongDuKien { get; set; }

    public List<Guid> PhongIds { get; set; } = [];

    public int NguonDat { get; set; } = 1;
    public int HinhThucThue { get; set; } = 3;

    [Range(1, 50, ErrorMessage = "Số khách dự kiến phải từ 1 đến 50.")]
    public int? SoNguoiDuKien { get; set; } = 1;

    [Required(ErrorMessage = "Vui lòng chọn ngày nhận dự kiến.")]
    public DateTime NgayNhanDuKien { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Vui lòng chọn ngày trả dự kiến.")]
    public DateTime NgayTraDuKien { get; set; } = DateTime.Now.AddDays(1);

    [Range(0, 999999999, ErrorMessage = "Tiền cọc không hợp lệ.")]
    public decimal TienCoc { get; set; }

    public int PhuongThucCoc { get; set; } = 1;

    public bool XacNhanVuotSucChua { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

public class DatPhongHuyViewModel
{
    [Required]
    public Guid DatPhongId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do hủy đặt phòng.")]
    [StringLength(500)]
    public string LyDoHuy { get; set; } = string.Empty;

    public int TrangThaiHuy { get; set; } = 3; // 3: DaHuy, 4: NoShow
}

public class DatPhongIndexViewModel
{
    public IReadOnlyList<DatPhong> Items { get; set; } = [];
    public Dictionary<Guid, List<ChiTietDatPhong>> ChiTietByDatPhong { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? TrangThaiFilter { get; set; }
    public bool CoQuyenQuanTri { get; set; }
    public bool CoCaDangMo { get; set; }
    public IReadOnlyList<SelectOptionItem> KhachHangOptions { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> PhongOptions { get; set; } = [];
    public IReadOnlyList<DatPhongRoomOption> RoomOptions { get; set; } = [];
    public DatPhongCreateViewModel CreateForm { get; set; } = new();
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
    public decimal TongCocAll { get; set; }
}

public class DatPhongRoomOption
{
    public Guid PhongId { get; set; }
    public string SoPhong { get; set; } = string.Empty;
    public int Tang { get; set; }
    public string TenLoaiPhong { get; set; } = string.Empty;
    public int TrangThaiPhong { get; set; }
    public string TrangThaiText { get; set; } = string.Empty;
    public int SoKhachToiDa { get; set; } = 2;
    public decimal GiaGio { get; set; }
    public decimal GiaQuaDem { get; set; }
    public decimal GiaNgay { get; set; }
}
