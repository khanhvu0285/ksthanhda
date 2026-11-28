using Hotel.Common;
using Hotel.Models.ViewModels.KhachHangs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class KhachHangController : BaseMvcController
{
    private readonly IKhachHangService _khachHangService;

    public KhachHangController(IKhachHangService khachHangService)
    {
        _khachHangService = khachHangService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _khachHangService.GetIndexAsync(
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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(Prefix = "CreateForm")] KhachHangSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.KhachHangId = null;

        if (!ModelState.IsValid)
        {
            return await ReturnIndexWithCreateErrorAsync(model, null, cancellationToken);
        }

        var result = await _khachHangService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            if (result.Code == 403) return Forbid();
            return await ReturnIndexWithCreateErrorAsync(model, result.Message ?? "Không thể thêm khách hàng.", cancellationToken);
        }

        TempData["Success"] = result.Message ?? "Thêm mới khách hàng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        KhachHangSaveViewModel model,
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

        var result = await _khachHangService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Cập nhật khách hàng thành công.";
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        Guid khachHangId,
        CancellationToken cancellationToken = default)
    {
        var result = await _khachHangService.DeleteAsync(CurrentUserName, khachHangId, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Xóa khách hàng thành công.";
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> AnhCccd(
        Guid khachHangId,
        bool matTruoc = true,
        CancellationToken cancellationToken = default)
    {
        var result = await _khachHangService.GetAnhCccdAsync(CurrentUserName, khachHangId, matTruoc, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        Response.Headers.CacheControl = "no-store";
        return File(result.Data.Bytes, result.Data.ContentType);
    }

    private async Task<IActionResult> ReturnIndexWithCreateErrorAsync(
        KhachHangSaveViewModel createModel,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var indexRes = await _khachHangService.GetIndexAsync(CurrentUserName, null, null, cancellationToken);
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
