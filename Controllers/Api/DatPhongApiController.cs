using Hotel.Common;
using Hotel.Models.ViewModels.DatPhongs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/datphong")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class DatPhongApiController : BaseApiController
{
    private readonly IDatPhongService _datPhongService;
    private readonly ILuuTruService _luuTruService;

    public DatPhongApiController(IDatPhongService datPhongService, ILuuTruService luuTruService)
    {
        _datPhongService = datPhongService;
        _luuTruService = luuTruService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<DatPhongIndexViewModel>>> GetList(
        [FromQuery] string? tuKhoa,
        [FromQuery] int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _datPhongService.GetIndexAsync(CurrentUserName, tuKhoa, trangThaiFilter, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<Guid>>> Create(
        [FromForm] DatPhongCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _datPhongService.CreateAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Tạo phiếu đặt phòng thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("huy")]
    public async Task<ActionResult<Result>> Huy(
        [FromForm] DatPhongHuyViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _datPhongService.HuyAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã hủy đặt phòng.");
        }

        return FromResult(result);
    }

    [HttpGet("window-quota")]
    public async Task<ActionResult<Result<WindowQuotaSummaryViewModel>>> WindowQuota(
        [FromQuery] DateTime ngayNhan,
        [FromQuery] DateTime ngayTra,
        [FromQuery] int hinhThucThue = 3,
        [FromQuery] Guid? excludeDatPhongId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _datPhongService.GetWindowQuotaAsync(
            CurrentUserName,
            ngayNhan,
            ngayTra,
            hinhThucThue,
            excludeDatPhongId,
            cancellationToken);

        return FromResult(result);
    }

    [HttpGet("pick-room-data")]
    public async Task<ActionResult<Result<DatPhongPickRoomDataViewModel>>> PickRoomData(
        [FromQuery] Guid datPhongId,
        CancellationToken cancellationToken = default)
    {
        var result = await _datPhongService.GetPickRoomDataAsync(CurrentUserName, datPhongId, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("update-estimate")]
    public async Task<ActionResult<Result>> UpdateEstimate(
        [FromForm] DatPhongUpdateEstimateViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _datPhongService.UpdateEstimateAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã cập nhật số lượng phòng giữ chỗ.");
        }

        return FromResult(result);
    }

    [HttpPost("adjust-rooms")]
    public async Task<ActionResult<Result>> AdjustRooms(
        [FromBody] DatPhongAdjustRoomsViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _datPhongService.AdjustRoomsAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã cập nhật danh sách phòng.");
        }

        return FromResult(result);
    }

    [HttpPost("batch-check-in")]
    public async Task<ActionResult<Result>> BatchCheckIn(
        [FromBody] DatPhongBatchCheckInViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _luuTruService.BatchCheckInFromBookingAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Nhận phòng thành công.");
        }

        return FromResult(result);
    }
}
