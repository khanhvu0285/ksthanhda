using Hotel.Common;
using Hotel.Options;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/mayin")]
[Authorize(Policy = Policies.FrontDesk)]
public sealed class MayInApiController : BaseApiController
{
    private readonly IPrinterService _printerService;

    public MayInApiController(IPrinterService printerService)
    {
        _printerService = printerService;
    }

    [HttpGet]
    public ActionResult<Result<object>> GetWorkspace() =>
        FromResult(Result<object>.Ok(_printerService.GetWorkspace()));

    [HttpPost("luu")]
    public ActionResult<Result> Luu([FromForm] PrinterSettings model) =>
        FromResult(_printerService.SaveSettings(model));

    [HttpPost("in-thu")]
    public ActionResult<Result<string>> InThu() =>
        FromResult(_printerService.PrintTestReceipt());

    [HttpPost("in-bien-lai")]
    public async Task<ActionResult<Result<string>>> InBienLai(
        [FromForm] Guid id,
        CancellationToken cancellationToken = default) =>
        FromResult(await _printerService.PrintInvoiceAsync(CurrentUserName, id, cancellationToken));

    [HttpPost("in-tam-tinh")]
    public async Task<ActionResult<Result<string>>> InTamTinh(
        [FromForm] Guid id,
        CancellationToken cancellationToken = default) =>
        FromResult(await _printerService.PrintProformaAsync(CurrentUserName, id, cancellationToken));
}
