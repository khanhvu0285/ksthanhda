using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.SupervisorDesk)]
public class BaoCaoController : BaseMvcController
{
    private readonly IBaoCaoService _baoCaoService;

    public BaoCaoController(IBaoCaoService baoCaoService)
    {
        _baoCaoService = baoCaoService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? tuNgay,
        DateTime? denNgay,
        string? tab,
        CancellationToken cancellationToken = default)
    {
        var result = await _baoCaoService.GetIndexAsync(
            CurrentUserName,
            tuNgay,
            denNgay,
            tab,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }
}
