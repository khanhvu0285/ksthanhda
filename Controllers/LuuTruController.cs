using Hotel.Common;
using Hotel.Models.ViewModels.LuuTrus;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class LuuTruController : BaseMvcController
{
    private readonly ILuuTruService _luuTruService;

    public LuuTruController(ILuuTruService luuTruService)
    {
        _luuTruService = luuTruService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? trangThaiFilter,
        bool? coXuatHoaDonFilter,
        CancellationToken cancellationToken = default)
    {
        var res = await _luuTruService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            trangThaiFilter,
            coXuatHoaDonFilter,
            cancellationToken);

        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpGet]
    public async Task<IActionResult> CheckScheduleWarning(
        Guid phongId,
        DateTime? gioTraDuKien = null,
        Guid? datPhongId = null,
        int? hinhThucThue = null,
        CancellationToken cancellationToken = default)
    {
        var res = await _luuTruService.GetCheckInScheduleWarningAsync(
            CurrentUserName,
            phongId,
            gioTraDuKien,
            datPhongId,
            hinhThucThue,
            cancellationToken);
        return res.Success ? Json(res) : StatusCode(res.Code, res);
    }

    [HttpGet]
    public async Task<IActionResult> NhanPhong(
        Guid phongId,
        Guid? datPhongId = null,
        Guid? chiTietDatPhongId = null,
        string? returnUrl = null,
        CancellationToken cancellationToken = default)
    {
        var safeReturn = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Action("Index", "Phong") ?? "/Phong";

        var res = await _luuTruService.GetNhanPhongAsync(
            CurrentUserName,
            phongId,
            datPhongId,
            chiTietDatPhongId,
            safeReturn,
            cancellationToken);

        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(
        CheckInViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu nhận phòng không hợp lệ.", errors));
        }

        var res = await _luuTruService.CheckInAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Nhận phòng thành công.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiPhong(
        DoiPhongViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu đổi phòng không hợp lệ.", errors));
        }

        var res = await _luuTruService.DoiPhongAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đổi phòng thành công.";
        return Json(res);
    }

    [HttpGet]
    public async Task<IActionResult> CheckOutPreview(Guid luuTruId, CancellationToken cancellationToken = default)
    {
        var res = await _luuTruService.GetCheckOutPreviewAsync(CurrentUserName, luuTruId, cancellationToken);
        return res.Success ? Json(res) : StatusCode(res.Code, res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(
        CheckOutViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu trả phòng không hợp lệ.", errors));
        }

        var res = await _luuTruService.CheckOutAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Trả phòng thành công.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemKhach(
        ThemKhachOGhepViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu khách hàng không hợp lệ.", errors));
        }

        var res = await _luuTruService.ThemKhachOGhepAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã xếp thêm khách vào phòng.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XoaKhach(
        Guid luuTruKhachId,
        Guid luuTruId,
        CancellationToken cancellationToken = default)
    {
        var res = await _luuTruService.XoaKhachOGhepAsync(CurrentUserName, luuTruKhachId, luuTruId, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã gỡ khách khỏi danh sách phòng.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiDaiDien(
        DoiNguoiDaiDienViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu người đại diện không hợp lệ.", errors));
        }

        var res = await _luuTruService.DoiNguoiDaiDienAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã cập nhật người đại diện phòng.";
        return Json(res);
    }
}
