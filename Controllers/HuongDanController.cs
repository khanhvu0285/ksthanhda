using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.AllStaff)]
public sealed class HuongDanController : BaseMvcController
{
    private readonly IHuongDanService _huongDanService;

    public HuongDanController(IHuongDanService huongDanService)
    {
        _huongDanService = huongDanService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? vaiTro = null,
        string? muc = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _huongDanService.GetGuideViewModelAsync(
            CurrentUserName,
            vaiTro,
            muc,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }
}
