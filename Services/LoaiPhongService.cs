using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.LoaiPhongs;

namespace Hotel.Services;

public sealed class LoaiPhongService : ILoaiPhongService
{
    private readonly ILoaiPhongRepository _loaiPhongs;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly INhatKyService _nhatKy;

    public LoaiPhongService(
        ILoaiPhongRepository loaiPhongs,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        INhatKyService nhatKy)
    {
        _loaiPhongs = loaiPhongs;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _nhatKy = nhatKy;
    }

    public async Task<Result<LoaiPhongIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<LoaiPhongIndexViewModel>.Fail(403, "Bạn không có quyền xem danh mục loại phòng.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);

        var items = await _loaiPhongs.GetListLoaiPhongAsync(
            tuKhoa?.Trim(),
            trangThaiFilter,
            cancellationToken: cancellationToken);

        var allForCounts = trangThaiFilter.HasValue
            ? await _loaiPhongs.GetListLoaiPhongAsync(tuKhoa?.Trim(), null, cancellationToken: cancellationToken)
            : items;
        var statusCounts = allForCounts
            .GroupBy(x => x.TrangThai ?? 1)
            .ToDictionary(g => g.Key, g => g.Count());

        var vm = new LoaiPhongIndexViewModel
        {
            Items = items,
            TuKhoa = tuKhoa?.Trim(),
            TrangThaiFilter = trangThaiFilter,
            CoQuyenQuanTri = isAdmin,
            CreateForm = new LoaiPhongSaveViewModel(),
            TotalAllCount = allForCounts.Count,
            StatusCounts = statusCounts
        };

        return Result<LoaiPhongIndexViewModel>.Ok(vm);
    }

    public async Task<Result<Guid>> SaveAsync(
        string currentUser,
        LoaiPhongSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            return Result<Guid>.Fail(403, "Chỉ Quản trị viên (Admin) mới được phép thêm hoặc sửa loại phòng.");
        }

        var ten = model.TenLoaiPhong?.Trim();
        if (string.IsNullOrWhiteSpace(ten))
        {
            return Result<Guid>.Fail(400, "Vui lòng nhập tên loại phòng.");
        }

        var trangThai = Enum.IsDefined(typeof(TrangThaiLoaiPhongEnum), model.TrangThai)
            ? model.TrangThai
            : (int)TrangThaiLoaiPhongEnum.HoatDong;

        var entity = new LoaiPhong
        {
            LoaiPhongId = model.LoaiPhongId,
            TenLoaiPhong = ten,
            GiaGio = model.GiaGio,
            GiaQuaDem = model.GiaQuaDem,
            GiaNgay = model.GiaNgay,
            GiaPhuThuQuaGio = model.GiaPhuThuQuaGio,
            Gia1Phan3QuaDem = model.Gia1Phan3QuaDem,
            Gia1Phan2QuaDem = model.Gia1Phan2QuaDem,
            SoKhachToiDa = model.SoKhachToiDa,
            MoTa = model.MoTa?.Trim(),
            TrangThai = trangThai,
            CurrentUser = currentUser
        };

        if (model.LoaiPhongId is null || model.LoaiPhongId == Guid.Empty)
        {
            var createRes = await _loaiPhongs.CreateItemLoaiPhongAsync(entity, cancellationToken: cancellationToken);
            if (createRes.Success)
            {
                await _nhatKy.GhiAsync(
                    currentUser,
                    "LoaiPhong",
                    createRes.Data,
                    "ThemLoaiPhong",
                    $"Thêm loại phòng {ten}: Giờ {model.GiaGio:#,##0}đ, Qua đêm {model.GiaQuaDem:#,##0}đ, Ngày {model.GiaNgay:#,##0}đ, Phụ thu quá giờ {model.GiaPhuThuQuaGio:#,##0}đ, 1/3 qua đêm {model.Gia1Phan3QuaDem:#,##0}đ, 1/2 qua đêm {model.Gia1Phan2QuaDem:#,##0}đ.",
                    duLieuMoi: $"TenLoaiPhong={ten}; GiaGio={model.GiaGio:0}; GiaQuaDem={model.GiaQuaDem:0}; GiaNgay={model.GiaNgay:0}; GiaPhuThuQuaGio={model.GiaPhuThuQuaGio:0}; Gia1Phan3QuaDem={model.Gia1Phan3QuaDem:0}; Gia1Phan2QuaDem={model.Gia1Phan2QuaDem:0}; SoKhachToiDa={model.SoKhachToiDa}; TrangThai={trangThai}",
                    cancellationToken: cancellationToken);
            }
            return createRes;
        }

        var existing = await _loaiPhongs.GetItemLoaiPhongAsync(model.LoaiPhongId.Value, cancellationToken: cancellationToken);
        if (existing is null)
        {
            return Result<Guid>.Fail(404, "Không tìm thấy loại phòng cần cập nhật.");
        }

        var updateRes = await _loaiPhongs.UpdateItemLoaiPhongAsync(entity, cancellationToken: cancellationToken);
        if (updateRes.Success)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "LoaiPhong",
                model.LoaiPhongId.Value,
                "SuaLoaiPhong",
                $"Cập nhật loại phòng {ten}: Giờ {model.GiaGio:#,##0}đ, Qua đêm {model.GiaQuaDem:#,##0}đ, Ngày {model.GiaNgay:#,##0}đ, Phụ thu quá giờ {model.GiaPhuThuQuaGio:#,##0}đ, 1/3 qua đêm {model.Gia1Phan3QuaDem:#,##0}đ, 1/2 qua đêm {model.Gia1Phan2QuaDem:#,##0}đ.",
                duLieuCu: $"TenLoaiPhong={existing.TenLoaiPhong}; GiaGio={existing.GiaGio ?? 0m:0}; GiaQuaDem={existing.GiaQuaDem ?? 0m:0}; GiaNgay={existing.GiaNgay ?? 0m:0}; GiaPhuThuQuaGio={existing.GiaPhuThuQuaGio ?? 0m:0}; Gia1Phan3QuaDem={existing.Gia1Phan3QuaDem ?? 0m:0}; Gia1Phan2QuaDem={existing.Gia1Phan2QuaDem ?? 0m:0}; SoKhachToiDa={existing.SoKhachToiDa}; TrangThai={existing.TrangThai}",
                duLieuMoi: $"TenLoaiPhong={ten}; GiaGio={model.GiaGio:0}; GiaQuaDem={model.GiaQuaDem:0}; GiaNgay={model.GiaNgay:0}; GiaPhuThuQuaGio={model.GiaPhuThuQuaGio:0}; Gia1Phan3QuaDem={model.Gia1Phan3QuaDem:0}; Gia1Phan2QuaDem={model.Gia1Phan2QuaDem:0}; SoKhachToiDa={model.SoKhachToiDa}; TrangThai={trangThai}",
                cancellationToken: cancellationToken);
        }
        return updateRes.Success
            ? Result<Guid>.Ok(model.LoaiPhongId.Value, updateRes.Message)
            : Result<Guid>.Fail(updateRes.Code, updateRes.Message ?? "Không thể cập nhật loại phòng.", updateRes.Errors);
    }

    public async Task<Result> DeleteAsync(
        string currentUser,
        Guid loaiPhongId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Chỉ Quản trị viên (Admin) mới được phép xóa loại phòng.");
        }

        if (loaiPhongId == Guid.Empty)
        {
            return Result.Fail(400, "Mã loại phòng không hợp lệ.");
        }

        var existing = await _loaiPhongs.GetItemLoaiPhongAsync(loaiPhongId, cancellationToken: cancellationToken);
        if (existing is null)
        {
            return Result.Fail(404, "Không tìm thấy loại phòng cần xóa.");
        }

        var deleteRes = await _loaiPhongs.DeleteItemLoaiPhongAsync(loaiPhongId, cancellationToken: cancellationToken);
        if (deleteRes.Success)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "LoaiPhong",
                loaiPhongId,
                "XoaLoaiPhong",
                $"Xóa loại phòng {existing.TenLoaiPhong}.",
                duLieuCu: $"TenLoaiPhong={existing.TenLoaiPhong}; GiaGio={existing.GiaGio ?? 0m:0}; GiaQuaDem={existing.GiaQuaDem ?? 0m:0}; GiaNgay={existing.GiaNgay ?? 0m:0}; GiaPhuThuQuaGio={existing.GiaPhuThuQuaGio ?? 0m:0}; TrangThai={existing.TrangThai}",
                cancellationToken: cancellationToken);
        }
        return deleteRes;
    }

    private async Task<bool> IsAdminAsync(string currentUser, CancellationToken cancellationToken)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All) return false;

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        return Roles.IsSupervisorOrAdmin(roles);
    }
}
