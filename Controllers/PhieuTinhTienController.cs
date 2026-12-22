using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class PhieuTinhTienController : BaseMvcController
{
    private readonly IPhieuTinhTienService _phieuTinhTienService;

    public PhieuTinhTienController(IPhieuTinhTienService phieuTinhTienService)
    {
        _phieuTinhTienService = phieuTinhTienService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? ngayFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var res = await _phieuTinhTienService.GetIndexAsync(CurrentUserName, ngayFilter, trangThaiFilter, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _phieuTinhTienService.GetDetailAsync(CurrentUserName, id, cancellationToken);
        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }
}
