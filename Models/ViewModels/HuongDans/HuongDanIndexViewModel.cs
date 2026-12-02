namespace Hotel.Models.ViewModels.HuongDans;

public sealed class HuongDanIndexViewModel
{
    public string UserName { get; init; } = string.Empty;
    public IReadOnlyList<string> UserRoles { get; init; } = [];
    public bool IsAdmin { get; init; }
    public bool IsDepartmentHead { get; init; }
    public bool IsReceptionist { get; init; }
    public bool IsHousekeeping { get; init; }
    public bool IsUserCreator { get; init; }

    public bool CanAccessFrontDesk => IsAdmin || IsDepartmentHead || IsReceptionist;
    public bool CanAccessHousekeeping => IsAdmin || IsDepartmentHead || IsHousekeeping;
    public bool CanAccessAdmin => IsAdmin || IsDepartmentHead;
    public bool CanManageUsers => IsAdmin || IsUserCreator;

    public string DefaultRoleFilter { get; init; } = "all";
    public string ActiveSection { get; init; } = string.Empty;
}
