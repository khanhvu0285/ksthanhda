using Hotel.Common;
using Hotel.Models.ViewModels.PhieuTinhTiens;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class PhieuTinhTienController : BaseMvcController
{
    private readonly IPhieuTinhTienService _phieuTinhTienService;

    public PhieuTinhTienController(IPhieuTinhTienService phieuTinhTienService)
    {
        _phieuTinhTienService = phieuTinhTienService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? ngayFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var res = await _phieuTinhTienService.GetIndexAsync(CurrentUserName, ngayFilter, trangThaiFilter, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _phieuTinhTienService.GetDetailAsync(CurrentUserName, id, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemDong(
        ThemDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu dòng chi phí không hợp lệ.", errors));
        }

        var res = await _phieuTinhTienService.ThemDongAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã ghi nhận vào phiếu tính tiền.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SuaDong(
        SuaDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu cập nhật dòng chi phí không hợp lệ.", errors));
        }

        var res = await _phieuTinhTienService.SuaDongAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã cập nhật dòng chi tiết phiếu tính tiền.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XoaDong(
        XoaDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Yêu cầu xóa không hợp lệ.", errors));
        }

        var res = await _phieuTinhTienService.XoaDongAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã xóa dòng chi tiết phiếu tính tiền.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThanhToan(
        GhiNhanThanhToanViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu thanh toán không hợp lệ.", errors));
        }

        var res = await _phieuTinhTienService.GhiNhanThanhToanAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã ghi nhận thanh toán.";
        return Json(res);
    }
}
