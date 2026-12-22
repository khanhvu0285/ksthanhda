using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

/// <summary>
/// Công cụ máy in: hiển thị giao diện cấu hình và ảnh xem trước biên lai/phiếu tạm tính.
/// </summary>
[Authorize(Policy = Policies.FrontDesk)]
public class MayInController : BaseMvcController
{
    private readonly IPrinterService _printerService;

    public MayInController(IPrinterService printerService)
    {
        _printerService = printerService;
    }

    [HttpGet]
    public IActionResult Index() => View(_printerService.GetWorkspace());

    [HttpGet]
    public IActionResult AnhMau(int? rong)
    {
        var res = _printerService.RenderSamplePng(rong ?? 80);
        if (!res.Success || res.Data is null)
        {
            return NotFound();
        }

        return File(res.Data, "image/png");
    }

    [HttpGet]
    public async Task<IActionResult> AnhBienLai(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _printerService.RenderInvoicePngAsync(CurrentUserName, id, cancellationToken);
        if (!res.Success || res.Data is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(res.Data, "image/png");
    }

    [HttpGet]
    public async Task<IActionResult> AnhTamTinh(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _printerService.RenderProformaPngAsync(CurrentUserName, id, cancellationToken);
        if (!res.Success || res.Data is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(res.Data, "image/png");
    }
}
