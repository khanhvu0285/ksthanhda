using Hotel.Common;
using Hotel.Models.ViewModels.CaThuNgans;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/cathungan")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class CaThuNganApiController : BaseApiController
{
    private readonly ICaThuNganService _caThuNganService;

    public CaThuNganApiController(ICaThuNganService caThuNganService)
    {
        _caThuNganService = caThuNganService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<CaThuNganIndexViewModel>>> GetIndex(
        CancellationToken cancellationToken = default)
    {
        var result = await _caThuNganService.GetIndexAsync(CurrentUserName, cancellationToken);
        return FromResult(result);
    }

    [HttpPost("mo-ca")]
    public async Task<ActionResult<Result<Guid>>> MoCa(
        [FromForm] MoCaViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _caThuNganService.MoCaAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Mở ca thu ngân thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("dong-ca")]
    public async Task<ActionResult<Result>> DongCa(
        [FromForm] DongCaViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _caThuNganService.DongCaAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đóng ca thu ngân thành công.");
        }

        return FromResult(result);
    }
}
