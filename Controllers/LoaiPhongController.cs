using Hotel.Common;
using Hotel.Models.ViewModels.LoaiPhongs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class LoaiPhongController : BaseMvcController
{
    private readonly ILoaiPhongService _loaiPhongService;

    public LoaiPhongController(ILoaiPhongService loaiPhongService)
    {
        _loaiPhongService = loaiPhongService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _loaiPhongService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            trangThaiFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = Policies.SupervisorDesk)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(Prefix = "CreateForm")] LoaiPhongSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.LoaiPhongId = null;

        if (!ModelState.IsValid)
        {
            return await ReturnIndexWithCreateErrorAsync(model, null, cancellationToken);
        }

        var result = await _loaiPhongService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            if (result.Code == 403) return Forbid();
            return await ReturnIndexWithCreateErrorAsync(model, result.Message ?? "Không thể tạo loại phòng.", cancellationToken);
        }

        TempData["Success"] = result.Message ?? "Tạo loại phòng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = Policies.SupervisorDesk)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        LoaiPhongSaveViewModel model,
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

        var result = await _loaiPhongService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Cập nhật loại phòng thành công.";
        return Json(result);
    }

    [HttpPost]
    [Authorize(Policy = Policies.SupervisorDesk)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        Guid loaiPhongId,
        CancellationToken cancellationToken = default)
    {
        var result = await _loaiPhongService.DeleteAsync(CurrentUserName, loaiPhongId, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã xóa loại phòng.";
        return Json(result);
    }

    private async Task<IActionResult> ReturnIndexWithCreateErrorAsync(
        LoaiPhongSaveViewModel createModel,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var indexRes = await _loaiPhongService.GetIndexAsync(CurrentUserName, null, null, cancellationToken);
        if (!indexRes.Success || indexRes.Data is null)
        {
            return MapFailureResult(indexRes);
        }

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            ModelState.AddModelError(string.Empty, errorMessage);
        }

        indexRes.Data.CreateForm = createModel;
        return View(nameof(Index), indexRes.Data);
    }
}
