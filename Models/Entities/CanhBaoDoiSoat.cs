namespace Hotel.Models.Entities;

public class CanhBaoDoiSoat
{
    public Guid? CanhBaoId { get; set; }
    public Guid? PhongId { get; set; }
    public string? SoPhong { get; set; }
    public int? Tang { get; set; }
    public int? LoaiCanhBao { get; set; }
    public int? MucDo { get; set; }
    public string? MoTa { get; set; }
    public int? TrangThai { get; set; }
    public string? GhiChuXuLy { get; set; }
    public string? NguoiBao { get; set; }
    public DateTime? ThoiGianPhatHien { get; set; }
    public string? NguoiXuLy { get; set; }
    public DateTime? ThoiGianXuLy { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public string? ModifyBy { get; set; }
    public DateTime? ModifyDate { get; set; }
    public string? CurrentUser { get; set; }
}
