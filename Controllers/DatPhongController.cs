using Hotel.Common;
using Hotel.Models.ViewModels.DatPhongs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class DatPhongController : BaseMvcController
{
    private readonly IDatPhongService _datPhongService;
    private readonly ILuuTruService _luuTruService;

    public DatPhongController(IDatPhongService datPhongService, ILuuTruService luuTruService)
    {
        _datPhongService = datPhongService;
        _luuTruService = luuTruService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var res = await _datPhongService.GetIndexAsync(CurrentUserName, tuKhoa, trangThaiFilter, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        DatPhongCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu đặt phòng không hợp lệ.", errors));
        }

        var res = await _datPhongService.CreateAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Tạo phiếu đặt phòng thành công.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(
        DatPhongHuyViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu hủy đặt phòng không hợp lệ.", errors));
        }

        var res = await _datPhongService.HuyAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã hủy đặt phòng.";
        return Json(res);
    }

    [HttpGet]
    public async Task<IActionResult> WindowQuota(
        DateTime ngayNhan,
        DateTime ngayTra,
        int hinhThucThue = 3,
        Guid? excludeDatPhongId = null,
        CancellationToken cancellationToken = default)
    {
        var res = await _datPhongService.GetWindowQuotaAsync(CurrentUserName, ngayNhan, ngayTra, hinhThucThue, excludeDatPhongId, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);
        return Json(res);
    }

    [HttpGet]
    public async Task<IActionResult> PickRoomData(
        Guid datPhongId,
        CancellationToken cancellationToken = default)
    {
        var res = await _datPhongService.GetPickRoomDataAsync(CurrentUserName, datPhongId, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateEstimate(
        DatPhongUpdateEstimateViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu điều chỉnh ước chừng không hợp lệ.", errors));
        }

        var res = await _datPhongService.UpdateEstimateAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã cập nhật số lượng phòng giữ chỗ.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustRooms(
        [FromBody] DatPhongAdjustRoomsViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu điều chỉnh phòng không hợp lệ.", errors));
        }

        var res = await _datPhongService.AdjustRoomsAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Đã cập nhật danh sách phòng.";
        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BatchCheckIn(
        [FromBody] DatPhongBatchCheckInViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
            return StatusCode(400, Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu nhận phòng không hợp lệ.", errors));
        }

        var res = await _luuTruService.BatchCheckInFromBookingAsync(CurrentUserName, model, cancellationToken);
        if (!res.Success) return StatusCode(res.Code, res);

        TempData["Success"] = res.Message ?? "Nhận phòng thành công.";
        return Json(res);
    }
}
