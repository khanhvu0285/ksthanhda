using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.NhatKys;

public class NhatKyIndexViewModel
{
    public IReadOnlyList<NhatKyHoatDong> Items { get; set; } = [];
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    public string? TenBang { get; set; }
    public string? NguoiThucHien { get; set; }
    public string? TuKhoa { get; set; }
}
