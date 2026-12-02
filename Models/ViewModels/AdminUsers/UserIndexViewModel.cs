using Hotel.Common;
using Hotel.Models.Dtos.Users;

namespace Hotel.Models.ViewModels.AdminUsers;

public class UserIndexViewModel
{
    public IReadOnlyList<UserListItemDto> Items { get; set; } = [];
    public string? Keyword { get; set; }
    public string? RoleFilter { get; set; }
    public int? StatusFilter { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }
    public IReadOnlyList<SelectOptionItem> RoleOptions { get; set; } = [];
    public IReadOnlyList<SelectOptionItem> EditableRoleOptions { get; set; } = [];
    public bool CanManageAdminRoles { get; set; }
    public UserCreateViewModel CreateForm { get; set; } = new();
    public int TotalAllCount { get; set; }
    public Dictionary<int, int> StatusCounts { get; set; } = [];

    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));

    public int StartItemIndex => TotalCount == 0 ? 0 : ((PageIndex - 1) * PageSize) + 1;

    public int EndItemIndex => Math.Min(PageIndex * PageSize, TotalCount);
}
