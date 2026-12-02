using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Models.ViewModels.HuongDans;

namespace Hotel.Services;

public sealed class HuongDanService : IHuongDanService
{
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;

    public HuongDanService(
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver)
    {
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
    }

    public async Task<Result<HuongDanIndexViewModel>> GetGuideViewModelAsync(
        string currentUser,
        string? roleFilter = null,
        string? section = null,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope == DataScope.None)
        {
            return Result<HuongDanIndexViewModel>.Fail(403, "Tài khoản chưa được cấp vai trò hợp lệ.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase)
            || roles.Contains(Roles.IT, StringComparer.OrdinalIgnoreCase);
        var isDepartmentHead = roles.Contains(Roles.DepartmentHead, StringComparer.OrdinalIgnoreCase);
        var isReceptionist = roles.Contains(Roles.Receptionist, StringComparer.OrdinalIgnoreCase);
        var isHousekeeping = roles.Contains(Roles.Housekeeping, StringComparer.OrdinalIgnoreCase);
        var isUserCreator = roles.Contains(Roles.UserCreator, StringComparer.OrdinalIgnoreCase);

        var normalizedFilter = roleFilter?.Trim().ToLowerInvariant();
        if (normalizedFilter is not ("all" or "letan" or "buongphong" or "admin"))
        {
            normalizedFilter = (isAdmin || isDepartmentHead)
                ? "all"
                : isReceptionist
                    ? "letan"
                    : isHousekeeping
                        ? "buongphong"
                        : "all";
        }

        var vm = new HuongDanIndexViewModel
        {
            UserName = currentUser,
            UserRoles = roles,
            IsAdmin = isAdmin,
            IsDepartmentHead = isDepartmentHead,
            IsReceptionist = isReceptionist,
            IsHousekeeping = isHousekeeping,
            IsUserCreator = isUserCreator,
            DefaultRoleFilter = normalizedFilter,
            ActiveSection = section?.Trim() ?? string.Empty
        };

        return Result<HuongDanIndexViewModel>.Ok(vm);
    }
}
