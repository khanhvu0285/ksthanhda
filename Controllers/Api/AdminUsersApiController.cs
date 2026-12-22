using Hotel.Common;
using Hotel.Models.ViewModels.AdminUsers;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/adminusers")]
[Authorize(Policy = Policies.UserManagement)]
public sealed class AdminUsersApiController : BaseApiController
{
    private readonly IUserManagementService _userManagementService;

    public AdminUsersApiController(IUserManagementService userManagementService)
    {
        _userManagementService = userManagementService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<UserIndexViewModel>>> GetList(
        [FromQuery] string? keyword,
        [FromQuery] string? roleFilter,
        [FromQuery] int? statusFilter,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20,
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

        return FromResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result>> Create(
        [FromForm] UserCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _userManagementService.CreateUserAsync(CurrentUserName, model, cancellationToken);
        return FromResult(result);
    }

    [HttpPut]
    public async Task<ActionResult<Result>> Edit(
        [FromForm] UserEditViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _userManagementService.UpdateUserAsync(CurrentUserName, model, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<Result>> ResetPassword(
        [FromForm] ResetPasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _userManagementService.ResetPasswordAsync(CurrentUserName, model, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("lock")]
    public async Task<ActionResult<Result>> Lock(
        [FromForm] string id,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return FromResult(Result.Fail(400, "Tên tài khoản không hợp lệ."));
        }

        var result = await _userManagementService.LockUserAsync(CurrentUserName, id, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã khóa tài khoản.");
        }

        return FromResult(result);
    }

    [HttpPost("unlock")]
    public async Task<ActionResult<Result>> Unlock(
        [FromForm] string id,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return FromResult(Result.Fail(400, "Tên tài khoản không hợp lệ."));
        }

        var result = await _userManagementService.UnlockUserAsync(CurrentUserName, id, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã mở khóa tài khoản.");
        }

        return FromResult(result);
    }
}
