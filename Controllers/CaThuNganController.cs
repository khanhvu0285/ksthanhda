using Hotel.Common;
using Hotel.Models.ViewModels.CaThuNgans;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class CaThuNganController : BaseMvcController
{
    private readonly ICaThuNganService _caThuNganService;

    public CaThuNganController(ICaThuNganService caThuNganService)
    {
        _caThuNganService = caThuNganService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var res = await _caThuNganService.GetIndexAsync(CurrentUserName, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoCa(
        [Bind(Prefix = "MoCaForm")] MoCaViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Dữ liệu mở ca không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }

        var res = await _caThuNganService.MoCaAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success)
        {
            if (res.Code == 403) return Forbid();
            TempData["Error"] = res.Message ?? "Không thể mở ca thu ngân.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = res.Message ?? "Mở ca thu ngân thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DongCa(
        DongCaViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu đóng ca không hợp lệ.", errors));
        }

        var res = await _caThuNganService.DongCaAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đóng ca thu ngân thành công.";
        return Json(res);
    }
}
