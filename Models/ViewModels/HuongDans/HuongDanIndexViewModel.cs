namespace Hotel.Models.ViewModels.HuongDans;

public sealed class HuongDanIndexViewModel
{
    public string UserName { get; init; } = string.Empty;
    public IReadOnlyList<string> UserRoles { get; init; } = [];
    public bool IsAdmin { get; init; }
    public bool IsReceptionist { get; init; }
    public bool IsHousekeeping { get; init; }

    public bool CanAccessFrontDesk => IsAdmin || IsReceptionist;
    public bool CanAccessHousekeeping => IsAdmin || IsHousekeeping;
    public bool CanAccessAdmin => IsAdmin;

    public string DefaultRoleFilter { get; init; } = "all";
    public string ActiveSection { get; init; } = string.Empty;
}
