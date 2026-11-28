using Hotel.Common;
using Hotel.Models.ViewModels.LoaiPhongs;

namespace Hotel.Services;

public interface ILoaiPhongService
{
    Task<Result<LoaiPhongIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> SaveAsync(
        string currentUser,
        LoaiPhongSaveViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        string currentUser,
        Guid loaiPhongId,
        CancellationToken cancellationToken = default);
}
