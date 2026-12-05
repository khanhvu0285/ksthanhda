using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.KhachHangs;

namespace Hotel.Services;

public sealed class KhachHangService : IKhachHangService
{
    private readonly IKhachHangRepository _khachHangs;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly INhatKyService _nhatKy;

    public KhachHangService(
        IKhachHangRepository khachHangs,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        INhatKyService nhatKy)
    {
        _khachHangs = khachHangs;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _nhatKy = nhatKy;
    }

    public async Task<Result<KhachHangIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<KhachHangIndexViewModel>.Fail(403, "Bạn không có quyền truy cập thông tin khách hàng.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);

        var items = await _khachHangs.GetListKhachHangAsync(
            tuKhoa?.Trim(),
            trangThaiFilter,
            cancellationToken: cancellationToken);

        var allForCounts = trangThaiFilter.HasValue
            ? await _khachHangs.GetListKhachHangAsync(tuKhoa?.Trim(), null, cancellationToken: cancellationToken)
            : items;
        var statusCounts = allForCounts
            .GroupBy(x => x.TrangThai ?? 1)
            .ToDictionary(g => g.Key, g => g.Count());

        var vm = new KhachHangIndexViewModel
        {
            Items = items,
            TuKhoa = tuKhoa?.Trim(),
            TrangThaiFilter = trangThaiFilter,
            CoQuyenQuanTri = isAdmin,
            CreateForm = new KhachHangSaveViewModel(),
            TotalAllCount = allForCounts.Count,
            StatusCounts = statusCounts
        };

        return Result<KhachHangIndexViewModel>.Ok(vm);
    }

    public async Task<Result<Guid>> SaveAsync(
        string currentUser,
        KhachHangSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Chỉ Admin hoặc Lễ tân mới được phép cập nhật hồ sơ khách hàng.");
        }

        var hoTen = model.HoTen?.Trim();
        if (string.IsNullOrWhiteSpace(hoTen))
        {
            return Result<Guid>.Fail(400, "Vui lòng nhập họ và tên khách hàng.");
        }

        if (model.NgaySinh.HasValue && model.NgaySinh.Value.Date > DateTime.Today)
        {
            return Result<Guid>.Fail(400, "Ngày sinh không được lớn hơn ngày hiện tại.");
        }

        var frontBytesRes = await SharedFunctions.ReadImageBytesAsync(model.FileCccdMatTruoc, "CCCD mặt trước", cancellationToken);
        if (!frontBytesRes.Success)
        {
            return Result<Guid>.Fail(frontBytesRes.Code, frontBytesRes.Message ?? "Ảnh CCCD mặt trước không hợp lệ.");
        }

        var backBytesRes = await SharedFunctions.ReadImageBytesAsync(model.FileCccdMatSau, "CCCD mặt sau", cancellationToken);
        if (!backBytesRes.Success)
        {
            return Result<Guid>.Fail(backBytesRes.Code, backBytesRes.Message ?? "Ảnh CCCD mặt sau không hợp lệ.");
        }

        var gioiTinh = model.GioiTinh.HasValue && Enum.IsDefined(typeof(GioiTinhEnum), model.GioiTinh.Value)
            ? model.GioiTinh.Value
            : (int)GioiTinhEnum.Nam;

        var trangThai = Enum.IsDefined(typeof(TrangThaiLoaiPhongEnum), model.TrangThai)
            ? model.TrangThai
            : (int)TrangThaiLoaiPhongEnum.HoatDong;

        var isEdit = model.KhachHangId is not null && model.KhachHangId != Guid.Empty;
        var entity = new KhachHang
        {
            KhachHangId = model.KhachHangId,
            HoTen = hoTen,
            NgaySinh = model.NgaySinh?.Date,
            SoDienThoai = model.SoDienThoai?.Trim(),
            SoGiayTo = model.SoGiayTo?.Trim(),
            GioiTinh = gioiTinh,
            QuocTich = string.IsNullOrWhiteSpace(model.QuocTich) ? "Việt Nam" : model.QuocTich.Trim(),
            DiaChi = isEdit
                ? (model.DiaChi?.Trim() ?? string.Empty)
                : (string.IsNullOrWhiteSpace(model.DiaChi) ? null : model.DiaChi.Trim()),
            CccdMatTruoc = frontBytesRes.Data,
            CccdMatSau = backBytesRes.Data,
            GhiChu = model.GhiChu?.Trim(),
            TrangThai = trangThai,
            CurrentUser = currentUser
        };

        if (model.KhachHangId is null || model.KhachHangId == Guid.Empty)
        {
            var createRes = await _khachHangs.CreateItemKhachHangAsync(entity, cancellationToken: cancellationToken);
            if (createRes.Success)
            {
                await _nhatKy.GhiAsync(
                    currentUser,
                    "KhachHang",
                    createRes.Data,
                    "ThemKhachHang",
                    $"Thêm khách hàng {hoTen}.",
                    duLieuMoi: $"HoTen={hoTen}; SoDienThoai={entity.SoDienThoai}; SoGiayTo={entity.SoGiayTo}; GioiTinh={entity.GioiTinh}; QuocTich={entity.QuocTich}; DiaChi={entity.DiaChi}; TrangThai={entity.TrangThai}",
                    cancellationToken: cancellationToken);
            }
            return createRes;
        }

        var existing = await _khachHangs.GetItemKhachHangAsync(model.KhachHangId.Value, cancellationToken: cancellationToken);
        if (existing is null)
        {
            return Result<Guid>.Fail(404, "Không tìm thấy khách hàng cần cập nhật.");
        }

        var updateRes = await _khachHangs.UpdateItemKhachHangAsync(entity, cancellationToken: cancellationToken);
        if (updateRes.Success)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "KhachHang",
                model.KhachHangId.Value,
                "SuaKhachHang",
                $"Cập nhật khách hàng {hoTen}.",
                duLieuCu: $"HoTen={existing.HoTen}; SoDienThoai={existing.SoDienThoai}; SoGiayTo={existing.SoGiayTo}; GioiTinh={existing.GioiTinh}; QuocTich={existing.QuocTich}; DiaChi={existing.DiaChi}; TrangThai={existing.TrangThai}",
                duLieuMoi: $"HoTen={hoTen}; SoDienThoai={entity.SoDienThoai}; SoGiayTo={entity.SoGiayTo}; GioiTinh={entity.GioiTinh}; QuocTich={entity.QuocTich}; DiaChi={entity.DiaChi}; TrangThai={entity.TrangThai}",
                cancellationToken: cancellationToken);
        }
        return updateRes.Success
            ? Result<Guid>.Ok(model.KhachHangId.Value, updateRes.Message)
            : Result<Guid>.Fail(updateRes.Code, updateRes.Message ?? "Không thể cập nhật thông tin khách hàng.", updateRes.Errors);
    }

    public async Task<Result> DeleteAsync(
        string currentUser,
        Guid khachHangId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền xóa khách hàng.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        if (!Roles.IsSupervisorOrAdmin(roles))
        {
            return Result.Fail(403, "Chỉ Admin hoặc Trưởng bộ phận mới được phép xóa hồ sơ khách hàng.");
        }

        if (khachHangId == Guid.Empty)
        {
            return Result.Fail(400, "Mã khách hàng không hợp lệ.");
        }

        var existing = await _khachHangs.GetItemKhachHangAsync(khachHangId, cancellationToken: cancellationToken);
        if (existing is null)
        {
            return Result.Fail(404, "Không tìm thấy khách hàng cần xóa.");
        }

        var deleteRes = await _khachHangs.DeleteItemKhachHangAsync(khachHangId, cancellationToken: cancellationToken);
        if (deleteRes.Success)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "KhachHang",
                khachHangId,
                "XoaKhachHang",
                $"Xóa khách hàng {existing.HoTen}.",
                duLieuCu: $"HoTen={existing.HoTen}; SoDienThoai={existing.SoDienThoai}; SoGiayTo={existing.SoGiayTo}; GioiTinh={existing.GioiTinh}; QuocTich={existing.QuocTich}; DiaChi={existing.DiaChi}; TrangThai={existing.TrangThai}",
                cancellationToken: cancellationToken);
        }
        return deleteRes;
    }

    public async Task<Result<CccdImageResult>> GetAnhCccdAsync(
        string currentUser,
        Guid khachHangId,
        bool matTruoc,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<CccdImageResult>.Fail(403, "Bạn không có quyền xem ảnh giấy tờ khách hàng.");
        }

        if (khachHangId == Guid.Empty)
        {
            return Result<CccdImageResult>.Fail(400, "Mã khách hàng không hợp lệ.");
        }

        var item = await _khachHangs.GetItemKhachHangAsync(khachHangId, cancellationToken: cancellationToken);
        if (item is null)
        {
            return Result<CccdImageResult>.Fail(404, "Không tìm thấy khách hàng.");
        }

        var bytes = matTruoc ? item.CccdMatTruoc : item.CccdMatSau;
        if (bytes is null || bytes.Length == 0)
        {
            return Result<CccdImageResult>.Fail(404, "Khách hàng chưa có ảnh giấy tờ mặt này.");
        }

        return Result<CccdImageResult>.Ok(new CccdImageResult(bytes, DetectImageMimeType(bytes)));
    }

    private static string DetectImageMimeType(byte[] bytes)
    {
        if (bytes.Length >= 8
            && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
        {
            return "image/png";
        }

        if (bytes.Length >= 12
            && bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46
            && bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50)
        {
            return "image/webp";
        }

        return "image/jpeg";
    }
}
