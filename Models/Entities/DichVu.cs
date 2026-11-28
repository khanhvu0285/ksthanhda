namespace Hotel.Models.Entities;

public class DichVu
{
    public Guid? DichVuId { get; set; }
    public string? TenDichVu { get; set; }
    public string? DonViTinh { get; set; }
    public decimal? DonGia { get; set; }
    public int? NhomDichVu { get; set; }
    public int? TrangThai { get; set; }
    public string? CurrentUser { get; set; }
}
