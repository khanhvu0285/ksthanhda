using Hotel.Common;
using Hotel.Models.ViewModels.BaoCaos;

namespace Hotel.Services;

public interface IBaoCaoService
{
    Task<Result<BaoCaoIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        string? tab = null,
        CancellationToken cancellationToken = default);
}
