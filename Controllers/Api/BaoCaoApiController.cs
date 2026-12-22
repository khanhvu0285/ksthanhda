using Hotel.Common;
using Hotel.Models.ViewModels.BaoCaos;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/baocao")]
[Authorize(Policy = Policies.SupervisorDesk)]
public sealed class BaoCaoApiController : BaseApiController
{
    private readonly IBaoCaoService _baoCaoService;

    public BaoCaoApiController(IBaoCaoService baoCaoService)
    {
        _baoCaoService = baoCaoService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<BaoCaoIndexViewModel>>> GetIndex(
        [FromQuery] DateTime? tuNgay,
        [FromQuery] DateTime? denNgay,
        [FromQuery] string? tab,
        CancellationToken cancellationToken = default)
    {
        var result = await _baoCaoService.GetIndexAsync(
            CurrentUserName,
            tuNgay,
            denNgay,
            tab,
            cancellationToken);

        return FromResult(result);
    }
}
