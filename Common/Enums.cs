using System.ComponentModel;
using System.Reflection;

namespace Hotel.Common;

public enum TrangThaiPhongEnum
{
    [Description("Phòng trống")]
    PhongTrong = 0,

    [Description("Đã đặt")]
    DaDat = 1,

    [Description("Đang có khách")]
    DangCoKhach = 2,

    [Description("Chờ dọn phòng")]
    ChoDonPhong = 3,

    [Description("Đang vệ sinh")]
    DangVeSinh = 4,

    [Description("Sẵn sàng đón khách")]
    SanSangDonKhach = 5,

    [Description("Đang bảo trì")]
    DangBaoTri = 6,

    [Description("Ngưng sử dụng")]
    NgungSuDung = 7
}

public enum TrangThaiLoaiPhongEnum
{
    [Description("Ngưng hoạt động")]
    Ngung = 0,

    [Description("Đang hoạt động")]
    HoatDong = 1
}

public enum NhomDichVuEnum
{
    [Description("Đồ uống & Ăn nhẹ")]
    DoUongAnNhe = 1,

    [Description("Giặt ủi & Khác")]
    GiatUiKhac = 2,

    [Description("Phụ thu phát sinh")]
    PhuThu = 3
}

public enum GioiTinhEnum
{
    [Description("Khác")]
    Khac = 0,

    [Description("Nam")]
    Nam = 1,

    [Description("Nữ")]
    Nu = 2
}

public enum NguonDatEnum
{
    [Description("Trực tiếp (Walk-in)")]
    TrucTiep = 1,

    [Description("Điện thoại / Zalo")]
    DienThoaiZalo = 2,

    [Description("Online / OTA")]
    Online = 3
}

public enum TrangThaiDatPhongEnum
{
    [Description("Chờ nhận phòng")]
    ChoNhan = 0,

    [Description("Đã nhận phòng")]
    DaNhan = 1,

    [Description("Hoàn tất")]
    HoanTat = 2,

    [Description("Đã hủy")]
    DaHuy = 3,

    [Description("Không đến (No-show)")]
    KhongDen = 4
}

public enum TrangThaiChiTietDatPhongEnum
{
    [Description("Đang giữ phòng")]
    GiuPhong = 0,

    [Description("Đã Check-in")]
    DaCheckIn = 1,

    [Description("Đã hủy")]
    DaHuy = 2
}

public enum HinhThucThueEnum
{
    [Description("Theo giờ")]
    TheoGio = 1,

    [Description("Qua đêm")]
    QuaDem = 2,

    [Description("Theo ngày")]
    TheoNgay = 3
}

public enum TrangThaiLuuTruEnum
{
    [Description("Đang lưu trú")]
    DangO = 1,

    [Description("Đã trả phòng")]
    DaTraPhong = 2,

    [Description("Đã hủy")]
    DaHuy = 3
}

public enum TrangThaiCaThuNganEnum
{
    [Description("Đang mở ca")]
    DangMo = 1,

    [Description("Đã chốt ca")]
    DaDong = 2
}

public enum TrangThaiPhieuTinhTienEnum
{
    [Description("Đang mở")]
    DangMo = 1,

    [Description("Đã quyết toán")]
    DaQuyetToan = 2
}

public enum LoaiDongPhieuTinhTienEnum
{
    [Description("Tiền phòng")]
    TienPhong = 1,

    [Description("Phụ thu quá giờ")]
    PhuThuQuaGio = 2,

    [Description("Dịch vụ")]
    DichVu = 3,

    [Description("Phụ thu khác")]
    PhuThuKhac = 4,

    [Description("Giảm giá")]
    GiamGia = 5,

    [Description("Điều chỉnh")]
    DieuChinh = 6
}

public enum LoaiGiaoDichEnum
{
    [Description("Thu tiền")]
    ThuTien = 1,

    [Description("Tiền cọc")]
    TienCoc = 2,

    [Description("Hoàn tiền")]
    HoanTien = 3
}

public enum PhuongThucThanhToanEnum
{
    [Description("Tiền mặt")]
    TienMat = 1,

    [Description("Chuyển khoản")]
    ChuyenKhoan = 2,

    [Description("Thẻ")]
    The = 3
}

public enum LoaiCanhBaoDoiSoatEnum
{
    [Description("Phòng trống nhưng có khách / dấu hiệu sử dụng")]
    UnexpectedOccupancy = 1,

    [Description("Phòng Đang có khách nhưng thiếu Stay hoạt động")]
    OccupiedWithoutActiveStay = 2,

    [Description("Có Stay đang ở nhưng phòng không ở trạng thái Đang có khách")]
    ActiveStayRoomNotOccupied = 3,

    [Description("Lưu trú quá giờ trả dự kiến")]
    OverdueCheckout = 4,

    [Description("Sai lệch số liệu công nợ phiếu tính tiền")]
    PhieuTinhTienBalanceMismatch = 5
}

public enum MucDoCanhBaoEnum
{
    [Description("Thấp")]
    Thap = 1,

    [Description("Trung bình")]
    TrungBinh = 2,

    [Description("Cao")]
    Cao = 3
}

public enum TrangThaiCanhBaoEnum
{
    [Description("Đang mở")]
    DangMo = 1,

    [Description("Đã xử lý")]
    DaXuLy = 2,

    [Description("Bỏ qua (Không sai lệch)")]
    BoQua = 3
}

public enum TrangThaiHoaDonTaiChinhEnum
{
    [Description("Đã phát hành")]
    HieuLuc = 1,

    [Description("Đã hủy")]
    DaHuy = 2
}

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attr = field?.GetCustomAttribute<DescriptionAttribute>();
        return attr?.Description ?? value.ToString();
    }

    public static string GetTrangThaiPhongDescription(int? status) =>
        status.HasValue && Enum.IsDefined(typeof(TrangThaiPhongEnum), status.Value)
            ? ((TrangThaiPhongEnum)status.Value).GetDescription()
            : "Không xác định";

    public static string GetNhomDichVuDescription(int? nhom) =>
        nhom.HasValue && Enum.IsDefined(typeof(NhomDichVuEnum), nhom.Value)
            ? ((NhomDichVuEnum)nhom.Value).GetDescription()
            : "Khác";

    public static string GetGioiTinhDescription(int? gioiTinh) =>
        gioiTinh.HasValue && Enum.IsDefined(typeof(GioiTinhEnum), gioiTinh.Value)
            ? ((GioiTinhEnum)gioiTinh.Value).GetDescription()
            : "Chưa rõ";

    public static string GetHinhThucThueDescription(int? hinhThuc) =>
        hinhThuc.HasValue && Enum.IsDefined(typeof(HinhThucThueEnum), hinhThuc.Value)
            ? ((HinhThucThueEnum)hinhThuc.Value).GetDescription()
            : "Không xác định";

    public static string GetTrangThaiDatPhongDescription(int? status) =>
        status.HasValue && Enum.IsDefined(typeof(TrangThaiDatPhongEnum), status.Value)
            ? ((TrangThaiDatPhongEnum)status.Value).GetDescription()
            : "Không xác định";

    public static string GetTrangThaiLuuTruDescription(int? status) =>
        status.HasValue && Enum.IsDefined(typeof(TrangThaiLuuTruEnum), status.Value)
            ? ((TrangThaiLuuTruEnum)status.Value).GetDescription()
            : "Không xác định";

    public static string GetTrangThaiPhieuTinhTienDescription(int? status) =>
        status.HasValue && Enum.IsDefined(typeof(TrangThaiPhieuTinhTienEnum), status.Value)
            ? ((TrangThaiPhieuTinhTienEnum)status.Value).GetDescription()
            : "Không xác định";

    public static string GetLoaiDongPhieuTinhTienDescription(int? loai) =>
        loai.HasValue && Enum.IsDefined(typeof(LoaiDongPhieuTinhTienEnum), loai.Value)
            ? ((LoaiDongPhieuTinhTienEnum)loai.Value).GetDescription()
            : "Khác";

    public static string GetLoaiGiaoDichDescription(int? loai) =>
        loai.HasValue && Enum.IsDefined(typeof(LoaiGiaoDichEnum), loai.Value)
            ? ((LoaiGiaoDichEnum)loai.Value).GetDescription()
            : "Khác";

    public static string GetPhuongThucDescription(int? pt) =>
        pt.HasValue && Enum.IsDefined(typeof(PhuongThucThanhToanEnum), pt.Value)
            ? ((PhuongThucThanhToanEnum)pt.Value).GetDescription()
            : "Khác";

    public static string GetLoaiCanhBaoDescription(int? loai) =>
        loai.HasValue && Enum.IsDefined(typeof(LoaiCanhBaoDoiSoatEnum), loai.Value)
            ? ((LoaiCanhBaoDoiSoatEnum)loai.Value).GetDescription()
            : "Bất thường khác";

    public static string GetMucDoCanhBaoDescription(int? mucDo) =>
        mucDo.HasValue && Enum.IsDefined(typeof(MucDoCanhBaoEnum), mucDo.Value)
            ? ((MucDoCanhBaoEnum)mucDo.Value).GetDescription()
            : "Trung bình";

    public static string GetTrangThaiCanhBaoDescription(int? trangThai) =>
        trangThai.HasValue && Enum.IsDefined(typeof(TrangThaiCanhBaoEnum), trangThai.Value)
            ? ((TrangThaiCanhBaoEnum)trangThai.Value).GetDescription()
            : "Không xác định";

    public static string GetTrangThaiHoaDonTaiChinhDescription(int? trangThai) =>
        trangThai.HasValue && Enum.IsDefined(typeof(TrangThaiHoaDonTaiChinhEnum), trangThai.Value)
            ? ((TrangThaiHoaDonTaiChinhEnum)trangThai.Value).GetDescription()
            : "Không xác định";
}
