using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class DichVuController : BaseMvcController
{
    private readonly IDichVuService _dichVuService;

    public DichVuController(IDichVuService dichVuService)
    {
        _dichVuService = dichVuService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? nhomDichVuFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _dichVuService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            nhomDichVuFilter,
            trangThaiFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }
}
