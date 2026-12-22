using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class CaThuNganController : BaseMvcController
{
    private readonly ICaThuNganService _caThuNganService;

    public CaThuNganController(ICaThuNganService caThuNganService)
    {
        _caThuNganService = caThuNganService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var res = await _caThuNganService.GetIndexAsync(CurrentUserName, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }
}
