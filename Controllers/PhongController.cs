using Hotel.Common;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

[Authorize(Policy = Policies.AllStaff)]
public class PhongController : BaseMvcController
{
    private readonly IPhongService _phongService;

    public PhongController(IPhongService phongService)
    {
        _phongService = phongService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        Guid? loaiPhongIdFilter,
        int? trangThaiPhongFilter,
        int? tangFilter = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            loaiPhongIdFilter,
            trangThaiPhongFilter,
            tangFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View(result.Data);
    }

    [HttpGet]
    [Authorize(Policy = Policies.SupervisorDesk)]
    public async Task<IActionResult> QuanLy(
        string? tuKhoa,
        Guid? loaiPhongIdFilter,
        int? trangThaiPhongFilter,
        int? tangFilter = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            loaiPhongIdFilter,
            trangThaiPhongFilter,
            tangFilter,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            return MapFailureResult(result);
        }

        return View("QuanLy", result.Data);
    }
}
