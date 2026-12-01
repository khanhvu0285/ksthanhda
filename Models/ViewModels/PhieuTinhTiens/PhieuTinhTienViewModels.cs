using System.ComponentModel.DataAnnotations;
using Hotel.Common;
using Hotel.Models.Entities;
using Hotel.Services;

namespace Hotel.Models.ViewModels.PhieuTinhTiens;

public class ThemDongPhieuTinhTienViewModel
{
    [Required]
    public Guid PhieuTinhTienId { get; set; }

    [Required]
    public int LoaiDong { get; set; } // 2..6

    public Guid? DichVuId { get; set; }

    [StringLength(200)]
    public string? DienGiai { get; set; }

    [Range(0.01, 9999, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    public decimal SoLuong { get; set; } = 1;

    public decimal DonGia { get; set; }

    [StringLength(500)]
    public string? LyDoDieuChinh { get; set; }
}

public class SuaDongPhieuTinhTienViewModel
{
    [Required]
    public Guid ChiTietPhieuTinhTienId { get; set; }

    [Required]
    public Guid PhieuTinhTienId { get; set; }

    [StringLength(200)]
    public string? DienGiai { get; set; }

    [Range(0.01, 9999, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    public decimal SoLuong { get; set; } = 1;

    public decimal DonGia { get; set; }

    [StringLength(500)]
    public string? LyDoDieuChinh { get; set; }
}

public class XoaDongPhieuTinhTienViewModel
{
    [Required]
    public Guid ChiTietPhieuTinhTienId { get; set; }

    [Required]
    public Guid PhieuTinhTienId { get; set; }
}

public class GhiNhanThanhToanViewModel
{
    [Required]
    public Guid PhieuTinhTienId { get; set; }

    [Required]
    public int LoaiGiaoDich { get; set; } = 1; // 1 Thu, 3 Hoan tien

    [Required]
    public int PhuongThuc { get; set; } = 1; // 1 Tien mat, 2 CK, 3 The

    [Range(1, 999999999, ErrorMessage = "Số tiền phải lớn hơn 0.")]
    public decimal SoTien { get; set; }

    public Guid? GiaoDichGocId { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }

    public bool CoXuatHoaDon { get; set; }

    [StringLength(200)]
    public string? TenDonVi { get; set; }

    [StringLength(30)]
    public string? MaSoThue { get; set; }

    [StringLength(300)]
    public string? DiaChi { get; set; }

    [StringLength(150)]
    public string? EmailNhan { get; set; }
}

public class PhieuTinhTienDetailViewModel
{
    public PhieuTinhTien PhieuTinhTien { get; set; } = new();
    public LuuTru LuuTru { get; set; } = new();
    public IReadOnlyList<ChiTietPhieuTinhTien> ChiTiet { get; set; } = [];
    public IReadOnlyList<ThanhToan> ThanhToans { get; set; } = [];
    public IReadOnlyList<PhanBoCoc> PhanBoCocs { get; set; } = [];
    public IReadOnlyList<LichSuDoiPhong> LichSuDoiPhongs { get; set; } = [];
    public IReadOnlyList<LuuTruKhach> KhachTrongPhongs { get; set; } = [];
    public IReadOnlyList<DichVu> DichVuList { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> DichVuOptions { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> KhachHangOptions { get; set; } = [];
    public decimal GiaPhuThuQuaGioMacDinh { get; set; }
    public int SoKhachToiDa { get; set; } = 2;
    public bool CoCaThuNganMo { get; set; }
    public bool CoQuyenQuanTri { get; set; }
    public StayDurationSummary? ThoiGianOInfo { get; set; }
    public HoaDonTaiChinh? HoaDonTaiChinh { get; set; }
}

public class PhieuTinhTienIndexViewModel
{
    public IReadOnlyList<PhieuTinhTien> Items { get; set; } = [];
    public DateTime? NgayFilter { get; set; }
    public int? TrangThaiFilter { get; set; }
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
    public decimal TongConNoAll { get; set; }
}
