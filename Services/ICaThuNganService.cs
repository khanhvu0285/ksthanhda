using Hotel.Common;
using Hotel.Models.ViewModels.CaThuNgans;

namespace Hotel.Services;

public interface ICaThuNganService
{
    Task<Result<CaThuNganIndexViewModel>> GetIndexAsync(
        string currentUser,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> MoCaAsync(
        string currentUser,
        MoCaViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> DongCaAsync(
        string currentUser,
        DongCaViewModel model,
        CancellationToken cancellationToken = default);
}
