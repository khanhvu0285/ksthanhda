using Hotel.Common;
using Hotel.Models.ViewModels.DichVus;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class DichVuController : BaseMvcController
{
    private readonly IDichVuService _dichVuService;

    public DichVuController(IDichVuService dichVuService)
    {
        _dichVuService = dichVuService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? nhomDichVuFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _dichVuService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            nhomDichVuFilter,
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
        [Bind(Prefix = "CreateForm")] DichVuSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.DichVuId = null;

        if (!ModelState.IsValid)
        {
            return await ReturnIndexWithCreateErrorAsync(model, null, cancellationToken);
        }

        var result = await _dichVuService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            if (result.Code == 403) return Forbid();
            return await ReturnIndexWithCreateErrorAsync(model, result.Message ?? "Không thể tạo dịch vụ.", cancellationToken);
        }

        TempData["Success"] = result.Message ?? "Thêm mới dịch vụ thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = Policies.SupervisorDesk)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        DichVuSaveViewModel model,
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

        var result = await _dichVuService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Cập nhật dịch vụ thành công.";
        return Json(result);
    }

    [HttpPost]
    [Authorize(Policy = Policies.SupervisorDesk)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        Guid dichVuId,
        CancellationToken cancellationToken = default)
    {
        var result = await _dichVuService.DeleteAsync(CurrentUserName, dichVuId, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Xóa dịch vụ thành công.";
        return Json(result);
    }

    private async Task<IActionResult> ReturnIndexWithCreateErrorAsync(
        DichVuSaveViewModel createModel,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var indexRes = await _dichVuService.GetIndexAsync(CurrentUserName, null, null, null, cancellationToken);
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
