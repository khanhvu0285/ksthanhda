using Hotel.Common;
using Hotel.Models.ViewModels.KhachHangs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/khachhang")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class KhachHangApiController : BaseApiController
{
    private readonly IKhachHangService _khachHangService;

    public KhachHangApiController(IKhachHangService khachHangService)
    {
        _khachHangService = khachHangService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<KhachHangIndexViewModel>>> GetList(
        [FromQuery] string? tuKhoa,
        [FromQuery] int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _khachHangService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            trangThaiFilter,
            cancellationToken);

        return FromResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(
        [FromForm] KhachHangSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.KhachHangId = null;

        var result = await _khachHangService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Thêm mới khách hàng thành công.");
        }

        return FromResult(result);
    }

    [HttpPut("{khachHangId:guid}")]
    public async Task<ActionResult<Result<Guid>>> Update(
        Guid khachHangId,
        [FromForm] KhachHangSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.KhachHangId = khachHangId;

        var result = await _khachHangService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Cập nhật khách hàng thành công.");
        }

        return FromResult(result);
    }

    [HttpDelete("{khachHangId:guid}")]
    public async Task<ActionResult<Result>> Delete(
        Guid khachHangId,
        CancellationToken cancellationToken = default)
    {
        var result = await _khachHangService.DeleteAsync(CurrentUserName, khachHangId, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Xóa khách hàng thành công.");
        }

        return FromResult(result);
    }
}
