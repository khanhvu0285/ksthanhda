using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class KhachHangController : BaseMvcController
{
    private readonly IKhachHangService _khachHangService;

    public KhachHangController(IKhachHangService khachHangService)
    {
        _khachHangService = khachHangService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _khachHangService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            trangThaiFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> AnhCccd(
        Guid khachHangId,
        bool matTruoc = true,
        CancellationToken cancellationToken = default)
    {
        var result = await _khachHangService.GetAnhCccdAsync(CurrentUserName, khachHangId, matTruoc, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        Response.Headers.CacheControl = "no-store";
        return File(result.Data.Bytes, result.Data.ContentType);
    }
}
