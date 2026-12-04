using Hotel.Common;
using Hotel.Models.ViewModels.Phongs;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(
        PhongSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var fail = Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu phòng không hợp lệ.", errors);
            return StatusCode(fail.Code, fail);
        }

        var result = await _phongService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Lưu thông tin phòng thành công.";
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(
        PhongDoiTrangThaiViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var fail = Result.Fail(400, errors.FirstOrDefault() ?? "Dữ liệu đổi trạng thái không hợp lệ.", errors);
            return StatusCode(fail.Code, fail);
        }

        var result = await _phongService.ChangeTrangThaiAsync(CurrentUserName, model, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Cập nhật trạng thái phòng thành công.";
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        Guid phongId,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.DeleteAsync(CurrentUserName, phongId, cancellationToken);
        if (!result.Success)
        {
            return StatusCode(result.Code, result);
        }

        TempData["Success"] = result.Message ?? "Đã xóa phòng.";
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> History(
        Guid? phongId,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.GetLichSuAsync(CurrentUserName, phongId, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return StatusCode(result.Code, Result.Fail(result.Code, result.Message ?? "Không thể tải lịch sử trạng thái."));
        }

        var rows = result.Data.Select(x => new
        {
            lichSuId = x.LichSuId,
            phongId = x.PhongId,
            soPhong = x.SoPhong ?? "---",
            tang = x.Tang,
            roomLabel = RoomDisplayHelper.FormatRoom(x.SoPhong, x.Tang),
            tuTrangThai = x.TuTrangThai,
            tuTrangThaiText = x.TuTrangThai.HasValue
                ? EnumExtensions.GetTrangThaiPhongDescription(x.TuTrangThai)
                : "Khởi tạo",
            denTrangThai = x.DenTrangThai,
            denTrangThaiText = EnumExtensions.GetTrangThaiPhongDescription(x.DenTrangThai),
            hanhDongNguon = x.HanhDongNguon,
            hanhDongNguonText = MapHanhDongNguon(x.HanhDongNguon),
            luuTruId = x.LuuTruId,
            datPhongId = x.DatPhongId,
            ghiChu = x.GhiChu ?? string.Empty,
            createBy = x.CreateBy ?? "---",
            createDateText = x.CreateDate.HasValue ? x.CreateDate.Value.ToString("dd/MM/yyyy HH:mm") : "---"
        });

        return Json(Result<object>.Ok(rows));
    }

    [HttpGet]
    [Authorize(Policy = Policies.FrontDesk)]
    public async Task<IActionResult> StayDetail(
        Guid luuTruId,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.GetStayDetailAsync(CurrentUserName, luuTruId, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return StatusCode(result.Code, Result.Fail(result.Code, result.Message ?? "Không thể tải chi tiết khách & dịch vụ phòng."));
        }

        var d = result.Data;
        var stay = new
        {
            luuTruId = d.LuuTru.LuuTruId,
            phieuTinhTienId = d.PhieuTinhTien.PhieuTinhTienId,
            roomLabel = RoomDisplayHelper.FormatRoom(d.LuuTru.SoPhong ?? d.PhieuTinhTien.SoPhong, d.LuuTru.Tang ?? d.PhieuTinhTien.Tang),
            hinhThucText = d.ThoiGianOInfo?.HinhThucThueText ?? EnumExtensions.GetHinhThucThueDescription(d.LuuTru.HinhThucThue),
            donViText = d.ThoiGianOInfo?.DonViText ?? RoomChargeService.ResolveUnitText(d.LuuTru.HinhThucThue),
            thoiGianDaO = d.ThoiGianOInfo?.ThoiGianDaO ?? "---",
            soLuongTinhTien = d.ThoiGianOInfo?.SoLuongTinhTien ?? 1m,
            isOvertime = d.ThoiGianOInfo?.IsOvertime ?? false,
            quaGioText = d.ThoiGianOInfo?.QuaGioText ?? string.Empty,
            donGiaApDung = d.LuuTru.DonGiaApDung ?? 0m,
            gioNhanText = d.LuuTru.GioNhanPhong.HasValue ? d.LuuTru.GioNhanPhong.Value.ToString("HH:mm dd/MM/yyyy") : "---",
            gioTraDuKienText = d.LuuTru.GioTraDuKien.HasValue ? d.LuuTru.GioTraDuKien.Value.ToString("HH:mm dd/MM/yyyy") : "---",
            soNguoiO = d.LuuTru.SoNguoiO ?? d.KhachTrongPhongs.Count,
            coXuatHoaDon = d.LuuTru.CoXuatHoaDon,
            ghiChu = d.LuuTru.GhiChu ?? string.Empty,
            tongChiPhi = d.PhieuTinhTien.TongChiPhi,
            tongDaThu = d.PhieuTinhTien.TongDaThu,
            conNo = d.PhieuTinhTien.ConNo,
            phieuTinhTienUrl = Url.Action("ChiTiet", "PhieuTinhTien", new { id = d.LuuTru.LuuTruId })
        };

        var guests = d.KhachTrongPhongs.Select(g => new
        {
            khachHangId = g.KhachHangId,
            hoTen = g.HoTen ?? "---",
            laKhachChinh = g.LaKhachChinh,
            namSinh = g.NgaySinh.HasValue ? g.NgaySinh.Value.Year.ToString() : "---",
            gioiTinhText = EnumExtensions.GetGioiTinhDescription(g.GioiTinh),
            quocTich = string.IsNullOrWhiteSpace(g.QuocTich) ? "Việt Nam" : g.QuocTich,
            soDienThoai = string.IsNullOrWhiteSpace(g.SoDienThoai) ? "---" : g.SoDienThoai,
            soGiayTo = string.IsNullOrWhiteSpace(g.SoGiayTo) ? "---" : g.SoGiayTo,
            ghiChu = g.GhiChu ?? string.Empty,
            coCccdMatTruoc = g.CoCccdMatTruoc,
            coCccdMatSau = g.CoCccdMatSau,
            cccdImageUrl = Url.Action("AnhCccd", "KhachHang")
        });

        var items = d.ChiTiet.Select(c => new
        {
            chiTietPhieuTinhTienId = c.ChiTietPhieuTinhTienId,
            loaiDong = c.LoaiDong ?? 0,
            loaiDongText = EnumExtensions.GetDescription(c.LoaiDong.HasValue && Enum.IsDefined(typeof(LoaiDongPhieuTinhTienEnum), c.LoaiDong.Value)
                ? (LoaiDongPhieuTinhTienEnum)c.LoaiDong.Value
                : LoaiDongPhieuTinhTienEnum.DichVu),
            isService = c.LoaiDong is (int)LoaiDongPhieuTinhTienEnum.DichVu or (int)LoaiDongPhieuTinhTienEnum.PhuThuKhac or (int)LoaiDongPhieuTinhTienEnum.PhuThuQuaGio,
            tenDichVu = c.TenDichVu ?? c.DienGiai ?? "---",
            donViTinh = c.DonViTinh ?? string.Empty,
            dienGiai = c.DienGiai ?? string.Empty,
            soLuong = c.SoLuong ?? 0m,
            donGia = c.DonGia ?? 0m,
            thanhTien = c.ThanhTien ?? 0m,
            lyDoDieuChinh = c.LyDoDieuChinh ?? string.Empty,
            thoiGianText = c.CreateDate.HasValue ? c.CreateDate.Value.ToString("HH:mm dd/MM/yyyy") : "---",
            createBy = c.CreateBy ?? "---"
        });

        return Json(Result<object>.Ok(new { stay, guests, items }));
    }

    private static string MapHanhDongNguon(string? source) => source switch
    {
        "KhoiTaoPhong" => "Khởi tạo phòng",
        "AdminCapNhatPhong" => "Admin cập nhật thông tin",
        "BuongPhongCapNhat" => "Buồng phòng cập nhật",
        "CapNhatTrangThai" => "Đổi trạng thái thủ công",
        "DatPhong" => "Giữ phòng đặt trước",
        "HuyDatPhong" => "Hủy đặt phòng",
        "NhanPhong" => "Nhận phòng",
        "DoiPhong" => "Đổi phòng",
        "TraPhong" => "Trả phòng",
        null or "" => "Hệ thống",
        _ => source
    };
}
