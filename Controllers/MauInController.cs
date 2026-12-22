using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

/// <summary>
/// Quản lý biểu mẫu in chuẩn: danh sách mẫu JSON, sửa bố cục và xem trước.
/// </summary>
[Authorize(Policy = Policies.AdminOrIT)]
public class MauInController : BaseMvcController
{
    private readonly IPrintTemplateService _templates;

    public MauInController(IPrintTemplateService templates)
    {
        _templates = templates;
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
}
