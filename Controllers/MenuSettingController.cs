using Hotel.Common;
using Hotel.Models.ViewModels.MenuItems;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<IActionResult> Create(
        [Bind(Prefix = "CreateForm")] MenuItemSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.MenuId = null;

        if (!ModelState.IsValid)
        {
            return await ReturnDevWithCreateErrorAsync(model, null, cancellationToken);
        }

        var result = await _menuItemService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            if (result.Code == 403) return Forbid();
            return await ReturnDevWithCreateErrorAsync(model, result.Message ?? "Không thể thêm mới menu.", cancellationToken);
        }

        TempData["Success"] = result.Message ?? "Thêm mới menu thành công.";
        return RedirectToAction(nameof(Dev));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> EditBasic(
        MenuItemBasicSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var fail = Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu cập nhật menu không hợp lệ.", errors);
            return StatusCode(fail.Code, fail);
        }

        var result = await _menuItemService.SaveBasicAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Cập nhật menu thành công.";
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<IActionResult> Edit(
        MenuItemSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var fail = Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu cập nhật menu không hợp lệ.", errors);
            return StatusCode(fail.Code, fail);
        }

        var result = await _menuItemService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Cập nhật menu thành công.";
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<IActionResult> PatchRoles(
        Guid menuId,
        List<string>? selectedRoles,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.PatchRolesAsync(
            CurrentUserName,
            menuId,
            selectedRoles,
            cancellationToken);

        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã cập nhật phân quyền menu.";
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<IActionResult> Delete(
        Guid menuId,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.DeleteAsync(CurrentUserName, menuId, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã xóa menu.";
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Policies.AdminOrIT)]
    public async Task<IActionResult> ReorderGroups(
        [FromForm] List<Guid>? orderedMenuIds,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.ReorderGroupsAsync(
            CurrentUserName,
            orderedMenuIds ?? [],
            cancellationToken);

        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        return Json(result);
    }

    private async Task<IActionResult> ReturnDevWithCreateErrorAsync(
        MenuItemSaveViewModel createModel,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var workspace = await _menuItemService.GetSettingWorkspaceAsync(
            CurrentUserName,
            null,
            null,
            forDevMode: true,
            cancellationToken);

        if (!workspace.Success || workspace.Data is null)
        {
            return MapFailureResult(workspace);
        }

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            ModelState.AddModelError(string.Empty, errorMessage);
        }

        workspace.Data.CreateForm = createModel;
        return View(nameof(Dev), workspace.Data);
    }
}
