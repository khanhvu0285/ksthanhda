using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.AdminOrIT)]
public class MenuSettingController : BaseMvcController
{
    private readonly IMenuItemService _menuItemService;

    public MenuSettingController(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService;
    }

    [HttpGet]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? groupFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.GetSettingWorkspaceAsync(
            CurrentUserName,
            tuKhoa,
            groupFilter,
            forDevMode: false,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [HttpGet]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<IActionResult> Dev(
        string? tuKhoa,
        int? groupFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.GetSettingWorkspaceAsync(
            CurrentUserName,
            tuKhoa,
            groupFilter,
            forDevMode: true,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }
}
