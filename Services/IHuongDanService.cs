using Hotel.Common;
using Hotel.Models.ViewModels.HuongDans;

namespace Hotel.Services;

public interface IHuongDanService
{
    Task<Result<HuongDanIndexViewModel>> GetGuideViewModelAsync(
        string currentUser,
        string? roleFilter = null,
        string? section = null,
        CancellationToken cancellationToken = default);
}
