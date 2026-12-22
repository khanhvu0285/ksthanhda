using Hotel.Common;
using Hotel.Models.ViewModels.LuuTrus;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/luutru")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class LuuTruApiController : BaseApiController
{
    private readonly ILuuTruService _luuTruService;

    public LuuTruApiController(ILuuTruService luuTruService)
    {
        _luuTruService = luuTruService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<LuuTruIndexViewModel>>> GetList(
        [FromQuery] string? tuKhoa,
        [FromQuery] int? trangThaiFilter,
        [FromQuery] bool? coXuatHoaDonFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            trangThaiFilter,
            coXuatHoaDonFilter,
            cancellationToken);

        return FromResult(result);
    }

    [HttpGet("check-schedule-warning")]
    public async Task<ActionResult<Result<LuuTruCheckInScheduleWarningViewModel>>> CheckScheduleWarning(
        [FromQuery] Guid phongId,
        [FromQuery] DateTime? gioTraDuKien = null,
        [FromQuery] Guid? datPhongId = null,
        [FromQuery] int? hinhThucThue = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.GetCheckInScheduleWarningAsync(
            CurrentUserName,
            phongId,
            gioTraDuKien,
            datPhongId,
            hinhThucThue,
            cancellationToken);

        return FromResult(result);
    }

    [HttpPost("check-in")]
    public async Task<ActionResult<Result<Guid>>> CheckIn(
        [FromForm] CheckInViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.CheckInAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Nhận phòng thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("doi-phong")]
    public async Task<ActionResult<Result>> DoiPhong(
        [FromForm] DoiPhongViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.DoiPhongAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đổi phòng thành công.");
        }

        return FromResult(result);
    }

    [HttpGet("check-out-preview")]
    public async Task<ActionResult<Result<CheckOutPreviewViewModel>>> CheckOutPreview(
        [FromQuery] Guid luuTruId,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.GetCheckOutPreviewAsync(CurrentUserName, luuTruId, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("check-out")]
    public async Task<ActionResult<Result>> CheckOut(
        [FromForm] CheckOutViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.CheckOutAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Trả phòng thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("them-khach")]
    public async Task<ActionResult<Result<Guid>>> ThemKhach(
        [FromForm] ThemKhachOGhepViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.ThemKhachOGhepAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Đã xếp thêm khách vào phòng.");
        }

        return FromResult(result);
    }

    [HttpPost("xoa-khach")]
    public async Task<ActionResult<Result>> XoaKhach(
        [FromForm] Guid luuTruKhachId,
        [FromForm] Guid luuTruId,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.XoaKhachOGhepAsync(CurrentUserName, luuTruKhachId, luuTruId, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã gỡ khách khỏi danh sách phòng.");
        }

        return FromResult(result);
    }

    [HttpPost("doi-dai-dien")]
    public async Task<ActionResult<Result>> DoiDaiDien(
        [FromForm] DoiNguoiDaiDienViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.DoiNguoiDaiDienAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã cập nhật người đại diện phòng.");
        }

        return FromResult(result);
    }
}
