using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.FrontDesk)]
public class LoaiPhongController : BaseMvcController
{
    private readonly ILoaiPhongService _loaiPhongService;

    public LoaiPhongController(ILoaiPhongService loaiPhongService)
    {
        _loaiPhongService = loaiPhongService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var result = await _loaiPhongService.GetIndexAsync(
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
}
