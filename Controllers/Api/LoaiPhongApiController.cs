using Hotel.Common;
using Hotel.Models.ViewModels.LoaiPhongs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/loaiphong")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class LoaiPhongApiController : BaseApiController
{
    private readonly ILoaiPhongService _loaiPhongService;

    public LoaiPhongApiController(ILoaiPhongService loaiPhongService)
    {
        _loaiPhongService = loaiPhongService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<LoaiPhongIndexViewModel>>> GetList(
        [FromQuery] string? tuKhoa,
        [FromQuery] int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _loaiPhongService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            trangThaiFilter,
            cancellationToken);

        return FromResult(result);
    }

    [HttpPost]
    [Authorize(Policy = Policies.SupervisorDesk)]
    public async Task<ActionResult<Result<Guid>>> Create(
        [FromBody] LoaiPhongSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.LoaiPhongId = null;

        var result = await _loaiPhongService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Tạo loại phòng thành công.");
        }

        return FromResult(result);
    }

    [HttpPut("{loaiPhongId:guid}")]
    [Authorize(Policy = Policies.SupervisorDesk)]
    public async Task<ActionResult<Result<Guid>>> Update(
        Guid loaiPhongId,
        [FromBody] LoaiPhongSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.LoaiPhongId = loaiPhongId;

        var result = await _loaiPhongService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Cập nhật loại phòng thành công.");
        }

        return FromResult(result);
    }

    [HttpDelete("{loaiPhongId:guid}")]
    [Authorize(Policy = Policies.SupervisorDesk)]
    public async Task<ActionResult<Result>> Delete(
        Guid loaiPhongId,
        CancellationToken cancellationToken = default)
    {
        var result = await _loaiPhongService.DeleteAsync(CurrentUserName, loaiPhongId, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã xóa loại phòng.");
        }

        return FromResult(result);
    }
}
