using Hotel.Common;
using Hotel.Options;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

/// <summary>
/// Công cụ máy in: in nhiệt trực tiếp qua Windows spooler, không mở hộp thoại in của trình duyệt.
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Luu(PrinterSettings model)
    {
        var res = _printerService.SaveSettings(model);
        if (!res.Success)
        {
            return StatusCode(res.Code, res);
        }

        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult InThu()
    {
        var res = _printerService.PrintTestReceipt();
        if (!res.Success)
        {
            return StatusCode(res.Code, res);
        }

        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> InBienLai(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _printerService.PrintInvoiceAsync(CurrentUserName, id, cancellationToken);
        if (!res.Success)
        {
            return StatusCode(res.Code, res);
        }

        return Json(res);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> InTamTinh(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _printerService.PrintProformaAsync(CurrentUserName, id, cancellationToken);
        if (!res.Success)
        {
            return StatusCode(res.Code, res);
        }

        return Json(res);
    }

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
