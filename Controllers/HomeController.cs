using Hotel.Common;
using Hotel.Models;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Hotel.Controllers;

public class HomeController : BaseMvcController
{
    private readonly IDashboardService _dashboardService;
    private readonly IMenuItemService _menuItemService;

    public HomeController(IDashboardService dashboardService, IMenuItemService menuItemService)
    {
        _dashboardService = dashboardService;
        _menuItemService = menuItemService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var result = await _dashboardService.GetStaticDashboardAsync(CurrentUserName, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [HttpGet]
    [Authorize(Policy = Policies.AllStaff)]
    public async Task<IActionResult> CheckMenuUrlPermission(
        string? url,
        CancellationToken cancellationToken = default)
    {
        var allowed = await _menuItemService.CheckMenuUrlPermissionAsync(
            url ?? "/",
            CurrentUserName,
            cancellationToken);

        return Json(new { success = true, allowed });
    }

    [HttpGet]
    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Terms()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
