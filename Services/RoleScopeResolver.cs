using Hotel.Data.Repositories;

namespace Hotel.Services;

public enum DataScope
{
    None = 0,
    HousekeepingOnly = 1,
    All = 2,
    UserManagementOnly = 3
}

public sealed class CurrentUserRoleCache
{
    private readonly Dictionary<string, IReadOnlyList<string>> _cache = new(StringComparer.OrdinalIgnoreCase);

    public async Task<IReadOnlyList<string>> GetAsync(
        string userName,
        IUserAccountRepository userAccounts,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return [];

        var key = userName.Trim();
        if (_cache.TryGetValue(key, out var cached))
            return cached;

        var userRoles = await userAccounts.GetListUserRoleAsync(key, cancellationToken: cancellationToken);
        var roles = userRoles
            .Where(r => !string.IsNullOrWhiteSpace(r.RoleName))
            .Select(r => r.RoleName!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        _cache[key] = roles;
        return roles;
    }
}

public sealed class RoleScopeResolver
{
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _cache;

    public RoleScopeResolver(IUserAccountRepository userAccounts, CurrentUserRoleCache cache)
    {
        _userAccounts = userAccounts;
        _cache = cache;
    }

    public async Task<DataScope> ResolveAsync(string userName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return DataScope.None;

        var roles = await _cache.GetAsync(userName, _userAccounts, cancellationToken);

        if (roles.Contains(Hotel.Common.Roles.Admin, StringComparer.OrdinalIgnoreCase)
            || roles.Contains(Hotel.Common.Roles.IT, StringComparer.OrdinalIgnoreCase))
            return DataScope.All;

        if (roles.Contains(Hotel.Common.Roles.DepartmentHead, StringComparer.OrdinalIgnoreCase))
            return DataScope.All;

        if (roles.Contains(Hotel.Common.Roles.Receptionist, StringComparer.OrdinalIgnoreCase))
            return DataScope.All;

        if (roles.Contains(Hotel.Common.Roles.Housekeeping, StringComparer.OrdinalIgnoreCase))
            return DataScope.HousekeepingOnly;

        if (roles.Contains(Hotel.Common.Roles.UserCreator, StringComparer.OrdinalIgnoreCase))
            return DataScope.UserManagementOnly;

        return DataScope.None;
    }
}
