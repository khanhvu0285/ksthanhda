using Hotel.Common;
using Hotel.Models.ViewModels.PhieuTinhTiens;

namespace Hotel.Services;

public interface IPhieuTinhTienService
{
    Task<Result<PhieuTinhTienIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? ngayFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default);

    Task<Result<PhieuTinhTienDetailViewModel>> GetDetailAsync(
        string currentUser,
        Guid keyId,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> ThemDongAsync(
        string currentUser,
        ThemDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> SuaDongAsync(
        string currentUser,
        SuaDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> XoaDongAsync(
        string currentUser,
        XoaDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> GhiNhanThanhToanAsync(
        string currentUser,
        GhiNhanThanhToanViewModel model,
        CancellationToken cancellationToken = default);
}
