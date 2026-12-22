using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class LuuTruController : BaseMvcController
{
    private readonly ILuuTruService _luuTruService;

    public LuuTruController(ILuuTruService luuTruService)
    {
        _luuTruService = luuTruService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? trangThaiFilter,
        bool? coXuatHoaDonFilter,
        CancellationToken cancellationToken = default)
    {
        var res = await _luuTruService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            trangThaiFilter,
            coXuatHoaDonFilter,
            cancellationToken);

        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }

    [HttpGet]
    public async Task<IActionResult> NhanPhong(
        Guid phongId,
        Guid? datPhongId = null,
        Guid? chiTietDatPhongId = null,
        string? returnUrl = null,
        CancellationToken cancellationToken = default)
    {
        var safeReturn = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Action("Index", "Phong") ?? "/Phong";

        var res = await _luuTruService.GetNhanPhongAsync(
            CurrentUserName,
            phongId,
            datPhongId,
            chiTietDatPhongId,
            safeReturn,
            cancellationToken);

        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }
}
