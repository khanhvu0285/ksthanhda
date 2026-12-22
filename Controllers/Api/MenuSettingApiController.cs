using Hotel.Common;
using Hotel.Models.ViewModels.MenuItems;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/menusetting")]
[Authorize(Policy = Policies.AdminOrIT)]
public sealed class MenuSettingApiController : BaseApiController
{
    private readonly IMenuItemService _menuItemService;

    public MenuSettingApiController(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService;
    }

    [HttpGet]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<ActionResult<Result<MenuSettingIndexViewModel>>> GetIndex(
        [FromQuery] string? tuKhoa,
        [FromQuery] int? groupFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.GetSettingWorkspaceAsync(
            CurrentUserName,
            tuKhoa,
            groupFilter,
            forDevMode: false,
            cancellationToken);

        return FromResult(result);
    }

    [HttpGet("dev")]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<ActionResult<Result<MenuSettingIndexViewModel>>> GetDev(
        [FromQuery] string? tuKhoa,
        [FromQuery] int? groupFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.GetSettingWorkspaceAsync(
            CurrentUserName,
            tuKhoa,
            groupFilter,
            forDevMode: true,
            cancellationToken);

        return FromResult(result);
    }

    [HttpPost("create")]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<ActionResult<Result>> Create(
        [FromForm] MenuItemSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.MenuId = null;

        var result = await _menuItemService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Thêm mới menu thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("editbasic")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<ActionResult<Result>> EditBasic(
        [FromForm] MenuItemBasicSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.SaveBasicAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Cập nhật menu thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("edit")]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<ActionResult<Result>> Edit(
        [FromForm] MenuItemSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Cập nhật menu thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("patchroles")]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<ActionResult<Result>> PatchRoles(
        [FromForm] Guid menuId,
        [FromForm] List<string>? selectedRoles,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.PatchRolesAsync(
            CurrentUserName,
            menuId,
            selectedRoles,
            cancellationToken);

        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã cập nhật phân quyền menu.");
        }

        return FromResult(result);
    }

    [HttpPost("delete")]
    [Authorize(Policy = Policies.ITOnly)]
    public async Task<ActionResult<Result>> Delete(
        [FromForm] Guid menuId,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.DeleteAsync(CurrentUserName, menuId, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã xóa menu.");
        }

        return FromResult(result);
    }

    [HttpPost("reordergroups")]
    [Authorize(Policy = Policies.AdminOrIT)]
    public async Task<ActionResult<Result>> ReorderGroups(
        [FromForm] List<Guid>? orderedMenuIds,
        CancellationToken cancellationToken = default)
    {
        var result = await _menuItemService.ReorderGroupsAsync(
            CurrentUserName,
            orderedMenuIds ?? [],
            cancellationToken);

        return FromResult(result);
    }
}
