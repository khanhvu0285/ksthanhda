using Hotel.Common;
using Hotel.Models.ViewModels.CanhBaos;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

public class CanhBaoController : BaseMvcController
{
    private readonly ICanhBaoDoiSoatService _canhBaoService;

    public CanhBaoController(ICanhBaoDoiSoatService canhBaoService)
    {
        _canhBaoService = canhBaoService;
    }

    [Authorize(Policy = Policies.HousekeepingDesk)]
    [HttpGet]
    public async Task<IActionResult> VeSinh(
        int? tangFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.GetVeSinhIndexAsync(
            CurrentUserName,
            tangFilter,
            trangThaiFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [Authorize(Policy = Policies.HousekeepingDesk)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BaoBatThuong(
        BaoBatThuongViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var fail = Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu báo cáo không hợp lệ.", errors);
            return StatusCode(fail.Code, fail);
        }

        var result = await _canhBaoService.BaoBatThuongAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã gửi cảnh báo đối soát thành công.";
        return Json(result);
    }

    [Authorize(Policy = Policies.HousekeepingDesk)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemDichVu(
        ThemDichVuBuongPhongViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var fail = Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu dịch vụ không hợp lệ.", errors);
            return StatusCode(fail.Code, fail);
        }

        var result = await _canhBaoService.ThemDichVuBuongPhongAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã ghi dịch vụ vào phiếu tính tiền.";
        return Json(result);
    }

    [Authorize(Policy = Policies.FrontDesk)]
    [HttpGet]
    public async Task<IActionResult> Index(
        int? loaiFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.GetCanhBaoIndexAsync(
            CurrentUserName,
            loaiFilter,
            trangThaiFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [Authorize(Policy = Policies.SupervisorDesk)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuetDoiSoat(CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.QuetDoiSoatHeThongAsync(CurrentUserName, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã hoàn tất quét đối soát.";
        return Json(result);
    }

    [Authorize(Policy = Policies.SupervisorDesk)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XuLy(
        XuLyCanhBaoViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var fail = Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu xử lý không hợp lệ.", errors);
            return StatusCode(fail.Code, fail);
        }

        var result = await _canhBaoService.XuLyCanhBaoAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã xử lý cảnh báo đối soát.";
        return Json(result);
    }
}
