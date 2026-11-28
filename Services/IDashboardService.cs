using Hotel.Common;
using Hotel.Models.ViewModels.Dashboard;

namespace Hotel.Services;

public interface IDashboardService
{
    Task<Result<DashboardIndexViewModel>> GetStaticDashboardAsync(
        string currentUser,
        CancellationToken cancellationToken = default);
}
