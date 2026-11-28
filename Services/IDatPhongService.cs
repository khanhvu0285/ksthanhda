using Hotel.Common;
using Hotel.Models.ViewModels.DatPhongs;

namespace Hotel.Services;

public interface IDatPhongService
{
    Task<Result<DatPhongIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateAsync(
        string currentUser,
        DatPhongCreateViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> HuyAsync(
        string currentUser,
        DatPhongHuyViewModel model,
        CancellationToken cancellationToken = default);
}
