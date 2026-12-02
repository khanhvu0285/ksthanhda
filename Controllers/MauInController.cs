using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

/// <summary>
/// Quản lý biểu mẫu in chuẩn: danh sách mẫu JSON, sửa bố cục, xem trước và đặt mặc định.
/// </summary>
[Authorize(Policy = Policies.AdminOrIT)]
public class MauInController : BaseMvcController
{
    private readonly IPrintTemplateService _templates;
    private readonly IPrinterService _printerService;

    public MauInController(IPrintTemplateService templates, IPrinterService printerService)
    {
        _templates = templates;
        _printerService = printerService;
    }

    [HttpGet]
    public IActionResult Index() => View(_templates.GetWorkspace());

    [HttpGet]
    public IActionResult Sua(string id)
    {
        var result = _templates.GetEditor(id);
        if (!result.Success || result.Data is null)
        {
            TempData["MauInError"] = result.Message ?? "Không tìm thấy biểu mẫu.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Luu(string id, string? json)
    {
        var result = _templates.SaveJson(id, json);
        return result.Success ? Json(result) : StatusCode(result.Code, result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MacDinh(string id) => JsonOrStatus(_templates.SetDefault(id));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult BatTat(string id, bool enabled) => JsonOrStatus(_templates.SetEnabled(id, enabled));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult NhanBan(string id, string? name = null) => JsonOrStatus(_templates.Duplicate(id, name));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Xoa(string id) => JsonOrStatus(_templates.Delete(id));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult KhoiPhuc(string id) => JsonOrStatus(_templates.ResetToDefault(id));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult InThu(string id) => JsonOrStatus(_printerService.PrintTemplateSample(id));

    [HttpGet]
    public IActionResult XemTruoc(string id, int? rong)
    {
        var result = _templates.RenderPreviewPng(id, rong);
        if (!result.Success || result.Data is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(result.Data, "image/png");
    }

    [HttpGet]
    public IActionResult XemTruocHtml(string id)
    {
        var result = _templates.RenderPreviewHtml(id);
        if (!result.Success || result.Data is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return Content(result.Data, "text/html; charset=utf-8");
    }

    private IActionResult JsonOrStatus(Result result) =>
        result.Success ? Json(result) : StatusCode(result.Code, result);

    private IActionResult JsonOrStatus<T>(Result<T> result) =>
        result.Success ? Json(result) : StatusCode(result.Code, result);
}
