using System.Security.Claims;
using Hotel.Common;
using Hotel.Models.ViewModels.MenuItems;
using Hotel.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.ViewComponents;

public sealed class SidebarMenuViewComponent : ViewComponent
{
    private readonly IMenuItemService _menuItemService;

    public SidebarMenuViewComponent(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userName = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? UserClaimsPrincipal.Identity?.Name
            ?? string.Empty;

        var groups = await _menuItemService.GetSidebarTreeAsync(userName, HttpContext.RequestAborted);

        var currentController = ViewContext.RouteData.Values["controller"]?.ToString() ?? string.Empty;
        var currentAction = ViewContext.RouteData.Values["action"]?.ToString() ?? string.Empty;
        var currentPath = (HttpContext.Request.Path.Value ?? "/").TrimEnd('/');
        if (string.IsNullOrEmpty(currentPath)) currentPath = "/";

        var vm = new SidebarMenuViewModel
        {
            Groups = groups,
            CurrentController = currentController,
            CurrentAction = currentAction,
            CurrentPath = currentPath,
            CurrentUserName = userName,
            CanSaveGlobalOrder = UserClaimsPrincipal.IsInRole(Roles.Admin) || UserClaimsPrincipal.IsInRole(Roles.IT)
        };

        return View(vm);
    }
}
