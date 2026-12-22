using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

public class CanhBaoController : BaseMvcController
{
    private readonly ICanhBaoDoiSoatService _canhBaoService;

    public CanhBaoController(ICanhBaoDoiSoatService canhBaoService)
    {
        _canhBaoService = canhBaoService;
    }

    [Authorize(Policy = Policies.HousekeepingDesk)]
    [HttpGet]
    public async Task<IActionResult> VeSinh(
        int? tangFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.GetVeSinhIndexAsync(
            CurrentUserName,
            tangFilter,
            trangThaiFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [Authorize(Policy = Policies.FrontDesk)]
    [HttpGet]
    public async Task<IActionResult> Index(
        int? loaiFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _canhBaoService.GetCanhBaoIndexAsync(
            CurrentUserName,
            loaiFilter,
            trangThaiFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }
}
