using Hotel.Common;
using Hotel.Models.ViewModels.Phongs;
using Hotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[Route("api/phong")]
[Authorize(Policy = Policies.AllStaff)]
public sealed class PhongApiController : BaseApiController
{
    private readonly IPhongService _phongService;

    public PhongApiController(IPhongService phongService)
    {
        _phongService = phongService;
    }

    [HttpGet]
    public async Task<ActionResult<Result<PhongIndexViewModel>>> GetList(
        [FromQuery] string? tuKhoa,
        [FromQuery] Guid? loaiPhongIdFilter,
        [FromQuery] int? trangThaiPhongFilter,
        [FromQuery] int? tangFilter = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.GetIndexAsync(
            CurrentUserName,
            tuKhoa,
            loaiPhongIdFilter,
            trangThaiPhongFilter,
            tangFilter,
            cancellationToken);

        return FromResult(result);
    }

    [HttpPost("save")]
    public async Task<ActionResult<Result<Guid>>> Save(
        [FromForm] PhongSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.SaveAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result<Guid>.Ok(result.Data, "Lưu thông tin phòng thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("change-status")]
    public async Task<ActionResult<Result>> ChangeStatus(
        [FromForm] PhongDoiTrangThaiViewModel model,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.ChangeTrangThaiAsync(CurrentUserName, model, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Cập nhật trạng thái phòng thành công.");
        }

        return FromResult(result);
    }

    [HttpPost("delete")]
    public async Task<ActionResult<Result>> Delete(
        [FromForm] Guid phongId,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.DeleteAsync(CurrentUserName, phongId, cancellationToken);
        if (result.Success && string.IsNullOrWhiteSpace(result.Message))
        {
            result = Result.Ok("Đã xóa phòng.");
        }

        return FromResult(result);
    }

    [HttpGet("history")]
    public async Task<ActionResult<Result<object>>> History(
        [FromQuery] Guid? phongId,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.GetLichSuAsync(CurrentUserName, phongId, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return FromResult(Result<object>.Fail(result.Code, result.Message ?? "Không thể tải lịch sử trạng thái.", result.Errors));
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

        return FromResult(Result<object>.Ok(rows));
    }

    [HttpGet("stay-detail")]
    [Authorize(Policy = Policies.FrontDesk)]
    public async Task<ActionResult<Result<object>>> StayDetail(
        [FromQuery] Guid luuTruId,
        CancellationToken cancellationToken = default)
    {
        var result = await _phongService.GetStayDetailAsync(CurrentUserName, luuTruId, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return FromResult(Result<object>.Fail(result.Code, result.Message ?? "Không thể tải chi tiết khách & dịch vụ phòng.", result.Errors));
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

        return FromResult(Result<object>.Ok(new { stay, guests, items }));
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
