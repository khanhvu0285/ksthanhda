using Hotel.Common;
using Hotel.Models.ViewModels.KhachHangs;

namespace Hotel.Services;

public sealed record CccdImageResult(byte[] Bytes, string ContentType);

public interface IKhachHangService
{
    Task<Result<KhachHangIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> SaveAsync(
        string currentUser,
        KhachHangSaveViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        string currentUser,
        Guid khachHangId,
        CancellationToken cancellationToken = default);

    Task<Result<CccdImageResult>> GetAnhCccdAsync(
        string currentUser,
        Guid khachHangId,
        bool matTruoc,
        CancellationToken cancellationToken = default);
}
