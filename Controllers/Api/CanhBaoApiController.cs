using Hotel.Common;
using Hotel.Models.ViewModels.CanhBaos;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/canhbao")]
public sealed class CanhBaoApiController : BaseApiController
{
    private readonly ICanhBaoDoiSoatService _canhBaoService;

    public CanhBaoApiController(ICanhBaoDoiSoatService canhBaoService)
    {
        _canhBaoService = canhBaoService;
    }

    [Authorize(Policy = Policies.HousekeepingDesk)]
    [HttpGet("vesinh")]
    public async Task<ActionResult<Result<VeSinhIndexViewModel>>> GetVeSinh(
        [FromQuery] int? tangFilter,
        [FromQuery] int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.GetVeSinhIndexAsync(
            CurrentUserName,
            tangFilter,
            trangThaiFilter,
            cancellationToken);

        return FromResult(result);
    }

    [Authorize(Policy = Policies.HousekeepingDesk)]
    [HttpPost("baobatthuong")]
    public async Task<ActionResult<Result<Guid>>> BaoBatThuong(
        [FromForm] BaoBatThuongViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.BaoBatThuongAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Đã gửi cảnh báo đối soát thành công.");
        }

        return FromResult(result);
    }

    [Authorize(Policy = Policies.HousekeepingDesk)]
    [HttpPost("themdichvu")]
    public async Task<ActionResult<Result<Guid>>> ThemDichVu(
        [FromForm] ThemDichVuBuongPhongViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.ThemDichVuBuongPhongAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Đã ghi dịch vụ vào phiếu tính tiền.");
        }

        return FromResult(result);
    }

    [Authorize(Policy = Policies.FrontDesk)]
    [HttpGet]
    public async Task<ActionResult<Result<CanhBaoIndexViewModel>>> GetList(
        [FromQuery] int? loaiFilter,
        [FromQuery] int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.GetCanhBaoIndexAsync(
            CurrentUserName,
            loaiFilter,
            trangThaiFilter,
            cancellationToken);

        return FromResult(result);
    }

    [Authorize(Policy = Policies.SupervisorDesk)]
    [HttpPost("quetdoisoat")]
    public async Task<ActionResult<Result<string>>> QuetDoiSoat(CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.QuetDoiSoatHeThongAsync(CurrentUserName, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<string>.Ok(result.Data ?? string.Empty, "Đã hoàn tất quét đối soát.");
        }

        return FromResult(result);
    }

    [Authorize(Policy = Policies.SupervisorDesk)]
    [HttpPost("xuly")]
    public async Task<ActionResult<Result>> XuLy(
        [FromForm] XuLyCanhBaoViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.XuLyCanhBaoAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã xử lý cảnh báo đối soát.");
        }

        return FromResult(result);
    }
}
