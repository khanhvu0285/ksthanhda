using System.Security.Claims;
using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Hotel.Infrastructure;

/// <summary>
/// Kiểm tra quyền truy cập URL dựa trên cấu hình Menu động [DM].[MenuItem].
/// </summary>
public sealed class MenuPermissionFilter : IAsyncAuthorizationFilter
{
    private readonly IMenuItemService _menuItemService;

    public MenuPermissionFilter(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
        {
            return;
        }

        var principal = context.HttpContext.User;
        if (principal.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var userName = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.Identity.Name
            ?? string.Empty;

        var path = context.HttpContext.Request.Path.Value ?? "/";
        var allowed = await _menuItemService.CheckMenuUrlPermissionAsync(
            path,
            userName,
            context.HttpContext.RequestAborted);

        if (allowed)
        {
            return;
        }

        var isApiOrAjax = context.HttpContext.Request.Path.StartsWithSegments("/api")
            || string.Equals(
                context.HttpContext.Request.Headers["X-Requested-With"],
                "XMLHttpRequest",
                StringComparison.OrdinalIgnoreCase);

        if (isApiOrAjax)
        {
            context.Result = new JsonResult(Result.Fail(403, "Bạn không có quyền truy cập chức năng này."))
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        context.Result = new ForbidResult();
    }
}
