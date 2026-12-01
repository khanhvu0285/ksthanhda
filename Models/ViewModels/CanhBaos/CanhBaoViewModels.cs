using System.ComponentModel.DataAnnotations;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Models.ViewModels.CanhBaos;

public class BaoBatThuongViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn phòng cần báo bất thường.")]
    public Guid PhongId { get; set; }

    public int LoaiCanhBao { get; set; } = (int)LoaiCanhBaoDoiSoatEnum.UnexpectedOccupancy;

    public int MucDo { get; set; } = (int)MucDoCanhBaoEnum.Cao;

    [Required(ErrorMessage = "Vui lòng mô tả chi tiết dấu hiệu bất thường.")]
    [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự.")]
    public string MoTa { get; set; } = string.Empty;
}

public class XuLyCanhBaoViewModel
{
    [Required]
    public Guid CanhBaoId { get; set; }

    [Required]
    public int TrangThaiMoi { get; set; } = (int)TrangThaiCanhBaoEnum.DaXuLy;

    [Required(ErrorMessage = "Vui lòng nhập ghi chú kết quả xử lý đối soát.")]
    [StringLength(500, ErrorMessage = "Ghi chú xử lý tối đa 500 ký tự.")]
    public string GhiChuXuLy { get; set; } = string.Empty;
}

public class VeSinhIndexViewModel
{
    public IReadOnlyList<Phong> Rooms { get; set; } = [];
    public IReadOnlyList<CanhBaoDoiSoat> Alerts { get; set; } = [];
    public IReadOnlyList<LichSuTrangThaiPhong> Histories { get; set; } = [];
    public Dictionary<Guid, LichSuTrangThaiPhong> LatestLogByPhong { get; set; } = [];
    public IReadOnlyList<int> Floors { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> RoomOptions { get; set; } = [];
    public IReadOnlyList<DichVu> DichVuList { get; set; } = [];
    public IReadOnlyCollection<Guid> PhongCoLuuTru { get; set; } = [];
    public int? TangFilter { get; set; }
    public int? TrangThaiFilter { get; set; }
    public int ChoDonCount { get; set; }
    public int DangVeSinhCount { get; set; }
    public int SanSangCount { get; set; }
    public int BaoTriCount { get; set; }
    public int OpenAlertCount { get; set; }
    public int AllRoomsCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];
    public bool CoQuyenQuanTri { get; set; }
}

public class ThemDichVuBuongPhongViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn phòng.")]
    public Guid PhongId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn dịch vụ.")]
    public Guid DichVuId { get; set; }

    [Range(0.01, 999, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    public decimal SoLuong { get; set; } = 1;

    [StringLength(200, ErrorMessage = "Ghi chú tối đa 200 ký tự.")]
    public string? GhiChu { get; set; }
}

public class CanhBaoIndexViewModel
{
    public IReadOnlyList<CanhBaoDoiSoat> Alerts { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> RoomOptions { get; set; } = [];
    public int? LoaiFilter { get; set; }
    public int? TrangThaiFilter { get; set; }
    public int DangMoCount { get; set; }
    public int DaXuLyCount { get; set; }
    public int BoQuaCount { get; set; }
    public int MucDoCaoCount { get; set; }
    public int TotalAllCount { get; set; }
    public bool CoQuyenXuLy { get; set; }
}
