using Hotel.Common;
using Hotel.Models.ViewModels.NhatKys;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/nhatky")]
[Authorize(Policy = Policies.SupervisorDesk)]
public sealed class NhatKyApiController : BaseApiController
{
    private readonly INhatKyService _nhatKyService;

    public NhatKyApiController(INhatKyService nhatKyService)
    {
        _nhatKyService = nhatKyService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<NhatKyIndexViewModel>>> GetList(
        [FromQuery] DateTime? tuNgay,
        [FromQuery] DateTime? denNgay,
        [FromQuery] string? tenBang,
        [FromQuery] string? nguoiThucHien,
        [FromQuery] string? tuKhoa,
        CancellationToken cancellationToken = default)
    {
        var result = await _nhatKyService.GetIndexAsync(
            CurrentUserName,
            tuNgay,
            denNgay,
            tenBang,
            nguoiThucHien,
            tuKhoa,
            cancellationToken);

        return FromResult(result);
    }
}
