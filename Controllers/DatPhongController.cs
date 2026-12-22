using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class DatPhongController : BaseMvcController
{
    private readonly IDatPhongService _datPhongService;

    public DatPhongController(IDatPhongService datPhongService)
    {
        _datPhongService = datPhongService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var res = await _datPhongService.GetIndexAsync(CurrentUserName, tuKhoa, trangThaiFilter, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }
}
