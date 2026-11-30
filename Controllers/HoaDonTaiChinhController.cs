using Hotel.Common;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class HoaDonTaiChinhController : BaseMvcController
{
    private readonly IHoaDonTaiChinhService _hoaDonService;

    public HoaDonTaiChinhController(IHoaDonTaiChinhService hoaDonService)
    {
        _hoaDonService = hoaDonService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? tuNgay,
        DateTime? denNgay,
        int? trangThaiFilter,
        string? tuKhoa,
        CancellationToken cancellationToken = default)
    {
        var res = await _hoaDonService.GetIndexAsync(
            CurrentUserName,
            tuNgay,
            denNgay,
            trangThaiFilter,
            tuKhoa,
            cancellationToken);

        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _hoaDonService.GetDetailAsync(CurrentUserName, id, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuThongTin(
        HoaDonTaiChinhSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Thông tin hóa đơn công ty không hợp lệ.", errors));
        }

        var res = await _hoaDonService.LuuHoaDonAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã lưu thông tin công ty & xuất biên lai.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HuyHoaDon(
        HoaDonTaiChinhHuyViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Vui lòng nhập lý do hủy biên lai.", errors));
        }

        var res = await _hoaDonService.HuyHoaDonAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã hủy biên lai.";
        return Json(res);
    }
}
