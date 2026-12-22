using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class HoaDonTaiChinhController : BaseMvcController
{
    private readonly IHoaDonTaiChinhService _hoaDonService;

    public HoaDonTaiChinhController(IHoaDonTaiChinhService hoaDonService)
    {
        _hoaDonService = hoaDonService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? tuNgay,
        DateTime? denNgay,
        int? trangThaiFilter,
        string? tuKhoa,
        CancellationToken cancellationToken = default)
    {
        var res = await _hoaDonService.GetIndexAsync(
            CurrentUserName,
            tuNgay,
            denNgay,
            trangThaiFilter,
            tuKhoa,
            cancellationToken);

        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _hoaDonService.GetDetailAsync(CurrentUserName, id, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }
}
