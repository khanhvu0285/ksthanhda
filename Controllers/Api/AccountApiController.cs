using Hotel.Common;
using Hotel.Models.ViewModels.Auth;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/account")]
[Authorize]
public sealed class AccountApiController : BaseApiController
{
    private readonly IAuthService _authService;

    public AccountApiController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<Result<UserProfileViewModel>>> GetProfile(
        CancellationToken cancellationToken = default)
    {
        var result = await _authService.GetProfileAsync(CurrentUserName, cancellationToken);
        return FromResult(result);
    }

    [HttpPut("profile")]
    public async Task<ActionResult<Result<UserProfileViewModel>>> UpdateProfile(
        [FromForm] UserProfileViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _authService.UpdateProfileAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<UserProfileViewModel>.Ok(result.Data!, "Đã cập nhật thông tin cá nhân thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("change-password")]
    public async Task<ActionResult<Result>> ChangePassword(
        [FromForm] ChangePasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _authService.ChangePasswordAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return FromResult(Result.Fail(result.Code, result.Message ?? "Không thể đổi mật khẩu.", result.Errors));
        }

        await AuthCookie.SignInAsync(HttpContext, result.Data, isPersistent: false);
        return FromResult(Result.Ok(result.Message ?? "Đổi mật khẩu thành công."));
    }
}
