using Hotel.Common;
using Hotel.Models.ViewModels.AdminUsers;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(Prefix = "CreateForm")] UserCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return await ReturnIndexWithCreateErrorAsync(model, null, cancellationToken);
        }

        var result = await _userManagementService.CreateUserAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            if (result.Code == 403) return Forbid();
            return await ReturnIndexWithCreateErrorAsync(model, result.Message ?? "Không thể tạo tài khoản.", cancellationToken);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        UserEditViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var fail = Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu cập nhật không hợp lệ.", errors);
            return StatusCode(fail.Code, fail);
        }

        var result = await _userManagementService.UpdateUserAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message;
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var fail = Result.Fail(400, "Tên tài khoản không hợp lệ.");
            return StatusCode(fail.Code, fail);
        }

        var result = await _userManagementService.ResetPasswordAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message;
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Lock(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            var fail = Result.Fail(400, "Tên tài khoản không hợp lệ.");
            return StatusCode(fail.Code, fail);
        }

        var result = await _userManagementService.LockUserAsync(CurrentUserName, id, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã khóa tài khoản.";
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlock(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            var fail = Result.Fail(400, "Tên tài khoản không hợp lệ.");
            return StatusCode(fail.Code, fail);
        }

        var result = await _userManagementService.UnlockUserAsync(CurrentUserName, id, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã mở khóa tài khoản.";
        return Json(result);
    }

    private async Task<IActionResult> ReturnIndexWithCreateErrorAsync(
        UserCreateViewModel model,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var listResult = await _userManagementService.GetUsersAsync(
            CurrentUserName,
            null,
            null,
            null,
            1,
            20,
            cancellationToken);

        if (!listResult.Success || listResult.Data is null)
        {
            return MapFailureResult(listResult);
        }

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            ModelState.AddModelError(string.Empty, errorMessage);
        }

        model.AvailableRoles = listResult.Data.CreateForm.AvailableRoles;
        listResult.Data.CreateForm = model;
        return View(nameof(Index), listResult.Data);
    }
}
