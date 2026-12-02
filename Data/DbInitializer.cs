using System.Data;
using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace Hotel.Data;

public static class DbInitializer
{
    public const string DefaultAdminUserName = "admin";

    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var dbHelper = scope.ServiceProvider.GetRequiredService<DbHelper>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserAccount>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(DbInitializer));

        await using var connection = dbHelper.GetConnection();
        await OpenWithRetryAsync(connection, logger, cancellationToken);

        foreach (var roleName in Roles.All)
        {
            await using var cmd = new SqlCommand("[dbo].[SeedItemRoleDefault]", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            SharedFunctions.AddParam(cmd, "@RoleName", SqlDbType.NVarChar, roleName, 255);
            SharedFunctions.AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, "system", 50);

            var outCode = cmd.Parameters.Add("@ResultCode", SqlDbType.Int);
            outCode.Direction = ParameterDirection.Output;
            var outMessage = cmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200);
            outMessage.Direction = ParameterDirection.Output;

            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await EnsureDefaultAdminAsync(connection, passwordHasher, logger, cancellationToken);
        await EnsureDevMenuSettingItemAsync(scope.ServiceProvider, logger, cancellationToken);

        logger.LogInformation("Database initialized: default roles and admin account check completed.");
    }

    private static async Task OpenWithRetryAsync(
        SqlConnection connection,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        const int maxAttempts = 10;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await connection.OpenAsync(cancellationToken);
                return;
            }
            catch (SqlException ex) when (attempt < maxAttempts)
            {
                logger.LogWarning(
                    ex,
                    "SQL Server connection attempt {Attempt}/{MaxAttempts} failed. Retrying in 2s...",
                    attempt,
                    maxAttempts);
                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            }
        }
    }

    private static async Task EnsureDefaultAdminAsync(
        SqlConnection connection,
        IPasswordHasher<UserAccount> passwordHasher,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        await using (var checkCmd = new SqlCommand(
            "SELECT COUNT(1) FROM [dbo].[GetListUserAccount_ActiveAdmin](NULL);",
            connection))
        {
            var activeAdminCount = Convert.ToInt32(await checkCmd.ExecuteScalarAsync(cancellationToken));
            if (activeAdminCount > 0)
            {
                return;
            }
        }

        var adminAccount = new UserAccount { UserName = DefaultAdminUserName };
        var passwordHash = passwordHasher.HashPassword(adminAccount, AccountDefaults.InitialPassword);

        await using (var createUserCmd = new SqlCommand("[dbo].[CreateItemUserAccount]", connection)
        {
            CommandType = CommandType.StoredProcedure
        })
        {
            SharedFunctions.AddParam(createUserCmd, "@UserName", SqlDbType.NVarChar, DefaultAdminUserName, 50);
            SharedFunctions.AddParam(createUserCmd, "@PasswordHash", SqlDbType.NVarChar, passwordHash, 500);
            SharedFunctions.AddParam(createUserCmd, "@Status", SqlDbType.Int, UserAccountStatuses.Active);
            SharedFunctions.AddParam(createUserCmd, "@CurrentUser", SqlDbType.NVarChar, "system", 50);

            var outCode = createUserCmd.Parameters.Add("@ResultCode", SqlDbType.Int);
            outCode.Direction = ParameterDirection.Output;
            var outMessage = createUserCmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200);
            outMessage.Direction = ParameterDirection.Output;

            await createUserCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var assignRoleCmd = new SqlCommand("[dbo].[CreateItemUserRole]", connection)
        {
            CommandType = CommandType.StoredProcedure
        })
        {
            SharedFunctions.AddParam(assignRoleCmd, "@UserName", SqlDbType.NVarChar, DefaultAdminUserName, 50);
            SharedFunctions.AddParam(assignRoleCmd, "@RoleName", SqlDbType.NVarChar, Roles.Admin, 255);
            SharedFunctions.AddParam(assignRoleCmd, "@CurrentUser", SqlDbType.NVarChar, "system", 50);

            var outCode = assignRoleCmd.Parameters.Add("@ResultCode", SqlDbType.Int);
            outCode.Direction = ParameterDirection.Output;
            var outMessage = assignRoleCmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200);
            outMessage.Direction = ParameterDirection.Output;

            await assignRoleCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        logger.LogInformation(
            "Seeded default Admin account '{UserName}' because no active Admin existed.",
            DefaultAdminUserName);
    }

    private static async Task EnsureDevMenuSettingItemAsync(
        IServiceProvider services,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        try
        {
            var menuRepo = services.GetService<IMenuItemRepository>();
            if (menuRepo is null) return;

            var allItems = await menuRepo.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
            if (allItems.Count == 0) return;

            const string settingsSvg = "M12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6Zm7.4-2.1a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09a1.65 1.65 0 0 0-1-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09a1.65 1.65 0 0 0 1.51-1 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9c.26.6.84 1 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1Z";

            var devGroup = allItems.FirstOrDefault(x =>
                x.ParentMenuItemId is null
                && (x.ServiceLevel ?? 1) == 1
                && string.Equals(x.MenuItemName?.Trim(), "Dev", StringComparison.OrdinalIgnoreCase));

            var devGroupCreatedNow = false;
            if (devGroup is null)
            {
                var nextServiceType = allItems
                    .Where(x => x.ServiceType.HasValue)
                    .Select(x => x.ServiceType!.Value)
                    .DefaultIfEmpty(0)
                    .Max() + 1;

                var nextGroupSeq = (short)(allItems
                    .Where(x => x.ParentMenuItemId is null)
                    .Select(x => (int)(x.DisplaySequence ?? 0))
                    .DefaultIfEmpty(0)
                    .Max() + 10);

                var newGroup = new MenuItem
                {
                    MenuItemName = "Dev",
                    Description = "Nhóm cấu hình kỹ thuật dành cho Dev / DevOps",
                    DisplaySequence = nextGroupSeq,
                    ParentMenuItemId = null,
                    Icon = "settings",
                    SvgPath = settingsSvg,
                    UserRole = Roles.IT,
                    ServiceType = nextServiceType,
                    ServiceLevel = 1,
                    CurrentUser = "system"
                };

                var grpRes = await menuRepo.CreateItemMenuItemAsync(newGroup, cancellationToken: cancellationToken);
                if (!grpRes.Success)
                {
                    logger.LogWarning("Could not seed 'Dev' menu group: {Message}", grpRes.Message);
                    return;
                }

                devGroupCreatedNow = true;
                allItems = await menuRepo.GetListMenuItemAsync(userName: null, cancellationToken: cancellationToken);
                devGroup = allItems.FirstOrDefault(x =>
                    x.ParentMenuItemId is null
                    && (x.ServiceLevel ?? 1) == 1
                    && string.Equals(x.MenuItemName?.Trim(), "Dev", StringComparison.OrdinalIgnoreCase));

                if (devGroup?.ServiceType is null)
                {
                    return;
                }
            }
            else if (devGroup.MenuId.HasValue
                && !string.Equals(devGroup.UserRole?.Trim(), Roles.IT, StringComparison.OrdinalIgnoreCase))
            {
                await menuRepo.PatchItemMenuItemAsync(
                    devGroup.MenuId.Value,
                    "UserRole",
                    Roles.IT,
                    "system",
                    cancellationToken: cancellationToken);
            }

            var devGroupId = devGroup.ServiceType!.Value;
            var existingDevMenu = allItems.FirstOrDefault(x =>
                string.Equals(x.Url?.Trim().TrimEnd('/'), "/menusetting/dev", StringComparison.OrdinalIgnoreCase)
                || (string.Equals(x.ControllerName, "MenuSetting", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(x.ActionName, "Dev", StringComparison.OrdinalIgnoreCase)));

            if (existingDevMenu is null)
            {
                var devMenu = new MenuItem
                {
                    MenuItemName = "Dev Menu động",
                    Description = "Khai báo URL, nhóm, cấu trúc và phân quyền menu (Dev/DevOps)",
                    Url = "/MenuSetting/Dev",
                    ControllerName = "MenuSetting",
                    ActionName = "Dev",
                    DisplaySequence = 1,
                    ParentMenuItemId = devGroupId,
                    Icon = "settings",
                    SvgPath = settingsSvg,
                    UserRole = Roles.IT,
                    ServiceType = devGroupId,
                    ServiceLevel = 2,
                    CurrentUser = "system"
                };

                var res = await menuRepo.CreateItemMenuItemAsync(devMenu, cancellationToken: cancellationToken);
                if (res.Success)
                {
                    logger.LogInformation("Seeded 'Dev Menu động' (/MenuSetting/Dev) under 'Dev' group.");
                }
                else
                {
                    logger.LogWarning("Could not seed 'Dev Menu động': {Message}", res.Message);
                }
            }
            else
            {
                if (devGroupCreatedNow && existingDevMenu.ParentMenuItemId != devGroupId)
                {
                    existingDevMenu.ParentMenuItemId = devGroupId;
                    existingDevMenu.ServiceType = devGroupId;
                    existingDevMenu.ServiceLevel = 2;
                    existingDevMenu.UserRole = Roles.IT;
                    existingDevMenu.CurrentUser = "system";

                    var moveRes = await menuRepo.UpdateItemMenuItemAsync(existingDevMenu, cancellationToken: cancellationToken);
                    if (moveRes.Success)
                    {
                        logger.LogInformation("Moved 'Dev Menu động' (/MenuSetting/Dev) into 'Dev' group.");
                    }
                }
                else if (existingDevMenu.MenuId.HasValue
                    && !string.Equals(existingDevMenu.UserRole?.Trim(), Roles.IT, StringComparison.OrdinalIgnoreCase))
                {
                    await menuRepo.PatchItemMenuItemAsync(
                        existingDevMenu.MenuId.Value,
                        "UserRole",
                        Roles.IT,
                        "system",
                        cancellationToken: cancellationToken);
                }
            }

            var userMenuSetting = allItems.FirstOrDefault(x =>
                string.Equals(x.Url?.Trim().TrimEnd('/'), "/menusetting", StringComparison.OrdinalIgnoreCase)
                || (string.Equals(x.ControllerName, "MenuSetting", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(x.ActionName, "Dev", StringComparison.OrdinalIgnoreCase)));

            if (userMenuSetting?.MenuId is Guid userMenuId
                && !string.Equals(userMenuSetting.UserRole?.Trim(), Roles.Admin, StringComparison.OrdinalIgnoreCase))
            {
                await menuRepo.PatchItemMenuItemAsync(
                    userMenuId,
                    "UserRole",
                    Roles.Admin,
                    "system",
                    cancellationToken: cancellationToken);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Skipped seeding 'Dev' menu group and 'Dev Menu động' item.");
        }
    }
}
