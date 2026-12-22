using Hotel.Common;
using Hotel.Models.ViewModels.PhieuTinhTiens;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/phieutinhtien")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class PhieuTinhTienApiController : BaseApiController
{
    private readonly IPhieuTinhTienService _phieuTinhTienService;

    public PhieuTinhTienApiController(IPhieuTinhTienService phieuTinhTienService)
    {
        _phieuTinhTienService = phieuTinhTienService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<PhieuTinhTienIndexViewModel>>> GetList(
        [FromQuery] DateTime? ngayFilter,
        [FromQuery] int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _phieuTinhTienService.GetIndexAsync(CurrentUserName, ngayFilter, trangThaiFilter, cancellationToken);
        return FromResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<PhieuTinhTienDetailViewModel>>> GetDetail(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _phieuTinhTienService.GetDetailAsync(CurrentUserName, id, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("them-dong")]
    public async Task<ActionResult<Result<Guid>>> ThemDong(
        [FromForm] ThemDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _phieuTinhTienService.ThemDongAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Đã ghi nhận vào phiếu tính tiền.");
        }

        return FromResult(result);
    }

    [HttpPost("sua-dong")]
    public async Task<ActionResult<Result>> SuaDong(
        [FromForm] SuaDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _phieuTinhTienService.SuaDongAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã cập nhật dòng chi tiết phiếu tính tiền.");
        }

        return FromResult(result);
    }

    [HttpPost("xoa-dong")]
    public async Task<ActionResult<Result>> XoaDong(
        [FromForm] XoaDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _phieuTinhTienService.XoaDongAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã xóa dòng chi tiết phiếu tính tiền.");
        }

        return FromResult(result);
    }

    [HttpPost("thanh-toan")]
    public async Task<ActionResult<Result<Guid>>> ThanhToan(
        [FromForm] GhiNhanThanhToanViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _phieuTinhTienService.GhiNhanThanhToanAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Đã ghi nhận thanh toán.");
        }

        return FromResult(result);
    }
}
