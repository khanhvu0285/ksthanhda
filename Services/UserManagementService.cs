using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Dtos.Users;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.AdminUsers;
using Microsoft.AspNetCore.Identity;

namespace Hotel.Services;

public sealed class UserManagementService : IUserManagementService
{
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly IPasswordHasher<UserAccount> _passwordHasher;
    private readonly TransactionHelper _transactionHelper;
    private readonly ILogger<UserManagementService> _logger;

    public UserManagementService(
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        IPasswordHasher<UserAccount> passwordHasher,
        TransactionHelper transactionHelper,
        ILogger<UserManagementService> logger)
    {
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _passwordHasher = passwordHasher;
        _transactionHelper = transactionHelper;
        _logger = logger;
    }

    public async Task<Result<UserIndexViewModel>> GetUsersAsync(
        string currentUser,
        string? keyword,
        string? roleFilter,
        int? statusFilter,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageUsersAsync(currentUser, cancellationToken))
        {
            return Result<UserIndexViewModel>.Fail(403, "Bạn không có quyền truy cập quản lý nhân viên.");
        }

        var isActorAdmin = await IsAdminAsync(currentUser, cancellationToken);

        var safePageIndex = pageIndex < 1 ? 1 : pageIndex;
        var safePageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

        var accounts = await _userAccounts.GetListUserAccountAsync(cancellationToken: cancellationToken);
        var roles = await _userAccounts.GetListRoleAsync(cancellationToken: cancellationToken);

        var items = new List<UserListItemDto>(accounts.Count);
        foreach (var account in accounts)
        {
            if (string.IsNullOrWhiteSpace(account.UserName)) continue;

            var userRoles = await _userAccounts.GetListUserRoleAsync(account.UserName, cancellationToken: cancellationToken);
            var roleNames = string.Join(
                ", ",
                userRoles.Where(r => !string.IsNullOrWhiteSpace(r.RoleName)).Select(r => r.RoleName!));

            items.Add(new UserListItemDto
            {
                UserName = account.UserName,
                Status = account.Status ?? UserAccountStatuses.Disabled,
                LastLogin = account.LastLogin,
                AccessFailedCount = account.AccessFailedCount ?? 0,
                LockoutEnd = account.LockoutEnd,
                PasswordChangedAt = account.PasswordChangedAt,
                RoleNames = roleNames,
                HoTen = account.HoTen,
                SoDienThoai = account.SoDienThoai,
                Email = account.Email,
                SoGiayTo = account.SoGiayTo,
                NgaySinh = account.NgaySinh,
                GioiTinh = account.GioiTinh,
                DiaChi = account.DiaChi,
                GhiChu = account.GhiChu
            });
        }

        IEnumerable<UserListItemDto> beforeStatus = items;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            beforeStatus = beforeStatus.Where(u =>
                u.UserName.Contains(kw, StringComparison.OrdinalIgnoreCase)
                || (!string.IsNullOrWhiteSpace(u.HoTen) && u.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase))
                || (!string.IsNullOrWhiteSpace(u.SoDienThoai) && u.SoDienThoai.Contains(kw, StringComparison.OrdinalIgnoreCase))
                || (!string.IsNullOrWhiteSpace(u.Email) && u.Email.Contains(kw, StringComparison.OrdinalIgnoreCase))
                || (!string.IsNullOrWhiteSpace(u.SoGiayTo) && u.SoGiayTo.Contains(kw, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(roleFilter))
        {
            var rf = roleFilter.Trim();
            beforeStatus = beforeStatus.Where(u =>
                u.RoleNames.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .Any(r => string.Equals(r, rf, StringComparison.OrdinalIgnoreCase)));
        }

        var beforeStatusList = beforeStatus.ToList();
        var statusCounts = beforeStatusList
            .GroupBy(u => u.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        IEnumerable<UserListItemDto> filtered = beforeStatusList;
        if (statusFilter.HasValue)
        {
            filtered = filtered.Where(u => u.Status == statusFilter.Value);
        }

        var filteredList = filtered.ToList();
        var totalCount = filteredList.Count;
        var pagedItems = filteredList
            .Skip((safePageIndex - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();

        var activeRoles = roles
            .Where(r => (r.Status is null || r.Status == UserAccountStatuses.Active) && !string.IsNullOrWhiteSpace(r.RoleName))
            .OrderBy(r => Roles.GetSortOrder(r.RoleName))
            .ThenBy(r => r.RoleName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var roleOptions = activeRoles
            .Select(r => new SelectOptionItem(
                r.RoleName!,
                Roles.GetDisplayName(r.RoleName),
                string.Equals(r.RoleName, roleFilter, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var assignableRoles = isActorAdmin
            ? activeRoles
            : activeRoles
                .Where(r => !string.Equals(r.RoleName, Roles.Admin, StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(r.RoleName, Roles.IT, StringComparison.OrdinalIgnoreCase))
                .ToList();

        var createRoleOptions = assignableRoles
            .Select(r => new SelectOptionItem(
                r.RoleName!,
                Roles.GetDisplayName(r.RoleName),
                string.Equals(r.RoleName, Roles.Receptionist, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var editableRoleOptions = assignableRoles
            .Select(r => new SelectOptionItem(
                r.RoleName!,
                Roles.GetDisplayName(r.RoleName)))
            .ToList();

        var vm = new UserIndexViewModel
        {
            Items = pagedItems,
            Keyword = keyword,
            RoleFilter = roleFilter,
            StatusFilter = statusFilter,
            PageIndex = safePageIndex,
            PageSize = safePageSize,
            TotalCount = totalCount,
            TotalAllCount = beforeStatusList.Count,
            StatusCounts = statusCounts,
            RoleOptions = roleOptions,
            EditableRoleOptions = editableRoleOptions,
            CanManageAdminRoles = isActorAdmin,
            CreateForm = new UserCreateViewModel
            {
                RoleName = Roles.Receptionist,
                AvailableRoles = createRoleOptions
            }
        };

        return Result<UserIndexViewModel>.Ok(vm);
    }

    public async Task<Result> CreateUserAsync(
        string currentUser,
        UserCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageUsersAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Bạn không có quyền tạo tài khoản.");
        }

        if (model is null || string.IsNullOrWhiteSpace(model.UserName) || string.IsNullOrWhiteSpace(model.RoleName))
        {
            return Result.Fail(400, "Dữ liệu tài khoản không hợp lệ.");
        }

        var targetRole = model.RoleName.Trim();
        var isActorAdmin = await IsAdminAsync(currentUser, cancellationToken);
        if (!isActorAdmin
            && (string.Equals(targetRole, Roles.Admin, StringComparison.OrdinalIgnoreCase)
                || string.Equals(targetRole, Roles.IT, StringComparison.OrdinalIgnoreCase)))
        {
            return Result.Fail(403, "Chỉ Admin hoặc IT mới được phép khởi tạo tài khoản Admin / IT.");
        }

        if (model.NgaySinh.HasValue && model.NgaySinh.Value.Date > DateTime.Today)
        {
            return Result.Fail(400, "Ngày sinh không được lớn hơn ngày hiện tại.");
        }

        var userName = model.UserName.Trim();
        var existing = await _userAccounts.GetItemUserAccountAsync(userName, cancellationToken: cancellationToken);
        if (existing is not null)
        {
            return Result.Fail(409, $"Tên tài khoản '{userName}' đã tồn tại.");
        }

        var now = DateTime.UtcNow;
        var account = new UserAccount
        {
            UserName = userName,
            Status = UserAccountStatuses.Active,
            AccessFailedCount = 0,
            PasswordChangedAt = now,
            HoTen = NullIfBlank(model.HoTen),
            SoDienThoai = NullIfBlank(model.SoDienThoai),
            Email = NullIfBlank(model.Email),
            SoGiayTo = NullIfBlank(model.SoGiayTo),
            NgaySinh = model.NgaySinh?.Date,
            GioiTinh = model.GioiTinh is 0 or 1 or 2 ? model.GioiTinh : null,
            DiaChi = NullIfBlank(model.DiaChi),
            GhiChu = NullIfBlank(model.GhiChu),
            CurrentUser = currentUser
        };
        account.PasswordHash = _passwordHasher.HashPassword(account, AccountDefaults.InitialPassword);

        var userRole = new UserRole
        {
            UserRoleId = Guid.NewGuid(),
            UserName = userName,
            RoleName = model.RoleName.Trim(),
            CurrentUser = currentUser
        };

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var createAccountResult = await _userAccounts.CreateItemUserAccountAsync(
                account,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!createAccountResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return createAccountResult;
            }

            var createRoleResult = await _userAccounts.CreateItemUserRoleAsync(
                userRole,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!createRoleResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return createRoleResult;
            }

            await tx.CommitAsync(cancellationToken);
            return Result.Ok($"Đã khởi tạo tài khoản '{userName}' với mật khẩu mặc định {AccountDefaults.InitialPassword}.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error creating user {UserName} by {Actor}.", userName, currentUser);
            return Result.Fail(500, "Lỗi hệ thống khi tạo tài khoản.");
        }
    }

    public async Task<Result> UpdateUserAsync(
        string currentUser,
        UserEditViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageUsersAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Bạn không có quyền chỉnh sửa tài khoản.");
        }

        if (model is null || string.IsNullOrWhiteSpace(model.UserName) || string.IsNullOrWhiteSpace(model.RoleName))
        {
            return Result.Fail(400, "Dữ liệu cập nhật không hợp lệ.");
        }

        if (model.NgaySinh.HasValue && model.NgaySinh.Value.Date > DateTime.Today)
        {
            return Result.Fail(400, "Ngày sinh không được lớn hơn ngày hiện tại.");
        }

        var targetUserName = model.UserName.Trim();
        var targetRole = model.RoleName.Trim();
        var existing = await _userAccounts.GetItemUserAccountAsync(targetUserName, cancellationToken: cancellationToken);
        if (existing is null || string.IsNullOrWhiteSpace(existing.UserName))
        {
            return Result.Fail(404, "Không tìm thấy tài khoản.");
        }

        if (string.Equals(currentUser, targetUserName, StringComparison.OrdinalIgnoreCase)
            && model.Status != UserAccountStatuses.Active)
        {
            return Result.Fail(422, "Bạn không thể tự vô hiệu hóa tài khoản đang đăng nhập.");
        }

        var existingRoles = await _userAccounts.GetListUserRoleAsync(targetUserName, cancellationToken: cancellationToken);
        var wasAdmin = existingRoles.Any(r => string.Equals(r.RoleName, Roles.Admin, StringComparison.OrdinalIgnoreCase));
        var wasPrivileged = existingRoles.Any(r =>
            string.Equals(r.RoleName, Roles.Admin, StringComparison.OrdinalIgnoreCase)
            || string.Equals(r.RoleName, Roles.IT, StringComparison.OrdinalIgnoreCase));
        var targetIsPrivileged = string.Equals(targetRole, Roles.Admin, StringComparison.OrdinalIgnoreCase)
            || string.Equals(targetRole, Roles.IT, StringComparison.OrdinalIgnoreCase);
        var isActorAdmin = await IsAdminAsync(currentUser, cancellationToken);
        if (!isActorAdmin && (wasPrivileged || targetIsPrivileged))
        {
            return Result.Fail(403, "Chỉ Admin hoặc IT mới được phép phân quyền hoặc chỉnh sửa tài khoản Admin / IT.");
        }
        var willRemainActiveAdmin = model.Status == UserAccountStatuses.Active
            && string.Equals(targetRole, Roles.Admin, StringComparison.OrdinalIgnoreCase);

        if (wasAdmin && !willRemainActiveAdmin)
        {
            var otherActiveAdmins = await _userAccounts.CountActiveAdminsAsync(
                targetUserName,
                cancellationToken: cancellationToken);

            if (otherActiveAdmins == 0)
            {
                return Result.Fail(422, "Hệ thống phải còn ít nhất một tài khoản Admin đang hoạt động.");
            }
        }

        var newHoTen = NullIfBlank(model.HoTen);
        var newSdt = NullIfBlank(model.SoDienThoai);
        var newEmail = NullIfBlank(model.Email);
        var newSoGiayTo = NullIfBlank(model.SoGiayTo);
        var newNgaySinh = model.NgaySinh?.Date;
        int? newGioiTinh = model.GioiTinh is 0 or 1 or 2 ? model.GioiTinh : null;
        var newDiaChi = NullIfBlank(model.DiaChi);
        var newGhiChu = NullIfBlank(model.GhiChu);

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var updAccountResult = await _userAccounts.UpdateItemUserAccountAsync(
                new UserAccount
                {
                    UserName = existing.UserName,
                    Status = model.Status,
                    HoTen = newHoTen,
                    SoDienThoai = newSdt,
                    Email = newEmail,
                    SoGiayTo = newSoGiayTo,
                    NgaySinh = newNgaySinh,
                    GioiTinh = newGioiTinh,
                    DiaChi = newDiaChi,
                    GhiChu = newGhiChu,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!updAccountResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return updAccountResult;
            }

            // UpdateItemUserAccount dùng COALESCE nên các trường bị xóa trắng cần Patch về NULL.
            var fieldsToClear = new (string Column, bool ShouldClear)[]
            {
                ("HoTen", newHoTen is null && !string.IsNullOrEmpty(existing.HoTen)),
                ("SoDienThoai", newSdt is null && !string.IsNullOrEmpty(existing.SoDienThoai)),
                ("Email", newEmail is null && !string.IsNullOrEmpty(existing.Email)),
                ("SoGiayTo", newSoGiayTo is null && !string.IsNullOrEmpty(existing.SoGiayTo)),
                ("NgaySinh", !newNgaySinh.HasValue && existing.NgaySinh.HasValue),
                ("GioiTinh", !newGioiTinh.HasValue && existing.GioiTinh.HasValue),
                ("DiaChi", newDiaChi is null && !string.IsNullOrEmpty(existing.DiaChi)),
                ("GhiChu", newGhiChu is null && !string.IsNullOrEmpty(existing.GhiChu))
            };

            foreach (var (column, shouldClear) in fieldsToClear)
            {
                if (!shouldClear) continue;

                var clearRes = await _userAccounts.PatchItemUserAccountAsync(
                    existing.UserName,
                    column,
                    string.Empty,
                    currentUser,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!clearRes.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return clearRes;
                }
            }

            if (model.Status != existing.Status)
            {
                var patchStatusResult = await _userAccounts.PatchItemUserAccountAsync(
                    existing.UserName,
                    "Status",
                    model.Status.ToString(),
                    currentUser,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!patchStatusResult.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return patchStatusResult;
                }
            }

            var deleteRolesResult = await _userAccounts.DeleteRolesUserAccountAsync(
                existing.UserName,
                currentUser,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!deleteRolesResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return deleteRolesResult;
            }

            var createRoleResult = await _userAccounts.CreateItemUserRoleAsync(
                new UserRole
                {
                    UserRoleId = Guid.NewGuid(),
                    UserName = existing.UserName,
                    RoleName = targetRole,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!createRoleResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return createRoleResult;
            }

            await tx.CommitAsync(cancellationToken);
            return Result.Ok($"Đã cập nhật thông tin & phân quyền cho tài khoản '{existing.UserName}'.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error updating user {UserName} by {Actor}.", targetUserName, currentUser);
            return Result.Fail(500, "Lỗi hệ thống khi cập nhật tài khoản.");
        }
    }

    public async Task<Result> ResetPasswordAsync(
        string currentUser,
        ResetPasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageUsersAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Bạn không có quyền đặt lại mật khẩu.");
        }

        if (model is null || string.IsNullOrWhiteSpace(model.UserName))
        {
            return Result.Fail(400, "Thông tin đặt lại mật khẩu không hợp lệ.");
        }

        var account = await _userAccounts.GetItemUserAccountAsync(model.UserName, cancellationToken: cancellationToken);
        if (account is null || string.IsNullOrWhiteSpace(account.UserName))
        {
            return Result.Fail(404, "Không tìm thấy tài khoản.");
        }

        var isActorAdmin = await IsAdminAsync(currentUser, cancellationToken);
        if (!isActorAdmin)
        {
            var existingRoles = await _userAccounts.GetListUserRoleAsync(account.UserName, cancellationToken: cancellationToken);
            if (existingRoles.Any(r =>
                    string.Equals(r.RoleName, Roles.Admin, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(r.RoleName, Roles.IT, StringComparison.OrdinalIgnoreCase)))
            {
                return Result.Fail(403, "Chỉ Admin hoặc IT mới được phép đặt lại mật khẩu cho tài khoản Admin / IT.");
            }
        }

        var now = DateTime.UtcNow;
        var newHash = _passwordHasher.HashPassword(account, AccountDefaults.InitialPassword);

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var updateResult = await _userAccounts.UpdateItemUserAccountAsync(
                new UserAccount
                {
                    UserName = account.UserName,
                    PasswordHash = newHash,
                    PasswordChangedAt = now,
                    AccessFailedCount = 0,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!updateResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return updateResult;
            }

            if (account.LockoutEnd.HasValue)
            {
                var clearLockout = await _userAccounts.PatchItemUserAccountAsync(
                    account.UserName,
                    "LockoutEnd",
                    string.Empty,
                    currentUser,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!clearLockout.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return clearLockout;
                }
            }

            await tx.CommitAsync(cancellationToken);
            return Result.Ok($"Đã đặt lại mật khẩu tài khoản '{account.UserName}' về {AccountDefaults.InitialPassword}.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error resetting password for {UserName} by {Actor}.", model.UserName, currentUser);
            return Result.Fail(500, "Lỗi hệ thống khi đặt lại mật khẩu.");
        }
    }

    public async Task<Result> LockUserAsync(
        string currentUser,
        string userName,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageUsersAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Bạn không có quyền khóa tài khoản.");
        }

        if (string.IsNullOrWhiteSpace(userName))
        {
            return Result.Fail(400, "Tên tài khoản không hợp lệ.");
        }

        var targetUserName = userName.Trim();
        var account = await _userAccounts.GetItemUserAccountAsync(targetUserName, cancellationToken: cancellationToken);
        if (account is null || string.IsNullOrWhiteSpace(account.UserName))
        {
            return Result.Fail(404, "Không tìm thấy tài khoản.");
        }

        if (string.Equals(currentUser, targetUserName, StringComparison.OrdinalIgnoreCase))
        {
            return Result.Fail(422, "Bạn không thể tự khóa tài khoản đang đăng nhập.");
        }

        var existingRoles = await _userAccounts.GetListUserRoleAsync(targetUserName, cancellationToken: cancellationToken);
        var isTargetAdmin = existingRoles.Any(r => string.Equals(r.RoleName, Roles.Admin, StringComparison.OrdinalIgnoreCase));
        var isTargetPrivileged = isTargetAdmin || existingRoles.Any(r => string.Equals(r.RoleName, Roles.IT, StringComparison.OrdinalIgnoreCase));
        if (isTargetPrivileged)
        {
            if (!await IsAdminAsync(currentUser, cancellationToken))
            {
                return Result.Fail(403, "Chỉ Admin hoặc IT mới được phép khóa tài khoản Admin / IT.");
            }

            if (isTargetAdmin)
            {
                var otherActiveAdmins = await _userAccounts.CountActiveAdminsAsync(targetUserName, cancellationToken: cancellationToken);
                if (otherActiveAdmins == 0)
                {
                    return Result.Fail(422, "Hệ thống phải còn ít nhất một tài khoản Admin đang hoạt động.");
                }
            }
        }

        var patchResult = await _userAccounts.PatchItemUserAccountAsync(
            account.UserName,
            "Status",
            UserAccountStatuses.Disabled.ToString(),
            currentUser,
            cancellationToken: cancellationToken);

        return patchResult.Success
            ? Result.Ok($"Đã khóa tài khoản '{account.UserName}'.")
            : patchResult;
    }

    public async Task<Result> UnlockUserAsync(
        string currentUser,
        string userName,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageUsersAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Bạn không có quyền mở khóa tài khoản.");
        }

        var account = await _userAccounts.GetItemUserAccountAsync(userName, cancellationToken: cancellationToken);
        if (account is null || string.IsNullOrWhiteSpace(account.UserName))
        {
            return Result.Fail(404, "Không tìm thấy tài khoản.");
        }

        if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            var existingRoles = await _userAccounts.GetListUserRoleAsync(account.UserName, cancellationToken: cancellationToken);
            if (existingRoles.Any(r =>
                    string.Equals(r.RoleName, Roles.Admin, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(r.RoleName, Roles.IT, StringComparison.OrdinalIgnoreCase)))
            {
                return Result.Fail(403, "Chỉ Admin hoặc IT mới được phép mở khóa tài khoản Admin / IT.");
            }
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var patchStatusResult = await _userAccounts.PatchItemUserAccountAsync(
                account.UserName,
                "Status",
                UserAccountStatuses.Active.ToString(),
                currentUser,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!patchStatusResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return patchStatusResult;
            }

            var updateResult = await _userAccounts.UpdateItemUserAccountAsync(
                new UserAccount
                {
                    UserName = account.UserName,
                    AccessFailedCount = 0,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!updateResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return updateResult;
            }

            if (account.LockoutEnd.HasValue)
            {
                var clearLockout = await _userAccounts.PatchItemUserAccountAsync(
                    account.UserName,
                    "LockoutEnd",
                    string.Empty,
                    currentUser,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!clearLockout.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return clearLockout;
                }
            }

            await tx.CommitAsync(cancellationToken);
            return Result.Ok($"Đã mở khóa tài khoản '{account.UserName}' thành công.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error unlocking user {UserName} by {Actor}.", userName, currentUser);
            return Result.Fail(500, "Lỗi hệ thống khi mở khóa tài khoản.");
        }
    }

    private async Task<bool> CanManageUsersAsync(string currentUser, CancellationToken cancellationToken)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope is not (DataScope.All or DataScope.UserManagementOnly)) return false;

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        return Roles.HasAny(roles, Roles.Admin, Roles.IT, Roles.UserCreator);
    }

    private async Task<bool> IsAdminAsync(string currentUser, CancellationToken cancellationToken)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All) return false;

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        return Roles.IsAdminOrIT(roles);
    }

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
