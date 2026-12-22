using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.UserManagement)]
public class AdminUsersController : BaseMvcController
{
    private readonly IUserManagementService _userManagementService;

    public AdminUsersController(IUserManagementService userManagementService)
    {
        _userManagementService = userManagementService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword,
        string? roleFilter,
        int? statusFilter,
        int pageIndex = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _userManagementService.GetUsersAsync(
            CurrentUserName,
            keyword,
            roleFilter,
            statusFilter,
            pageIndex,
            pageSize,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }
}
