using Hotel.Common;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/hoadontaichinh")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class HoaDonTaiChinhApiController : BaseApiController
{
    private readonly IHoaDonTaiChinhService _hoaDonService;

    public HoaDonTaiChinhApiController(IHoaDonTaiChinhService hoaDonService)
    {
        _hoaDonService = hoaDonService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<HoaDonTaiChinhIndexViewModel>>> GetList(
        [FromQuery] DateTime? tuNgay,
        [FromQuery] DateTime? denNgay,
        [FromQuery] int? trangThaiFilter,
        [FromQuery] string? tuKhoa,
        CancellationToken cancellationToken = default)
    {
        var result = await _hoaDonService.GetIndexAsync(
            CurrentUserName,
            tuNgay,
            denNgay,
            trangThaiFilter,
            tuKhoa,
            cancellationToken);

        return FromResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<HoaDonTaiChinhDetailViewModel>>> GetDetail(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _hoaDonService.GetDetailAsync(CurrentUserName, id, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("luu-thong-tin")]
    public async Task<ActionResult<Result<Guid>>> LuuThongTin(
        [FromForm] HoaDonTaiChinhSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _hoaDonService.LuuHoaDonAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Đã lưu thông tin công ty & xuất biên lai.");
        }

        return FromResult(result);
    }

    [HttpPost("huy-hoa-don")]
    public async Task<ActionResult<Result>> HuyHoaDon(
        [FromForm] HoaDonTaiChinhHuyViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _hoaDonService.HuyHoaDonAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã hủy biên lai.");
        }

        return FromResult(result);
    }
}
