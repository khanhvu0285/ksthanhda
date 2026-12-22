using Hotel.Common;
using Hotel.Models.ViewModels.DichVus;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/dichvu")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class DichVuApiController : BaseApiController
{
    private readonly IDichVuService _dichVuService;

    public DichVuApiController(IDichVuService dichVuService)
    {
        _dichVuService = dichVuService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<DichVuIndexViewModel>>> GetList(
        [FromQuery] string? tuKhoa,
        [FromQuery] int? nhomDichVuFilter,
        [FromQuery] int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _dichVuService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            nhomDichVuFilter,
            trangThaiFilter,
            cancellationToken);

        return FromResult(result);
    }

    [HttpPost]
    [Authorize(Policy = Policies.SupervisorDesk)]
    public async Task<ActionResult<Result<Guid>>> Create(
        [FromForm] DichVuSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.DichVuId = null;

        var result = await _dichVuService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Thêm mới dịch vụ thành công.");
        }

        return FromResult(result);
    }

    [HttpPut("{dichVuId:guid}")]
    [Authorize(Policy = Policies.SupervisorDesk)]
    public async Task<ActionResult<Result<Guid>>> Update(
        Guid dichVuId,
        [FromForm] DichVuSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.DichVuId = dichVuId;

        var result = await _dichVuService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Cập nhật dịch vụ thành công.");
        }

        return FromResult(result);
    }

    [HttpDelete("{dichVuId:guid}")]
    [Authorize(Policy = Policies.SupervisorDesk)]
    public async Task<ActionResult<Result>> Delete(
        Guid dichVuId,
        CancellationToken cancellationToken = default)
    {
        var result = await _dichVuService.DeleteAsync(CurrentUserName, dichVuId, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Xóa dịch vụ thành công.");
        }

        return FromResult(result);
    }
}
