using Hotel.Common;
using Hotel.Models.ViewModels.Dashboard;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/home")]
[Authorize(Policy = Policies.AllStaff)]
public sealed class HomeApiController : BaseApiController
{
    private readonly IDashboardService _dashboardService;
    private readonly IMenuItemService _menuItemService;

    public HomeApiController(IDashboardService dashboardService, IMenuItemService menuItemService)
    {
        _dashboardService = dashboardService;
        _menuItemService = menuItemService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<Result<DashboardIndexViewModel>>> GetDashboard(
        CancellationToken cancellationToken = default)
    {
        var result = await _dashboardService.GetStaticDashboardAsync(CurrentUserName, cancellationToken);
        return FromResult(result);
    }

    [HttpGet("check-menu-url-permission")]
    public async Task<ActionResult<Result<bool>>> CheckMenuUrlPermission(
        [FromQuery] string? url,
        CancellationToken cancellationToken = default)
    {
        var allowed = await _menuItemService.CheckMenuUrlPermissionAsync(
            url ?? "/",
            CurrentUserName,
            cancellationToken);

        return FromResult(Result<bool>.Ok(allowed));
    }
}
