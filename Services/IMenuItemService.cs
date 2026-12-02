using Hotel.Common;
using Hotel.Models.ViewModels.MenuItems;

namespace Hotel.Services;

public interface IMenuItemService
{
    Task<IReadOnlyList<SidebarMenuNodeViewModel>> GetSidebarTreeAsync(
        string currentUser,
        CancellationToken cancellationToken = default);

    Task<Result<MenuSettingIndexViewModel>> GetSettingWorkspaceAsync(
        string currentUser,
        string? tuKhoa,
        int? groupFilter,
        bool forDevMode = false,
        CancellationToken cancellationToken = default);

    Task<Result> SaveAsync(
        string currentUser,
        MenuItemSaveViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> SaveBasicAsync(
        string currentUser,
        MenuItemBasicSaveViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> PatchRolesAsync(
        string currentUser,
        Guid menuId,
        IReadOnlyCollection<string>? selectedRoles,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        string currentUser,
        Guid menuId,
        CancellationToken cancellationToken = default);

    Task<Result> ReorderGroupsAsync(
        string currentUser,
        IReadOnlyList<Guid> orderedMenuIds,
        CancellationToken cancellationToken = default);

    Task<bool> CheckMenuUrlPermissionAsync(
        string url,
        string currentUser,
        CancellationToken cancellationToken = default);
}
