using System.Data;
using Hotel.Common;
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
}
