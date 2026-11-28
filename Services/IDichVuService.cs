using Hotel.Common;
using Hotel.Models.ViewModels.DichVus;

namespace Hotel.Services;

public interface IDichVuService
{
    Task<Result<DichVuIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? nhomDichVuFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> SaveAsync(
        string currentUser,
        DichVuSaveViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        string currentUser,
        Guid dichVuId,
        CancellationToken cancellationToken = default);
}
