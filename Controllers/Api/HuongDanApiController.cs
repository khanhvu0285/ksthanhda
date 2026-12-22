using Hotel.Common;
using Hotel.Models.ViewModels.HuongDans;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/huongdan")]
[Authorize(Policy = Policies.AllStaff)]
public sealed class HuongDanApiController : BaseApiController
{
    private readonly IHuongDanService _huongDanService;

    public HuongDanApiController(IHuongDanService huongDanService)
    {
        _huongDanService = huongDanService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<HuongDanIndexViewModel>>> GetGuide(
        [FromQuery] string? vaiTro = null,
        [FromQuery] string? muc = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _huongDanService.GetGuideViewModelAsync(
            CurrentUserName,
            vaiTro,
            muc,
            cancellationToken);

        return FromResult(result);
    }
}
