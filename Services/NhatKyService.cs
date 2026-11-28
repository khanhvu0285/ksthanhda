using System.Data.Common;
using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.NhatKys;

namespace Hotel.Services;

public sealed class NhatKyService : INhatKyService
{
    private readonly INhatKyHoatDongRepository _nhatKys;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;

    public NhatKyService(
        INhatKyHoatDongRepository nhatKys,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver)
    {
        _nhatKys = nhatKys;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
    }

    public async Task<Result<NhatKyIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? tuNgay,
        DateTime? denNgay,
        string? tenBang,
        string? nguoiThucHien,
        string? tuKhoa,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<NhatKyIndexViewModel>.Fail(403, "Bạn không có quyền xem nhật ký hoạt động.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        if (!roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase))
        {
            return Result<NhatKyIndexViewModel>.Fail(403, "Chỉ Quản trị viên (Admin) mới được phép xem toàn bộ nhật ký hoạt động.");
        }

        var items = await _nhatKys.GetListNhatKyHoatDongAsync(
            tuNgay,
            denNgay,
            tenBang,
            nguoiThucHien,
            tuKhoa,
            cancellationToken: cancellationToken);

        return Result<NhatKyIndexViewModel>.Ok(new NhatKyIndexViewModel
        {
            Items = items,
            TuNgay = tuNgay,
            DenNgay = denNgay,
            TenBang = tenBang?.Trim(),
            NguoiThucHien = nguoiThucHien?.Trim(),
            TuKhoa = tuKhoa?.Trim()
        });
    }

    public async Task GhiAsync(
        string currentUser,
        string tenBang,
        Guid? banGhiId,
        string hanhDong,
        string noiDung,
        string? duLieuCu = null,
        string? duLieuMoi = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        await _nhatKys.CreateItemNhatKyHoatDongAsync(
            new NhatKyHoatDong
            {
                TenBang = tenBang,
                BanGhiId = banGhiId,
                HanhDong = hanhDong,
                NoiDung = noiDung,
                DuLieuCu = duLieuCu,
                DuLieuMoi = duLieuMoi,
                CurrentUser = currentUser
            },
            transaction,
            connection,
            cancellationToken);
    }
}
