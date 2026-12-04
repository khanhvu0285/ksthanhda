using Hotel.Common;
using Hotel.Models.ViewModels.DatPhongs;
using Hotel.Models.ViewModels.LuuTrus;

namespace Hotel.Services;

public interface ILuuTruService
{
    Task<Result<LuuTruIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? trangThaiFilter,
        bool? coXuatHoaDonFilter,
        CancellationToken cancellationToken = default);

    Task<Result<LuuTruNhanPhongViewModel>> GetNhanPhongAsync(
        string currentUser,
        Guid phongId,
        Guid? datPhongId,
        Guid? chiTietDatPhongId,
        string? returnUrl,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CheckInAsync(
        string currentUser,
        CheckInViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> BatchCheckInFromBookingAsync(
        string currentUser,
        DatPhongBatchCheckInViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result<LuuTruCheckInScheduleWarningViewModel>> GetCheckInScheduleWarningAsync(
        string currentUser,
        Guid phongId,
        DateTime? gioTraDuKien,
        Guid? datPhongId = null,
        int? hinhThucThue = null,
        CancellationToken cancellationToken = default);

    Task<Result> DoiPhongAsync(
        string currentUser,
        DoiPhongViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result<CheckOutPreviewViewModel>> GetCheckOutPreviewAsync(
        string currentUser,
        Guid luuTruId,
        CancellationToken cancellationToken = default);

    Task<Result> CheckOutAsync(
        string currentUser,
        CheckOutViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> ThemKhachOGhepAsync(
        string currentUser,
        ThemKhachOGhepViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> XoaKhachOGhepAsync(
        string currentUser,
        Guid luuTruKhachId,
        Guid luuTruId,
        CancellationToken cancellationToken = default);

    Task<Result> DoiNguoiDaiDienAsync(
        string currentUser,
        DoiNguoiDaiDienViewModel model,
        CancellationToken cancellationToken = default);
}
