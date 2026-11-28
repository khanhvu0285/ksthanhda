using Hotel.Common;
using Hotel.Models.ViewModels.Folios;

namespace Hotel.Services;

public interface IFolioService
{
    Task<Result<FolioIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? ngayFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default);

    Task<Result<FolioDetailViewModel>> GetDetailAsync(
        string currentUser,
        Guid keyId,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> ThemDongAsync(
        string currentUser,
        ThemDongFolioViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> SuaDongAsync(
        string currentUser,
        SuaDongFolioViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> XoaDongAsync(
        string currentUser,
        XoaDongFolioViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> GhiNhanThanhToanAsync(
        string currentUser,
        GhiNhanThanhToanViewModel model,
        CancellationToken cancellationToken = default);
}
