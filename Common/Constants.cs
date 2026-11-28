namespace Hotel.Common;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";
    public const string Housekeeping = "Housekeeping";

    public static readonly string[] All = [Admin, Receptionist, Housekeeping];
}

public static class Policies
{
    public const string AdminOnly = "AdminOnly";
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
