using System.ComponentModel.DataAnnotations;
using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.CaThuNgans;

public class MoCaViewModel
{
    [Range(0, 999999999, ErrorMessage = "Tiền đầu ca không hợp lệ.")]
    [Display(Name = "Tiền quỹ đầu ca (VNĐ)")]
    public decimal TienDauCa { get; set; }

    [StringLength(500)]
    [Display(Name = "Ghi chú mở ca")]
    public string? GhiChu { get; set; }
}

public class DongCaViewModel
{
    [Required]
    public Guid CaThuNganId { get; set; }

    [Range(0, 999999999, ErrorMessage = "Số tiền mặt thực tế không hợp lệ.")]
    [Display(Name = "Tiền mặt kiểm đếm thực tế (VNĐ)")]
    public decimal TienMatThucTe { get; set; }

    [StringLength(500)]
    [Display(Name = "Ghi chú bàn giao ca")]
    public string? GhiChu { get; set; }
}

public class CaThuNganIndexViewModel
{
    public CaThuNgan? CaDangMoCuaToi { get; set; }
    public decimal TienMatPhatSinhTrongCa { get; set; }
    public decimal ChuyenKhoanPhatSinhTrongCa { get; set; }
    public IReadOnlyDictionary<Guid, decimal> TienMatTheoCa { get; set; } = new Dictionary<Guid, decimal>();
    public IReadOnlyDictionary<Guid, decimal> ChuyenKhoanTheoCa { get; set; } = new Dictionary<Guid, decimal>();
    public IReadOnlyList<CaThuNgan> DanhSachCa { get; set; } = [];
    public bool CoQuyenXemTatCa { get; set; }
    public MoCaViewModel MoCaForm { get; set; } = new();
}
