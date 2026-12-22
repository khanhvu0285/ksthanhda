using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/mauin")]
[Authorize(Policy = Policies.AdminOrIT)]
public sealed class MauInApiController : BaseApiController
{
    private readonly IPrintTemplateService _templates;
    private readonly IPrinterService _printerService;

    public MauInApiController(IPrintTemplateService templates, IPrinterService printerService)
    {
        _templates = templates;
        _printerService = printerService;
    }

    [HttpGet]
    public ActionResult<Result<object>> GetWorkspace() =>
        FromResult(Result<object>.Ok(_templates.GetWorkspace()));

    [HttpPost("luu")]
    public ActionResult<Result<string>> Luu([FromForm] string id, [FromForm] string? json) =>
        FromResult(_templates.SaveJson(id, json));

    [HttpPost("macdinh")]
    public ActionResult<Result> MacDinh([FromForm] string id) =>
        FromResult(_templates.SetDefault(id));

    [HttpPost("battat")]
    public ActionResult<Result> BatTat([FromForm] string id, [FromForm] bool enabled) =>
        FromResult(_templates.SetEnabled(id, enabled));

    [HttpPost("nhanban")]
    public ActionResult<Result<string>> NhanBan([FromForm] string id, [FromForm] string? name = null) =>
        FromResult(_templates.Duplicate(id, name));

    [HttpPost("xoa")]
    public ActionResult<Result> Xoa([FromForm] string id) =>
        FromResult(_templates.Delete(id));

    [HttpPost("khoiphuc")]
    public ActionResult<Result> KhoiPhuc([FromForm] string id) =>
        FromResult(_templates.ResetToDefault(id));

    [HttpPost("inthu")]
    public ActionResult<Result<string>> InThu([FromForm] string id) =>
        FromResult(_printerService.PrintTemplateSample(id));
}
