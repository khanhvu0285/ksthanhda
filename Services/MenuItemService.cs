using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.MenuItems;
using Microsoft.Extensions.Caching.Memory;

namespace Hotel.Services;

public sealed class MenuItemService : IMenuItemService
{
    private const string CacheVersionKey = "MenuItemService:CacheVersion";

    private static readonly IReadOnlyList<MenuIconPreset> DefaultIconPresets =
    [
        new("dashboard", "Tổng quan", "M4 5.5h7v6H4zM13 5.5h7v3h-7zM13 11.5h7v7h-7zM4 14.5h7v4H4z"),
        new("bed", "Phòng / Giường", "M4 20V6.5A1.5 1.5 0 0 1 5.5 5H12v15M12 9h6.5A1.5 1.5 0 0 1 20 10.5V20M3 20h18M7.5 9H9M7.5 13H9M15 13h1.5M15 16.5h1.5"),
        new("tag", "Loại phòng / Giá", "M11 4H5a1 1 0 0 0-1 1v6l9 9a2 2 0 0 0 2.8 0l5.2-5.2a2 2 0 0 0 0-2.8zM7.5 8.5h.01"),
        new("bell", "Dịch vụ", "M3 17h18M5 17a7 7 0 0 1 14 0M12 6V4M10.5 4h3M5 20h14"),
        new("guest", "Khách hàng", "M4 5.5h16a1 1 0 0 1 1 1v11a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1v-11a1 1 0 0 1 1-1ZM9 8.5a1.8 1.8 0 1 0 0 3.6a1.8 1.8 0 1 0 0-3.6ZM6.5 15.5a3 3 0 0 1 5 0M15 9h4M15 13h4"),
        new("calendar", "Đặt phòng / Lịch", "M4 6.5h16a1 1 0 0 1 1 1V19a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1V7.5a1 1 0 0 1 1-1ZM8 4v4M16 4v4M7.5 13l2.5 2.5L16 10"),
        new("key", "Lưu trú / Chìa khóa", "M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4"),
        new("receipt", "Phiếu / Biên lai", "M6 3h12a1 1 0 0 1 1 1v17l-3-2-2 2-2-2-2 2-2-2-3 2V4a1 1 0 0 1 1-1ZM9 8h6M9 12h6M9 16h3"),
        new("wallet", "Thu ngân / Ví", "M3 8.5a2 2 0 0 1 2-2h13a2 2 0 0 1 2 2V18a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2zM3 9h18M16 14h2"),
        new("warning", "Cảnh báo", "M12 4l9 16H3zM12 10v4M12 17h.01"),
        new("sparkles", "Vệ sinh", "M12 3l1.8 4.7L18.5 9.5l-4.7 1.8L12 16l-1.8-4.7L5.5 9.5l4.7-1.8zM19 15l.9 2.1L22 18l-2.1.9L19 21l-.9-2.1L16 18l2.1-.9z"),
        new("shield", "Phân quyền / Bảo mật", "M12 3l8 3v5.5c0 4.4-3.2 8.2-8 9.5-4.8-1.3-8-5.1-8-9.5V6zM9 12l2 2 4-4"),
        new("log", "Nhật ký", "M5 4h14a1 1 0 0 1 1 1v14a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V5a1 1 0 0 1 1-1ZM8 8h8M8 12h8M8 16h5"),
        new("chart", "Báo cáo", "M4 20V10M10 20V4M16 20v-7M22 20H2"),
        new("printer", "Máy in", "M7 9V4h10v5M7 18H5a1 1 0 0 1-1-1v-6a1 1 0 0 1 1-1h14a1 1 0 0 1 1 1v6a1 1 0 0 1-1 1h-2M7 14h10v6H7z"),
        new("template", "Biểu mẫu in", "M6 3h9l4 4v14H6zM15 3v4h4M9 11h6M9 15h6M9 19h4"),
        new("book", "Hướng dẫn", "M4 4.5A2.5 2.5 0 0 1 6.5 2H20v18H6.5A2.5 2.5 0 0 0 4 22zM4 19.5A2.5 2.5 0 0 1 6.5 17H20"),
        new("lock", "Mật khẩu", "M7 10V7a5 5 0 0 1 10 0v3M5 10h14a1 1 0 0 1 1 1v9a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1v-9a1 1 0 0 1 1-1ZM12 14v3"),
        new("settings", "Cấu hình / Quản trị", "M12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6Zm7.4-2.1a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09a1.65 1.65 0 0 0-1-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09a1.65 1.65 0 0 0 1.51-1 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9c.26.6.84 1 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1Z")
    ];

    private static readonly HashSet<string> PublicAuthenticatedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/",
        "/home",
        "/home/index",
        "/home/checkmenuurlpermission",
        "/home/privacy",
        "/home/terms",
        "/home/error",
        "/huongdan",
        "/account/login",
        "/account/logout",
        "/account/accessdenied",
        "/account/profile",
        "/account/changepassword",
        "/error"
    };

    private static readonly Dictionary<string, string> ActionPrefixAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/canhbao/baobatthuong"] = "/canhbao/vesinh",
        ["/canhbao/themdichvu"] = "/canhbao/vesinh",
        ["/phong/save"] = "/phong/quanly",
        ["/phong/delete"] = "/phong/quanly"
    };

    private static readonly HashSet<string> ProtectedAdminPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/menusetting",
        "/adminusers"
    };

    private static readonly HashSet<string> ProtectedITPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/menusetting/dev"
    };

    private static readonly HashSet<string> AdminOnlyMenuSettingPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/menusetting",
        "/menusetting/index",
        "/menusetting/editbasic"
    };

    private static readonly HashSet<string> ITOnlyMenuSettingPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/menusetting/dev",
        "/menusetting/create",
        "/menusetting/edit",
        "/menusetting/patchroles",
        "/menusetting/delete"
    };

    private readonly IMenuItemRepository _menuItems;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly TransactionHelper _transactionHelper;
    private readonly IMemoryCache _memoryCache;

    public MenuItemService(
        IMenuItemRepository menuItems,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        TransactionHelper transactionHelper,
        IMemoryCache memoryCache)
    {
        _menuItems = menuItems;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _transactionHelper = transactionHelper;
        _memoryCache = memoryCache;
    }

    public async Task<IReadOnlyList<SidebarMenuNodeViewModel>> GetSidebarTreeAsync(
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(currentUser))
        {
            return [];
        }

        var items = await GetCachedUserMenusAsync(currentUser, cancellationToken);
        return BuildMenuTree(items);
    }

    public async Task<Result<MenuSettingIndexViewModel>> GetSettingWorkspaceAsync(
        string currentUser,
        string? tuKhoa,
        int? groupFilter,
        bool forDevMode = false,
        CancellationToken cancellationToken = default)
    {
        if (forDevMode)
        {
            if (!await IsITAsync(currentUser, cancellationToken))
            {
                return Result<MenuSettingIndexViewModel>.Fail(403, "Chỉ IT mới được phép truy cập Dev Menu động.");
            }
        }
        else if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            return Result<MenuSettingIndexViewModel>.Fail(403, "Chỉ Admin mới được phép truy cập Cài đặt Menu động.");
        }

        var allItems = await _menuItems.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
        var roles = await _userAccounts.GetListRoleAsync(cancellationToken: cancellationToken);

        var visibleSource = forDevMode
            ? allItems
            : FilterOutDevMenusForAdmin(allItems);

        var parentGroups = visibleSource
            .Where(x => x.ParentMenuItemId is null && (x.ServiceLevel ?? 1) == 1)
            .OrderBy(x => x.DisplaySequence ?? short.MaxValue)
            .ThenBy(x => x.MenuItemName)
            .ToList();

        IEnumerable<MenuItem> filtered = visibleSource;
        if (groupFilter.HasValue)
        {
            filtered = filtered.Where(x =>
                x.ParentMenuItemId == groupFilter.Value
                || (x.ParentMenuItemId is null && x.ServiceType == groupFilter.Value));
        }

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var kw = tuKhoa.Trim();
            filtered = filtered.Where(x =>
                (!string.IsNullOrWhiteSpace(x.MenuItemName) && x.MenuItemName.Contains(kw, StringComparison.OrdinalIgnoreCase))
                || (!string.IsNullOrWhiteSpace(x.Url) && x.Url.Contains(kw, StringComparison.OrdinalIgnoreCase))
                || (!string.IsNullOrWhiteSpace(x.ControllerName) && x.ControllerName.Contains(kw, StringComparison.OrdinalIgnoreCase)));
        }

        var orderedItems = OrderHierarchyForTable(filtered.ToList());

        var activeRoles = roles
            .Where(r => (r.Status is null || r.Status == UserAccountStatuses.Active) && !string.IsNullOrWhiteSpace(r.RoleName))
            .OrderBy(r => Roles.GetSortOrder(r.RoleName))
            .ThenBy(r => r.RoleName, StringComparer.OrdinalIgnoreCase)
            .Select(r => new SelectOptionItem(r.RoleName!, Roles.GetDisplayName(r.RoleName)))
            .ToList();

        var nextSeq = allItems.Count == 0
            ? (short)10
            : (short)(allItems.Max(x => x.DisplaySequence ?? 0) + 1);

        var vm = new MenuSettingIndexViewModel
        {
            Items = orderedItems,
            ParentGroups = parentGroups,
            AvailableRoles = activeRoles,
            IconPresets = DefaultIconPresets,
            TuKhoa = tuKhoa?.Trim(),
            GroupFilter = groupFilter,
            TotalGroupCount = parentGroups.Count,
            TotalLeafCount = visibleSource.Count(x => x.ParentMenuItemId.HasValue || !string.IsNullOrWhiteSpace(x.Url)),
            CreateForm = new MenuItemSaveViewModel
            {
                DisplaySequence = nextSeq,
                ServiceLevel = 2,
                SelectedRoles = [Roles.Admin, Roles.IT]
            }
        };

        return Result<MenuSettingIndexViewModel>.Ok(vm);
    }

    public async Task<Result> SaveAsync(
        string currentUser,
        MenuItemSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await IsITAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Chỉ IT mới được phép thêm hoặc chỉnh sửa kỹ thuật menu động.");
        }

        if (model is null || string.IsNullOrWhiteSpace(model.MenuItemName))
        {
            return Result.Fail(400, "Vui lòng nhập tên menu.");
        }

        var normalizedUrl = NormalizeNullablePath(model.Url);
        var normalizedRoles = NormalizeRoles(model.SelectedRoles, model.UserRole, normalizedUrl);
        var iconSvg = ResolveSvgPath(model.Icon, model.SvgPath);

        var isCreate = model.MenuId is null || model.MenuId == Guid.Empty;
        if (isCreate)
        {
            return await CreateMenuAsync(currentUser, model, normalizedUrl, normalizedRoles, iconSvg, cancellationToken);
        }

        return await UpdateMenuAsync(currentUser, model, normalizedUrl, normalizedRoles, iconSvg, cancellationToken);
    }

    public async Task<Result> SaveBasicAsync(
        string currentUser,
        MenuItemBasicSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Chỉ Admin mới được phép chỉnh sửa menu.");
        }

        if (model is null || model.MenuId == Guid.Empty || string.IsNullOrWhiteSpace(model.MenuItemName))
        {
            return Result.Fail(400, "Thông tin cập nhật menu không hợp lệ.");
        }

        var allItems = await _menuItems.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
        var existing = allItems.FirstOrDefault(x => x.MenuId == model.MenuId);
        if (existing is null)
        {
            return Result.Fail(404, "Không tìm thấy menu cần cập nhật.");
        }

        if (IsDevOnlyMenuItem(existing, allItems))
        {
            return Result.Fail(403, "Menu Dev thuộc quyền quản lý của IT.");
        }

        var validation = ValidateMenuUpdate(
            allItems,
            existing,
            model.MenuItemName,
            model.ParentMenuItemId,
            null,
            out var parentId,
            out var level,
            out var serviceType);
        if (!validation.Success)
        {
            return validation;
        }

        var iconKey = NullIfBlank(model.Icon);
        string? iconSvg;
        if (iconKey is null)
        {
            iconKey = existing.Icon;
            iconSvg = existing.SvgPath;
        }
        else
        {
            var matchedPreset = DefaultIconPresets.FirstOrDefault(p =>
                string.Equals(p.Key, iconKey, StringComparison.OrdinalIgnoreCase));
            if (matchedPreset is null)
            {
                return Result.Fail(400, "Biểu tượng được chọn không hợp lệ.");
            }
            iconKey = matchedPreset.Key;
            iconSvg = matchedPreset.SvgPath;
        }

        var entity = new MenuItem
        {
            MenuId = model.MenuId,
            MenuItemName = model.MenuItemName.Trim(),
            Description = existing.Description,
            Url = existing.Url,
            ControllerName = existing.ControllerName,
            ActionName = existing.ActionName,
            DisplaySequence = model.DisplaySequence,
            ParentMenuItemId = parentId,
            SvgPath = iconSvg,
            Icon = iconKey,
            UserRole = existing.UserRole,
            ServiceType = serviceType,
            ServiceLevel = level,
            CurrentUser = currentUser
        };

        return await PersistUpdatedMenuAsync(existing, entity, currentUser, cancellationToken);
    }

    public async Task<Result> PatchRolesAsync(
        string currentUser,
        Guid menuId,
        IReadOnlyCollection<string>? selectedRoles,
        CancellationToken cancellationToken = default)
    {
        if (!await IsITAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Chỉ IT mới được phép phân quyền menu.");
        }

        if (menuId == Guid.Empty)
        {
            return Result.Fail(400, "Mã menu không hợp lệ.");
        }

        var existing = await _menuItems.GetItemMenuItemAsync(menuId, cancellationToken: cancellationToken);
        if (existing is null)
        {
            return Result.Fail(404, "Không tìm thấy menu cần phân quyền.");
        }

        var normalizedRoles = NormalizeRoles(selectedRoles, null, NormalizeNullablePath(existing.Url));
        var patchRes = await _menuItems.PatchItemMenuItemAsync(
            menuId,
            "UserRole",
            normalizedRoles,
            currentUser,
            cancellationToken: cancellationToken);

        if (patchRes.Success)
        {
            BumpCache();
        }

        return patchRes;
    }

    public async Task<Result> DeleteAsync(
        string currentUser,
        Guid menuId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsITAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Chỉ IT mới được phép xóa menu.");
        }

        if (menuId == Guid.Empty)
        {
            return Result.Fail(400, "Mã menu không hợp lệ.");
        }

        var allItems = await _menuItems.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
        var existing = allItems.FirstOrDefault(x => x.MenuId == menuId);
        if (existing is null)
        {
            return Result.Fail(404, "Không tìm thấy menu cần xóa.");
        }

        var url = NormalizeNullablePath(existing.Url);
        if (url is not null && (ProtectedAdminPaths.Contains(url) || ProtectedITPaths.Contains(url)))
        {
            return Result.Fail(422, "Không thể xóa menu quản trị hệ thống cốt lõi.");
        }

        if (existing.ParentMenuItemId is null
            && existing.ServiceType.HasValue
            && allItems.Any(x => x.MenuId != menuId && x.ParentMenuItemId == existing.ServiceType.Value))
        {
            return Result.Fail(422, "Menu nhóm đang có mục con, vui lòng xóa hoặc chuyển mục con trước.");
        }

        var deleteRes = await _menuItems.DeleteItemMenuItemAsync(menuId, currentUser, cancellationToken: cancellationToken);
        if (deleteRes.Success)
        {
            BumpCache();
        }

        return deleteRes;
    }

    public async Task<Result> ReorderGroupsAsync(
        string currentUser,
        IReadOnlyList<Guid> orderedMenuIds,
        CancellationToken cancellationToken = default)
    {
        if (!await IsAdminOrITAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Chỉ Admin hoặc IT mới được phép sắp xếp thứ tự menu.");
        }

        var requestedIds = (orderedMenuIds ?? [])
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        if (requestedIds.Count == 0)
        {
            return Result.Fail(400, "Danh sách thứ tự menu không hợp lệ.");
        }

        var allItems = await _menuItems.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
        var allGroups = allItems
            .Where(x => x.ParentMenuItemId is null && x.MenuId.HasValue && x.MenuId.Value != Guid.Empty)
            .OrderBy(x => x.DisplaySequence ?? short.MaxValue)
            .ThenBy(x => x.MenuItemName)
            .ToList();

        if (allGroups.Count == 0)
        {
            return Result.Ok("Không có nhóm menu để sắp xếp.");
        }

        var groupById = allGroups.ToDictionary(x => x.MenuId!.Value);
        var finalOrder = new List<MenuItem>(allGroups.Count);
        var placed = new HashSet<Guid>();

        foreach (var id in requestedIds)
        {
            if (groupById.TryGetValue(id, out var matched) && placed.Add(id))
            {
                finalOrder.Add(matched);
            }
        }

        foreach (var remaining in allGroups)
        {
            if (placed.Add(remaining.MenuId!.Value))
            {
                finalOrder.Add(remaining);
            }
        }

        var step = (finalOrder.Count + 1) * 10 <= short.MaxValue ? 10 : 1;

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            for (var i = 0; i < finalOrder.Count; i++)
            {
                var existing = finalOrder[i];
                var nextSequence = (short)((i + 1) * step);
                if (existing.DisplaySequence == nextSequence)
                {
                    continue;
                }

                var updated = new MenuItem
                {
                    MenuId = existing.MenuId,
                    MenuItemName = existing.MenuItemName,
                    Description = existing.Description,
                    Url = existing.Url,
                    ControllerName = existing.ControllerName,
                    ActionName = existing.ActionName,
                    DisplaySequence = nextSequence,
                    ParentMenuItemId = existing.ParentMenuItemId,
                    SvgPath = existing.SvgPath,
                    Icon = existing.Icon,
                    UserRole = existing.UserRole,
                    ServiceType = existing.ServiceType,
                    ServiceLevel = existing.ServiceLevel,
                    CurrentUser = currentUser
                };

                var updRes = await _menuItems.UpdateItemMenuItemAsync(
                    updated,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!updRes.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return updRes;
                }
            }

            await tx.CommitAsync(cancellationToken);
            BumpCache();
            return Result.Ok("Đã cập nhật thứ tự menu.");
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> CheckMenuUrlPermissionAsync(
        string url,
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(currentUser))
        {
            return false;
        }

        var normalizedPath = NormalizePath(url);
        if (normalizedPath.StartsWith("/api/", StringComparison.Ordinal))
        {
            normalizedPath = normalizedPath["/api".Length..];
        }

        if (PublicAuthenticatedPaths.Contains(normalizedPath))
        {
            return true;
        }

        if (ActionPrefixAliases.TryGetValue(normalizedPath, out var aliasPath))
        {
            normalizedPath = aliasPath;
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = roles.Any(r =>
            string.Equals(r, Roles.Admin, StringComparison.OrdinalIgnoreCase)
            || string.Equals(r, "Administrator", StringComparison.OrdinalIgnoreCase));
        var isIT = roles.Any(r => string.Equals(r, Roles.IT, StringComparison.OrdinalIgnoreCase));

        if (AdminOnlyMenuSettingPaths.Contains(normalizedPath))
        {
            return isAdmin;
        }

        if (ITOnlyMenuSettingPaths.Contains(normalizedPath))
        {
            return isIT;
        }

        if (string.Equals(normalizedPath, "/menusetting/reordergroups", StringComparison.OrdinalIgnoreCase))
        {
            return isAdmin || isIT;
        }

        if (isAdmin || isIT)
        {
            return true;
        }

        var allMenus = await GetCachedAllMenusAsync(cancellationToken);
        var matchedUrl = FindLongestPrefixMenuUrl(normalizedPath, allMenus);
        if (matchedUrl is null)
        {
            return true;
        }

        var userMenus = await GetCachedUserMenusAsync(currentUser, cancellationToken);
        return userMenus.Any(m =>
            GetMenuMatchPaths(m).Contains(matchedUrl, StringComparer.OrdinalIgnoreCase));
    }

    private async Task<Result> CreateMenuAsync(
        string currentUser,
        MenuItemSaveViewModel model,
        string? normalizedUrl,
        string? normalizedRoles,
        string? iconSvg,
        CancellationToken cancellationToken)
    {
        var allItems = await _menuItems.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
        var parentId = model.ParentMenuItemId is > 0 ? model.ParentMenuItemId : null;
        var level = parentId.HasValue ? 2 : 1;
        var serviceType = parentId.HasValue
            ? parentId.Value
            : (model.ServiceType is > 0
                ? model.ServiceType.Value
                : (allItems.Where(x => x.ServiceType.HasValue).Select(x => x.ServiceType!.Value).DefaultIfEmpty(0).Max() + 1));

        if (allItems.Any(x =>
                string.Equals(x.MenuItemName?.Trim(), model.MenuItemName.Trim(), StringComparison.OrdinalIgnoreCase)
                && (x.ParentMenuItemId ?? -1) == (parentId ?? -1)))
        {
            return Result.Fail(409, "Tên menu đã tồn tại trong cùng nhóm.");
        }

        var entity = new MenuItem
        {
            MenuItemName = model.MenuItemName.Trim(),
            Description = NullIfBlank(model.Description),
            Url = normalizedUrl,
            ControllerName = NullIfBlank(model.ControllerName),
            ActionName = NullIfBlank(model.ActionName),
            DisplaySequence = model.DisplaySequence,
            ParentMenuItemId = parentId,
            SvgPath = iconSvg,
            Icon = NullIfBlank(model.Icon),
            UserRole = normalizedRoles,
            ServiceType = serviceType,
            ServiceLevel = level,
            CurrentUser = currentUser
        };

        var createRes = await _menuItems.CreateItemMenuItemAsync(entity, cancellationToken: cancellationToken);
        if (createRes.Success)
        {
            BumpCache();
        }

        return createRes;
    }

    private async Task<Result> UpdateMenuAsync(
        string currentUser,
        MenuItemSaveViewModel model,
        string? normalizedUrl,
        string? normalizedRoles,
        string? iconSvg,
        CancellationToken cancellationToken)
    {
        var menuId = model.MenuId!.Value;
        var allItems = await _menuItems.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
        var existing = allItems.FirstOrDefault(x => x.MenuId == menuId);
        if (existing is null)
        {
            return Result.Fail(404, "Không tìm thấy menu cần cập nhật.");
        }

        var validation = ValidateMenuUpdate(
            allItems,
            existing,
            model.MenuItemName,
            model.ParentMenuItemId,
            model.ServiceType,
            out var parentId,
            out var level,
            out var serviceType);
        if (!validation.Success)
        {
            return validation;
        }

        var entity = new MenuItem
        {
            MenuId = menuId,
            MenuItemName = model.MenuItemName.Trim(),
            Description = NullIfBlank(model.Description),
            Url = normalizedUrl,
            ControllerName = NullIfBlank(model.ControllerName),
            ActionName = NullIfBlank(model.ActionName),
            DisplaySequence = model.DisplaySequence,
            ParentMenuItemId = parentId,
            SvgPath = iconSvg,
            Icon = NullIfBlank(model.Icon),
            UserRole = normalizedRoles,
            ServiceType = serviceType,
            ServiceLevel = level,
            CurrentUser = currentUser
        };

        return await PersistUpdatedMenuAsync(existing, entity, currentUser, cancellationToken);
    }

    private static Result ValidateMenuUpdate(
        IReadOnlyList<MenuItem> allItems,
        MenuItem existing,
        string rawMenuName,
        int? rawParentId,
        int? fallbackServiceType,
        out int? parentId,
        out int level,
        out int? serviceType)
    {
        var menuId = existing.MenuId!.Value;
        var normalizedParentId = rawParentId is > 0 ? rawParentId : null;
        parentId = normalizedParentId;
        level = normalizedParentId.HasValue ? 2 : 1;
        serviceType = null;

        if (existing.ParentMenuItemId is null && existing.ServiceType.HasValue && normalizedParentId.HasValue)
        {
            if (normalizedParentId.Value == existing.ServiceType.Value)
            {
                return Result.Fail(422, "Nhóm menu không thể chọn chính mình làm nhóm cha.");
            }

            if (allItems.Any(x => x.MenuId != menuId && x.ParentMenuItemId == existing.ServiceType.Value))
            {
                return Result.Fail(422, "Nhóm menu này đang có mục con nên không thể chuyển thành mục con của nhóm khác.");
            }
        }

        if (allItems.Any(x =>
                x.MenuId != menuId
                && string.Equals(x.MenuItemName?.Trim(), rawMenuName.Trim(), StringComparison.OrdinalIgnoreCase)
                && (x.ParentMenuItemId ?? -1) == (normalizedParentId ?? -1)))
        {
            return Result.Fail(409, "Tên menu đã tồn tại trong cùng nhóm.");
        }

        if (normalizedParentId.HasValue)
        {
            serviceType = normalizedParentId.Value;
        }
        else if (existing.ParentMenuItemId.HasValue)
        {
            // Thăng cấp mục con thành nhóm cấp 1: cấp ServiceType mới để tránh trùng với nhóm cha cũ.
            serviceType = allItems.Where(x => x.ServiceType.HasValue).Select(x => x.ServiceType!.Value).DefaultIfEmpty(0).Max() + 1;
        }
        else
        {
            serviceType = existing.ServiceType ?? (fallbackServiceType is > 0 ? fallbackServiceType : null);
        }

        return Result.Ok();
    }

    private async Task<Result> PersistUpdatedMenuAsync(
        MenuItem existing,
        MenuItem entity,
        string currentUser,
        CancellationToken cancellationToken)
    {
        var menuId = entity.MenuId!.Value;
        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var updRes = await _menuItems.UpdateItemMenuItemAsync(entity, tx.Transaction, tx.Connection, cancellationToken);
            if (!updRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return updRes;
            }

            // UpdateItemMenuItem dùng COALESCE nên các trường bị xóa trắng cần Patch về NULL.
            var fieldsToClear = new (string Column, bool ShouldClear)[]
            {
                ("Description", entity.Description is null && !string.IsNullOrEmpty(existing.Description)),
                ("Url", entity.Url is null && !string.IsNullOrEmpty(existing.Url)),
                ("ControllerName", entity.ControllerName is null && !string.IsNullOrEmpty(existing.ControllerName)),
                ("ActionName", entity.ActionName is null && !string.IsNullOrEmpty(existing.ActionName)),
                ("ParentMenuItemId", entity.ParentMenuItemId is null && existing.ParentMenuItemId.HasValue),
                ("SvgPath", entity.SvgPath is null && !string.IsNullOrEmpty(existing.SvgPath)),
                ("Icon", entity.Icon is null && !string.IsNullOrEmpty(existing.Icon)),
                ("UserRole", entity.UserRole is null && !string.IsNullOrEmpty(existing.UserRole))
            };

            foreach (var (column, shouldClear) in fieldsToClear)
            {
                if (!shouldClear) continue;

                var patchRes = await _menuItems.PatchItemMenuItemAsync(
                    menuId,
                    column,
                    null,
                    currentUser,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!patchRes.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return patchRes;
                }
            }

            await tx.CommitAsync(cancellationToken);
            BumpCache();
            return updRes;
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<IReadOnlyList<MenuItem>> GetCachedAllMenusAsync(CancellationToken cancellationToken)
    {
        var version = GetCacheVersion();
        var cacheKey = $"MenuItemService:All:{version}";

        if (_memoryCache.TryGetValue(cacheKey, out IReadOnlyList<MenuItem>? cached) && cached is not null)
        {
            return cached;
        }

        var items = await _menuItems.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
        _memoryCache.Set(cacheKey, items, TimeSpan.FromMinutes(10));
        return items;
    }

    private async Task<IReadOnlyList<MenuItem>> GetCachedUserMenusAsync(
        string currentUser,
        CancellationToken cancellationToken)
    {
        var version = GetCacheVersion();
        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var rolesKey = string.Join(",", roles.OrderBy(r => r, StringComparer.OrdinalIgnoreCase));
        var cacheKey = $"MenuItemService:User:{version}:{currentUser.Trim().ToLowerInvariant()}:{rolesKey}";

        if (_memoryCache.TryGetValue(cacheKey, out IReadOnlyList<MenuItem>? cached) && cached is not null)
        {
            return cached;
        }

        var isIT = roles.Any(r => string.Equals(r, Roles.IT, StringComparison.OrdinalIgnoreCase));
        var isAdmin = roles.Any(r =>
            string.Equals(r, Roles.Admin, StringComparison.OrdinalIgnoreCase)
            || string.Equals(r, "Administrator", StringComparison.OrdinalIgnoreCase));

        IReadOnlyList<MenuItem> items;
        if (isIT)
        {
            var allItems = await _menuItems.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
            items = isAdmin
                ? allItems
                : allItems.Where(m => !IsUserMenuSettingItem(m)).ToList();
        }
        else
        {
            var userItems = await _menuItems.GetListMenuItemAsync(currentUser, cancellationToken: cancellationToken);
            items = FilterOutDevMenusForAdmin(userItems);
        }

        items = DeduplicateRoleVariantMenus(items, roles);

        _memoryCache.Set(cacheKey, items, TimeSpan.FromMinutes(5));
        return items;
    }

    private static IReadOnlyList<MenuItem> DeduplicateRoleVariantMenus(
        IReadOnlyList<MenuItem> items,
        IReadOnlyCollection<string> roles)
    {
        if (items.Count <= 1 || !Roles.IsSupervisorOrAdmin(roles))
        {
            return items;
        }

        var supervisorRoutes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            if (IsNonSupervisorExclusiveMenuItem(item)) continue;
            var routeKey = BuildMenuRouteKey(item);
            if (!string.IsNullOrEmpty(routeKey))
            {
                supervisorRoutes.Add(routeKey);
            }
        }

        if (supervisorRoutes.Count == 0)
        {
            return items;
        }

        return items
            .Where(item =>
            {
                if (!IsNonSupervisorExclusiveMenuItem(item)) return true;
                var routeKey = BuildMenuRouteKey(item);
                return string.IsNullOrEmpty(routeKey) || !supervisorRoutes.Contains(routeKey);
            })
            .ToList();
    }

    private static bool IsNonSupervisorExclusiveMenuItem(MenuItem item)
    {
        if (string.IsNullOrWhiteSpace(item.UserRole)) return false;

        var itemRoles = item.UserRole
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (itemRoles.Length == 0) return false;

        return !Roles.IsSupervisorOrAdmin(itemRoles);
    }

    private static string BuildMenuRouteKey(MenuItem item)
    {
        if (!string.IsNullOrWhiteSpace(item.ControllerName))
        {
            var ctrl = item.ControllerName.Trim();
            var act = string.IsNullOrWhiteSpace(item.ActionName) ? "Index" : item.ActionName.Trim();
            return $"{ctrl}/{act}";
        }

        var url = NormalizeNullablePath(item.Url);
        return url ?? string.Empty;
    }

    private long GetCacheVersion() =>
        _memoryCache.TryGetValue(CacheVersionKey, out long version) ? version : 0;

    private void BumpCache()
    {
        var next = DateTime.UtcNow.Ticks;
        _memoryCache.Set(CacheVersionKey, next);
    }

    private async Task<bool> IsAdminAsync(string currentUser, CancellationToken cancellationToken)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All) return false;

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        return roles.Any(r => string.Equals(r, Roles.Admin, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<bool> IsITAsync(string currentUser, CancellationToken cancellationToken)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All) return false;

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        return roles.Any(r => string.Equals(r, Roles.IT, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<bool> IsAdminOrITAsync(string currentUser, CancellationToken cancellationToken)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All) return false;

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        return Roles.IsAdminOrIT(roles);
    }

    private static bool IsUserMenuSettingItem(MenuItem item)
    {
        var url = NormalizeNullablePath(item.Url);
        if (url is not null && AdminOnlyMenuSettingPaths.Contains(url))
        {
            return true;
        }

        return string.Equals(item.ControllerName, "MenuSetting", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(item.ActionName, "Dev", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsDevMenuSettingItem(MenuItem item)
    {
        var url = NormalizeNullablePath(item.Url);
        if (url is not null && ITOnlyMenuSettingPaths.Contains(url))
        {
            return true;
        }

        return string.Equals(item.ControllerName, "MenuSetting", StringComparison.OrdinalIgnoreCase)
            && string.Equals(item.ActionName, "Dev", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsDevOnlyMenuItem(MenuItem item, IReadOnlyList<MenuItem> allItems)
    {
        if (IsDevMenuSettingItem(item)) return true;

        if (item.ParentMenuItemId is null
            && (item.ServiceLevel ?? 1) == 1
            && string.Equals(item.MenuItemName?.Trim(), "Dev", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (item.ParentMenuItemId is null && item.ServiceType.HasValue)
        {
            var children = allItems.Where(c => c.ParentMenuItemId == item.ServiceType.Value).ToList();
            if (children.Count > 0 && children.All(IsDevMenuSettingItem))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsChangePasswordMenuItem(MenuItem item)
    {
        var url = NormalizeNullablePath(item.Url);
        if (string.Equals(url, "/account/changepassword", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return string.Equals(item.ControllerName, "Account", StringComparison.OrdinalIgnoreCase)
               && string.Equals(item.ActionName, "ChangePassword", StringComparison.OrdinalIgnoreCase);
    }

    private static IReadOnlyList<MenuItem> FilterOutDevMenusForAdmin(IReadOnlyList<MenuItem> items) =>
        items.Where(item => !IsDevOnlyMenuItem(item, items)).ToList();

    private static IReadOnlyList<SidebarMenuNodeViewModel> BuildMenuTree(IReadOnlyList<MenuItem> items)
    {
        var ordered = items
            .Where(x => !IsChangePasswordMenuItem(x))
            .OrderBy(x => x.DisplaySequence ?? short.MaxValue)
            .ThenBy(x => x.MenuItemName)
            .ToList();

        var groups = ordered
            .Where(x => x.ParentMenuItemId is null)
            .ToList();

        var childrenByParent = ordered
            .Where(x => x.ParentMenuItemId.HasValue)
            .GroupBy(x => x.ParentMenuItemId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var result = new List<SidebarMenuNodeViewModel>();
        foreach (var group in groups)
        {
            var rawChildren = group.ServiceType.HasValue && childrenByParent.TryGetValue(group.ServiceType.Value, out var list)
                ? list
                : [];

            var childNodes = rawChildren.Select(MapNode).ToList();
            var hasDirectUrl = !string.IsNullOrWhiteSpace(group.Url) || !string.IsNullOrWhiteSpace(group.ControllerName);
            if (!hasDirectUrl && childNodes.Count == 0)
            {
                continue;
            }

            result.Add(new SidebarMenuNodeViewModel
            {
                MenuId = group.MenuId ?? Guid.Empty,
                MenuItemName = group.MenuItemName ?? string.Empty,
                Url = group.Url,
                ControllerName = group.ControllerName,
                ActionName = group.ActionName,
                DisplaySequence = group.DisplaySequence ?? 0,
                ParentMenuItemId = group.ParentMenuItemId,
                ServiceType = group.ServiceType,
                ServiceLevel = group.ServiceLevel ?? 1,
                SvgPath = group.SvgPath,
                Icon = group.Icon,
                BadgeText = ResolveBadgeText(group),
                Children = childNodes
            });
        }

        return result;
    }

    private static SidebarMenuNodeViewModel MapNode(MenuItem item) => new()
    {
        MenuId = item.MenuId ?? Guid.Empty,
        MenuItemName = item.MenuItemName ?? string.Empty,
        Url = item.Url,
        ControllerName = item.ControllerName,
        ActionName = item.ActionName,
        DisplaySequence = item.DisplaySequence ?? 0,
        ParentMenuItemId = item.ParentMenuItemId,
        ServiceType = item.ServiceType,
        ServiceLevel = item.ServiceLevel ?? 2,
        SvgPath = item.SvgPath,
        Icon = item.Icon,
        BadgeText = ResolveBadgeText(item)
    };

    private static string? ResolveBadgeText(MenuItem item)
    {
        if (string.Equals(item.ControllerName, "HuongDan", StringComparison.OrdinalIgnoreCase))
            return "Sổ tay";

        if (string.Equals(item.ControllerName, "MenuSetting", StringComparison.OrdinalIgnoreCase))
        {
            return string.Equals(item.ActionName, "Dev", StringComparison.OrdinalIgnoreCase)
                ? "Dev"
                : "Admin";
        }

        if (string.Equals(item.ControllerName, "MauIn", StringComparison.OrdinalIgnoreCase))
            return "Admin";

        return null;
    }

    private static IReadOnlyList<MenuItem> OrderHierarchyForTable(IReadOnlyList<MenuItem> items)
    {
        var groups = items
            .Where(x => x.ParentMenuItemId is null)
            .OrderBy(x => x.DisplaySequence ?? short.MaxValue)
            .ThenBy(x => x.MenuItemName)
            .ToList();

        var childrenByParent = items
            .Where(x => x.ParentMenuItemId.HasValue)
            .OrderBy(x => x.DisplaySequence ?? short.MaxValue)
            .ThenBy(x => x.MenuItemName)
            .GroupBy(x => x.ParentMenuItemId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var ordered = new List<MenuItem>(items.Count);
        var seen = new HashSet<Guid>();

        foreach (var group in groups)
        {
            ordered.Add(group);
            if (group.MenuId.HasValue) seen.Add(group.MenuId.Value);

            if (group.ServiceType.HasValue && childrenByParent.TryGetValue(group.ServiceType.Value, out var children))
            {
                foreach (var child in children)
                {
                    ordered.Add(child);
                    if (child.MenuId.HasValue) seen.Add(child.MenuId.Value);
                }
            }
        }

        foreach (var orphan in items.Where(x => !x.MenuId.HasValue || !seen.Contains(x.MenuId.Value)))
        {
            ordered.Add(orphan);
        }

        return ordered;
    }

    private static IEnumerable<string> GetMenuMatchPaths(MenuItem menu)
    {
        if (!string.IsNullOrWhiteSpace(menu.Url))
        {
            var normalized = NormalizePath(menu.Url);
            if (normalized != "/")
            {
                yield return normalized;

                if (normalized.EndsWith("/index", StringComparison.Ordinal) && normalized.Length > "/index".Length)
                {
                    yield return normalized[..^"/index".Length];
                }
            }
            yield break;
        }

        if (!string.IsNullOrWhiteSpace(menu.ControllerName))
        {
            var ctrl = menu.ControllerName.Trim().ToLowerInvariant();
            var act = string.IsNullOrWhiteSpace(menu.ActionName) ? "index" : menu.ActionName.Trim().ToLowerInvariant();
            if (act == "index")
            {
                yield return $"/{ctrl}";
                yield return $"/{ctrl}/index";
            }
            else
            {
                yield return $"/{ctrl}/{act}";
            }
        }
    }

    private static string? FindLongestPrefixMenuUrl(string normalizedRequestPath, IReadOnlyList<MenuItem> allMenus)
    {
        string? bestMatch = null;
        foreach (var menu in allMenus)
        {
            foreach (var candidate in GetMenuMatchPaths(menu))
            {
                var isMatch = string.Equals(normalizedRequestPath, candidate, StringComparison.OrdinalIgnoreCase)
                    || normalizedRequestPath.StartsWith(candidate + "/", StringComparison.OrdinalIgnoreCase);

                if (isMatch && (bestMatch is null || candidate.Length > bestMatch.Length))
                {
                    bestMatch = candidate;
                }
            }
        }

        return bestMatch;
    }

    private static string? NormalizeRoles(
        IReadOnlyCollection<string>? selectedRoles,
        string? fallbackUserRole,
        string? normalizedUrl)
    {
        IEnumerable<string> raw = selectedRoles is { Count: > 0 }
            ? selectedRoles
            : (fallbackUserRole ?? string.Empty).Split([',', ';', '|'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        var cleaned = raw
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // Chống tự khóa: các menu quản trị cốt lõi luôn giữ quyền sở hữu tương ứng.
        if (normalizedUrl is not null
            && ProtectedAdminPaths.Contains(normalizedUrl)
            && !cleaned.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase))
        {
            cleaned.Insert(0, Roles.Admin);
        }

        if (normalizedUrl is not null
            && ProtectedITPaths.Contains(normalizedUrl)
            && !cleaned.Contains(Roles.IT, StringComparer.OrdinalIgnoreCase))
        {
            cleaned.Insert(0, Roles.IT);
        }

        if (normalizedUrl is not null
            && AdminOnlyMenuSettingPaths.Contains(normalizedUrl))
        {
            cleaned.RemoveAll(r => string.Equals(r, Roles.IT, StringComparison.OrdinalIgnoreCase));
        }

        if (normalizedUrl is not null
            && ITOnlyMenuSettingPaths.Contains(normalizedUrl))
        {
            cleaned.RemoveAll(r => string.Equals(r, Roles.Admin, StringComparison.OrdinalIgnoreCase));
        }

        return cleaned.Count == 0 ? null : string.Join(",", cleaned);
    }

    private static string? ResolveSvgPath(string? iconKey, string? customSvgPath)
    {
        if (!string.IsNullOrWhiteSpace(customSvgPath))
        {
            return customSvgPath.Trim();
        }

        if (string.IsNullOrWhiteSpace(iconKey))
        {
            return null;
        }

        return DefaultIconPresets
            .FirstOrDefault(p => string.Equals(p.Key, iconKey.Trim(), StringComparison.OrdinalIgnoreCase))
            ?.SvgPath;
    }

    private static string? NormalizeNullablePath(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        return NormalizePath(url);
    }

    private static string NormalizePath(string url)
    {
        var path = url.Trim();
        var qIdx = path.IndexOf('?');
        if (qIdx >= 0) path = path[..qIdx];

        if (Uri.TryCreate(path, UriKind.Absolute, out var uri))
        {
            path = uri.AbsolutePath;
        }

        if (!path.StartsWith('/')) path = "/" + path;
        if (path.Length > 1) path = path.TrimEnd('/');

        return path.ToLowerInvariant();
    }

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
