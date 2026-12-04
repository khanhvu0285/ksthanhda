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

    Task<Result<WindowQuotaSummaryViewModel>> GetWindowQuotaAsync(
        string currentUser,
        DateTime ngayNhan,
        DateTime ngayTra,
        int hinhThucThue = 3,
        Guid? excludeDatPhongId = null,
        CancellationToken cancellationToken = default);

    Task<Result<DatPhongPickRoomDataViewModel>> GetPickRoomDataAsync(
        string currentUser,
        Guid datPhongId,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateEstimateAsync(
        string currentUser,
        DatPhongUpdateEstimateViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> AdjustRoomsAsync(
        string currentUser,
        DatPhongAdjustRoomsViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> HuyAsync(
        string currentUser,
        DatPhongHuyViewModel model,
        CancellationToken cancellationToken = default);
}
