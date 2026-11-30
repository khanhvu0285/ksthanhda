namespace Hotel.Models.Entities;

public class LuuTruKhach
{
    public Guid? LuuTruKhachId { get; set; }
    public Guid? LuuTruId { get; set; }
    public Guid? KhachHangId { get; set; }
    public string? HoTen { get; set; }
    public DateTime? NgaySinh { get; set; }
    public string? SoDienThoai { get; set; }
    public string? SoGiayTo { get; set; }
    public int? GioiTinh { get; set; }
    public string? QuocTich { get; set; }
    public string? GhiChu { get; set; }
    public bool CoCccdMatTruoc { get; set; }
    public bool CoCccdMatSau { get; set; }
    public bool LaKhachChinh { get; set; }
    public string? CurrentUser { get; set; }
}
