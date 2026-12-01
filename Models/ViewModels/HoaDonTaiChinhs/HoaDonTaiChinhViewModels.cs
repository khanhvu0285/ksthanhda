using System.ComponentModel.DataAnnotations;
using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.HoaDonTaiChinhs;

public class HoaDonTaiChinhSaveViewModel
{
    [Required]
    public Guid PhieuTinhTienId { get; set; }

    public Guid? HoaDonTaiChinhId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên công ty / đơn vị.")]
    [StringLength(200)]
    public string TenDonVi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mã số thuế.")]
    [StringLength(30)]
    public string MaSoThue { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ công ty.")]
    [StringLength(300)]
    public string DiaChi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email công ty để gửi hóa đơn.")]
    [EmailAddress(ErrorMessage = "Email công ty không đúng định dạng.")]
    [StringLength(150)]
    public string EmailNhan { get; set; } = string.Empty;

    [StringLength(30)]
    public string? KyHieuMau { get; set; } = "1C26TKS";

    [StringLength(60)]
    public string? HinhThucThanhToanText { get; set; }

    [Range(0, 100)]
    public decimal ThueSuatVat { get; set; } = 0m;

    public bool GiaDaGomVat { get; set; } = false;

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

public class HoaDonTaiChinhHuyViewModel
{
    [Required]
    public Guid HoaDonTaiChinhId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do hủy hóa đơn.")]
    [StringLength(300)]
    public string LyDoHuy { get; set; } = string.Empty;
}

public class HoaDonTaiChinhIndexViewModel
{
    public IReadOnlyList<HoaDonTaiChinh> Items { get; set; } = [];
    public IReadOnlyList<PhieuTinhTien> PhieuChoXuatHoaDon { get; set; } = [];
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    public int? TrangThaiFilter { get; set; }
    public string? TuKhoa { get; set; }
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
    public decimal TongTienHieuLucAll { get; set; }
}

public class HoaDonTaiChinhDetailViewModel
{
    public HoaDonTaiChinh HoaDon { get; set; } = new();
    public PhieuTinhTien PhieuTinhTien { get; set; } = new();
    public LuuTru LuuTru { get; set; } = new();
    public IReadOnlyList<ChiTietPhieuTinhTien> ChiTiet { get; set; } = [];
    public IReadOnlyList<ThanhToan> ThanhToans { get; set; } = [];
    public string TongTienBangChu { get; set; } = "Không đồng";
    public bool ChuaLapHoaDon { get; set; }
}
