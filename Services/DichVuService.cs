using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.DichVus;

namespace Hotel.Services;

public sealed class DichVuService : IDichVuService
{
    private readonly IDichVuRepository _dichVus;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly INhatKyService _nhatKy;

    public DichVuService(
        IDichVuRepository dichVus,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        INhatKyService nhatKy)
    {
        _dichVus = dichVus;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _nhatKy = nhatKy;
    }

    public async Task<Result<DichVuIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? nhomDichVuFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<DichVuIndexViewModel>.Fail(403, "Bạn không có quyền xem danh mục dịch vụ.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);

        var items = await _dichVus.GetListDichVuAsync(
            tuKhoa?.Trim(),
            nhomDichVuFilter,
            trangThaiFilter,
            cancellationToken: cancellationToken);

        var allForStatus = trangThaiFilter.HasValue
            ? await _dichVus.GetListDichVuAsync(tuKhoa?.Trim(), nhomDichVuFilter, null, cancellationToken: cancellationToken)
            : items;
        var statusCounts = allForStatus
            .GroupBy(x => x.TrangThai ?? 1)
            .ToDictionary(g => g.Key, g => g.Count());

        var allForGroup = nhomDichVuFilter.HasValue
            ? await _dichVus.GetListDichVuAsync(tuKhoa?.Trim(), null, trangThaiFilter, cancellationToken: cancellationToken)
            : items;
        var groupCounts = allForGroup
            .GroupBy(x => x.NhomDichVu ?? 1)
            .ToDictionary(g => g.Key, g => g.Count());

        var vm = new DichVuIndexViewModel
        {
            Items = items,
            TuKhoa = tuKhoa?.Trim(),
            NhomDichVuFilter = nhomDichVuFilter,
            TrangThaiFilter = trangThaiFilter,
            CoQuyenQuanTri = isAdmin,
            CreateForm = new DichVuSaveViewModel(),
            TotalAllCount = allForGroup.Count,
            StatusCounts = statusCounts,
            GroupCounts = groupCounts
        };

        return Result<DichVuIndexViewModel>.Ok(vm);
    }

    public async Task<Result<Guid>> SaveAsync(
        string currentUser,
        DichVuSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            return Result<Guid>.Fail(403, "Chỉ Quản trị viên (Admin) mới được phép thêm hoặc sửa dịch vụ.");
        }

        var ten = model.TenDichVu?.Trim();
        if (string.IsNullOrWhiteSpace(ten))
        {
            return Result<Guid>.Fail(400, "Vui lòng nhập tên dịch vụ.");
        }

        var nhom = Enum.IsDefined(typeof(NhomDichVuEnum), model.NhomDichVu)
            ? model.NhomDichVu
            : (int)NhomDichVuEnum.DoUongAnNhe;

        var trangThai = Enum.IsDefined(typeof(TrangThaiLoaiPhongEnum), model.TrangThai)
            ? model.TrangThai
            : (int)TrangThaiLoaiPhongEnum.HoatDong;

        var entity = new DichVu
        {
            DichVuId = model.DichVuId,
            TenDichVu = ten,
            DonViTinh = model.DonViTinh?.Trim(),
            DonGia = model.DonGia,
            NhomDichVu = nhom,
            TrangThai = trangThai,
            CurrentUser = currentUser
        };

        if (model.DichVuId is null || model.DichVuId == Guid.Empty)
        {
            var createRes = await _dichVus.CreateItemDichVuAsync(entity, cancellationToken: cancellationToken);
            if (createRes.Success)
            {
                await _nhatKy.GhiAsync(
                    currentUser,
                    "DichVu",
                    createRes.Data,
                    "ThemDichVu",
                    $"Thêm dịch vụ {ten}: đơn giá {model.DonGia:#,##0}đ/{model.DonViTinh ?? "lần"}.",
                    duLieuMoi: $"TenDichVu={ten}; DonViTinh={model.DonViTinh}; DonGia={model.DonGia:0}; NhomDichVu={nhom}; TrangThai={trangThai}",
                    cancellationToken: cancellationToken);
            }
            return createRes;
        }

        var existing = await _dichVus.GetItemDichVuAsync(model.DichVuId.Value, cancellationToken: cancellationToken);
        if (existing is null)
        {
            return Result<Guid>.Fail(404, "Không tìm thấy dịch vụ cần cập nhật.");
        }

        var updateRes = await _dichVus.UpdateItemDichVuAsync(entity, cancellationToken: cancellationToken);
        if (updateRes.Success)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "DichVu",
                model.DichVuId.Value,
                "SuaDichVu",
                $"Cập nhật dịch vụ {ten}: đơn giá {model.DonGia:#,##0}đ/{model.DonViTinh ?? "lần"}.",
                duLieuCu: $"TenDichVu={existing.TenDichVu}; DonViTinh={existing.DonViTinh}; DonGia={existing.DonGia ?? 0m:0}; NhomDichVu={existing.NhomDichVu}; TrangThai={existing.TrangThai}",
                duLieuMoi: $"TenDichVu={ten}; DonViTinh={model.DonViTinh}; DonGia={model.DonGia:0}; NhomDichVu={nhom}; TrangThai={trangThai}",
                cancellationToken: cancellationToken);
        }
        return updateRes.Success
            ? Result<Guid>.Ok(model.DichVuId.Value, updateRes.Message)
            : Result<Guid>.Fail(updateRes.Code, updateRes.Message ?? "Không thể cập nhật dịch vụ.", updateRes.Errors);
    }

    public async Task<Result> DeleteAsync(
        string currentUser,
        Guid dichVuId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Chỉ Quản trị viên (Admin) mới được phép xóa dịch vụ.");
        }

        if (dichVuId == Guid.Empty)
        {
            return Result.Fail(400, "Mã dịch vụ không hợp lệ.");
        }

        var existing = await _dichVus.GetItemDichVuAsync(dichVuId, cancellationToken: cancellationToken);
        if (existing is null)
        {
            return Result.Fail(404, "Không tìm thấy dịch vụ cần xóa.");
        }

        var deleteRes = await _dichVus.DeleteItemDichVuAsync(dichVuId, cancellationToken: cancellationToken);
        if (deleteRes.Success)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "DichVu",
                dichVuId,
                "XoaDichVu",
                $"Xóa dịch vụ {existing.TenDichVu}.",
                duLieuCu: $"TenDichVu={existing.TenDichVu}; DonViTinh={existing.DonViTinh}; DonGia={existing.DonGia ?? 0m:0}; NhomDichVu={existing.NhomDichVu}; TrangThai={existing.TrangThai}",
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
