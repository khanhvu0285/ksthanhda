using Hotel.Models.ViewModels.Auth;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

public class AccountController : BaseMvcController
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model,
        string? returnUrl = null,
        CancellationToken cancellationToken = default)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.LoginAsync(model, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Đăng nhập thất bại.");
            return View(model);
        }

        await AuthCookie.SignInAsync(HttpContext, result.Data, model.RememberMe);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken = default)
    {
        var result = await _authService.GetProfileAsync(CurrentUserName, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(
        UserProfileViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            await HydrateProfileMetadataAsync(model, cancellationToken);
            return View(model);
        }

        var result = await _authService.UpdateProfileAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            if (result.Code is 401 or 403 or 404)
            {
                return MapFailureResult(result);
            }

            ModelState.AddModelError(string.Empty, result.Message ?? "Không thể cập nhật thông tin cá nhân.");
            await HydrateProfileMetadataAsync(model, cancellationToken);
            return View(model);
        }

        TempData["Success"] = result.Message ?? "Đã cập nhật thông tin cá nhân thành công.";
        return RedirectToAction(nameof(Profile));
    }

    private async Task HydrateProfileMetadataAsync(
        UserProfileViewModel model,
        CancellationToken cancellationToken)
    {
        var existing = await _authService.GetProfileAsync(CurrentUserName, cancellationToken);
        if (!existing.Success || existing.Data is null)
        {
            model.UserName = CurrentUserName;
            return;
        }

        model.UserName = existing.Data.UserName;
        model.RoleNames = existing.Data.RoleNames;
        model.Status = existing.Data.Status;
        model.LastLogin = existing.Data.LastLogin;
        model.PasswordChangedAt = existing.Data.PasswordChangedAt;
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.ChangePasswordAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Không thể đổi mật khẩu.");
            return View(model);
        }

        await AuthCookie.SignInAsync(HttpContext, result.Data, isPersistent: false);

        TempData["Success"] = result.Message ?? "Đổi mật khẩu thành công.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await AuthCookie.SignOutAsync(HttpContext);
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
