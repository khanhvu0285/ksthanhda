using Hotel.Common;
using Hotel.Models.ViewModels.MenuItems;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.AdminOnly)]
public class MenuSettingController : BaseMvcController
{
    private readonly IMenuItemService _menuItemService;

    public MenuSettingController(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? groupFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.GetSettingWorkspaceAsync(
            CurrentUserName,
            tuKhoa,
            groupFilter,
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
        [Bind(Prefix = "CreateForm")] MenuItemSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.MenuId = null;

        if (!ModelState.IsValid)
        {
            return await ReturnIndexWithCreateErrorAsync(model, null, cancellationToken);
        }

        var result = await _menuItemService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            if (result.Code == 403) return Forbid();
            return await ReturnIndexWithCreateErrorAsync(model, result.Message ?? "Không thể thêm mới menu.", cancellationToken);
        }

        TempData["Success"] = result.Message ?? "Thêm mới menu thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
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

    private async Task<IActionResult> ReturnIndexWithCreateErrorAsync(
        MenuItemSaveViewModel createModel,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var workspace = await _menuItemService.GetSettingWorkspaceAsync(
            CurrentUserName,
            null,
            null,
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
        return View(nameof(Index), workspace.Data);
    }
}
