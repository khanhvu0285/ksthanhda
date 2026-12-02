namespace Hotel.Common;

public static class Roles
{
    public const string Admin = "Admin";
    public const string DepartmentHead = "DepartmentHead";
    public const string Receptionist = "Receptionist";
    public const string Housekeeping = "Housekeeping";
    public const string UserCreator = "UserCreator";

    public static readonly string[] All =
    [
        Admin,
        DepartmentHead,
        Receptionist,
        Housekeeping,
        UserCreator
    ];

    public static string GetDisplayName(string? roleName) => roleName?.Trim() switch
    {
        Admin => "Admin",
        DepartmentHead => "Trưởng bộ phận",
        Receptionist => "Lễ tân",
        Housekeeping => "Dọn buồng",
        UserCreator => "Khởi tạo người dùng",
        _ => string.IsNullOrWhiteSpace(roleName) ? "Nhân viên" : roleName.Trim()
    };

    public static int GetSortOrder(string? roleName) => roleName?.Trim() switch
    {
        Admin => 1,
        DepartmentHead => 2,
        Receptionist => 3,
        Housekeeping => 4,
        UserCreator => 5,
        _ => 99
    };

    public static bool HasAny(IReadOnlyCollection<string> roles, params string[] targets) =>
        targets.Any(target => roles.Contains(target, StringComparer.OrdinalIgnoreCase));

    public static bool IsSupervisorOrAdmin(IReadOnlyCollection<string> roles) =>
        HasAny(roles, Admin, DepartmentHead);
}

public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string SupervisorDesk = "SupervisorDesk";
    public const string UserManagement = "UserManagement";
    public const string FrontDesk = "FrontDesk";
    public const string HousekeepingDesk = "HousekeepingDesk";
    public const string AllStaff = "AllStaff";
}

public static class UserAccountStatuses
{
    public const int Disabled = 0;
    public const int Active = 1;
}

public static class AccountDefaults
{
    public const string InitialPassword = "Abc@12345";
}

public static class ClaimTypesCustom
{
    public const string SecurityStamp = "security_stamp";
}
