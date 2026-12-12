namespace Hotel.Models.Entities;

public class LoaiPhong
{
    public Guid? LoaiPhongId { get; set; }
    public string? TenLoaiPhong { get; set; }
    public decimal? GiaGio { get; set; }
    public decimal? GiaQuaDem { get; set; }
    public decimal? GiaNgay { get; set; }
    public decimal? GiaPhuThuQuaGio { get; set; }
    public decimal? Gia1Phan3QuaDem { get; set; }
    public decimal? Gia1Phan2QuaDem { get; set; }
    public int? SoKhachToiDa { get; set; }
    public string? MoTa { get; set; }
    public int? TrangThai { get; set; }
    public string? CurrentUser { get; set; }
}
