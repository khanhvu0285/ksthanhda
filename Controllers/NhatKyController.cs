using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.SupervisorDesk)]
public class NhatKyController : BaseMvcController
{
    private readonly INhatKyService _nhatKyService;

    public NhatKyController(INhatKyService nhatKyService)
    {
        _nhatKyService = nhatKyService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? tuNgay,
        DateTime? denNgay,
        string? tenBang,
        string? nguoiThucHien,
        string? tuKhoa,
        CancellationToken cancellationToken = default)
    {
        var res = await _nhatKyService.GetIndexAsync(
            CurrentUserName,
            tuNgay,
            denNgay,
            tenBang,
            nguoiThucHien,
            tuKhoa,
            cancellationToken);

        if (!res.Success || res.Data is null) return MapFailureResult(res);
        return View(res.Data);
    }
}
