using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class UserAccountRepository : SharedFunctions, IUserAccountRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<UserAccountRepository> _logger;

    public UserAccountRepository(DbHelper dbHelper, ILogger<UserAccountRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region UserAccount

    public async Task<UserAccount?> GetItemUserAccountAsync(
        string key,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;

        const string sql = """
            SELECT *
            FROM [dbo].[GetItemUserAccount](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, key.Trim(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new UserAccount
            {
                UserName = HasColumn(reader, "UserName") && reader["UserName"] != DBNull.Value
                    ? reader["UserName"].ToString()
                    : null,
                PasswordHash = HasColumn(reader, "PasswordHash") && reader["PasswordHash"] != DBNull.Value
                    ? reader["PasswordHash"].ToString()
                    : null,
                Status = HasColumn(reader, "Status") && reader["Status"] != DBNull.Value
                    ? Convert.ToInt32(reader["Status"])
                    : null,
                SecurityStamp = HasColumn(reader, "SecurityStamp") && reader["SecurityStamp"] != DBNull.Value
                    ? (reader["SecurityStamp"] is Guid g ? g : Guid.Parse(reader["SecurityStamp"].ToString()!))
                    : null,
                LastLogin = HasColumn(reader, "LastLogin") && reader["LastLogin"] != DBNull.Value
                    ? Convert.ToDateTime(reader["LastLogin"])
                    : null,
                AccessFailedCount = HasColumn(reader, "AccessFailedCount") && reader["AccessFailedCount"] != DBNull.Value
                    ? Convert.ToInt32(reader["AccessFailedCount"])
                    : null,
                LockoutEnd = HasColumn(reader, "LockoutEnd") && reader["LockoutEnd"] != DBNull.Value
                    ? Convert.ToDateTime(reader["LockoutEnd"])
                    : null,
                LastFailedLoginAt = HasColumn(reader, "LastFailedLoginAt") && reader["LastFailedLoginAt"] != DBNull.Value
                    ? Convert.ToDateTime(reader["LastFailedLoginAt"])
                    : null,
                PasswordChangedAt = HasColumn(reader, "PasswordChangedAt") && reader["PasswordChangedAt"] != DBNull.Value
                    ? Convert.ToDateTime(reader["PasswordChangedAt"])
                    : null,
                HoTen = HasColumn(reader, "HoTen") && reader["HoTen"] != DBNull.Value
                    ? reader["HoTen"].ToString()
                    : null,
                SoDienThoai = HasColumn(reader, "SoDienThoai") && reader["SoDienThoai"] != DBNull.Value
                    ? reader["SoDienThoai"].ToString()
                    : null,
                Email = HasColumn(reader, "Email") && reader["Email"] != DBNull.Value
                    ? reader["Email"].ToString()
                    : null,
                SoGiayTo = HasColumn(reader, "SoGiayTo") && reader["SoGiayTo"] != DBNull.Value
                    ? reader["SoGiayTo"].ToString()
                    : null,
                NgaySinh = HasColumn(reader, "NgaySinh") && reader["NgaySinh"] != DBNull.Value
                    ? Convert.ToDateTime(reader["NgaySinh"])
                    : null,
                GioiTinh = HasColumn(reader, "GioiTinh") && reader["GioiTinh"] != DBNull.Value
                    ? Convert.ToInt32(reader["GioiTinh"])
                    : null,
                DiaChi = HasColumn(reader, "DiaChi") && reader["DiaChi"] != DBNull.Value
                    ? reader["DiaChi"].ToString()
                    : null,
                GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                    ? reader["GhiChu"].ToString()
                    : null
            };
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<UserAccount>> GetListUserAccountAsync(
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [dbo].[GetListUserAccount]()
            ORDER BY [UserName];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);

            var list = new List<UserAccount>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new UserAccount
                {
                    UserName = HasColumn(reader, "UserName") && reader["UserName"] != DBNull.Value
                        ? reader["UserName"].ToString()
                        : null,
                    PasswordHash = HasColumn(reader, "PasswordHash") && reader["PasswordHash"] != DBNull.Value
                        ? reader["PasswordHash"].ToString()
                        : null,
                    Status = HasColumn(reader, "Status") && reader["Status"] != DBNull.Value
                        ? Convert.ToInt32(reader["Status"])
                        : null,
                    SecurityStamp = HasColumn(reader, "SecurityStamp") && reader["SecurityStamp"] != DBNull.Value
                        ? (reader["SecurityStamp"] is Guid g ? g : Guid.Parse(reader["SecurityStamp"].ToString()!))
                        : null,
                    LastLogin = HasColumn(reader, "LastLogin") && reader["LastLogin"] != DBNull.Value
                        ? Convert.ToDateTime(reader["LastLogin"])
                        : null,
                    AccessFailedCount = HasColumn(reader, "AccessFailedCount") && reader["AccessFailedCount"] != DBNull.Value
                        ? Convert.ToInt32(reader["AccessFailedCount"])
                        : null,
                    LockoutEnd = HasColumn(reader, "LockoutEnd") && reader["LockoutEnd"] != DBNull.Value
                        ? Convert.ToDateTime(reader["LockoutEnd"])
                        : null,
                    LastFailedLoginAt = HasColumn(reader, "LastFailedLoginAt") && reader["LastFailedLoginAt"] != DBNull.Value
                        ? Convert.ToDateTime(reader["LastFailedLoginAt"])
                        : null,
                    PasswordChangedAt = HasColumn(reader, "PasswordChangedAt") && reader["PasswordChangedAt"] != DBNull.Value
                        ? Convert.ToDateTime(reader["PasswordChangedAt"])
                        : null,
                    HoTen = HasColumn(reader, "HoTen") && reader["HoTen"] != DBNull.Value
                        ? reader["HoTen"].ToString()
                        : null,
                    SoDienThoai = HasColumn(reader, "SoDienThoai") && reader["SoDienThoai"] != DBNull.Value
                        ? reader["SoDienThoai"].ToString()
                        : null,
                    Email = HasColumn(reader, "Email") && reader["Email"] != DBNull.Value
                        ? reader["Email"].ToString()
                        : null,
                    SoGiayTo = HasColumn(reader, "SoGiayTo") && reader["SoGiayTo"] != DBNull.Value
                        ? reader["SoGiayTo"].ToString()
                        : null,
                    NgaySinh = HasColumn(reader, "NgaySinh") && reader["NgaySinh"] != DBNull.Value
                        ? Convert.ToDateTime(reader["NgaySinh"])
                        : null,
                    GioiTinh = HasColumn(reader, "GioiTinh") && reader["GioiTinh"] != DBNull.Value
                        ? Convert.ToInt32(reader["GioiTinh"])
                        : null,
                    DiaChi = HasColumn(reader, "DiaChi") && reader["DiaChi"] != DBNull.Value
                        ? reader["DiaChi"].ToString()
                        : null,
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                        ? reader["GhiChu"].ToString()
                        : null
                });
            }

            return list;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public Task<Result> CreateItemUserAccountAsync(
        UserAccount item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.UserName) || string.IsNullOrWhiteSpace(item.PasswordHash))
            return Task.FromResult(Result.Fail(400, "Dữ liệu tài khoản không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : item.UserName.Trim();

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[dbo].[CreateItemUserAccount]",
            cmd =>
            {
                AddParam(cmd, "@UserName", SqlDbType.NVarChar, item.UserName.Trim(), 50);
                AddParam(cmd, "@PasswordHash", SqlDbType.NVarChar, item.PasswordHash, 500);
                AddParam(cmd, "@Status", SqlDbType.Int, item.Status);
                AddParam(cmd, "@LastLogin", SqlDbType.DateTime, item.LastLogin);
                AddParam(cmd, "@AccessFailedCount", SqlDbType.Int, item.AccessFailedCount);
                AddParam(cmd, "@LockoutEnd", SqlDbType.DateTime, item.LockoutEnd);
                AddParam(cmd, "@LastFailedLoginAt", SqlDbType.DateTime, item.LastFailedLoginAt);
                AddParam(cmd, "@PasswordChangedAt", SqlDbType.DateTime, item.PasswordChangedAt);
                AddParam(cmd, "@HoTen", SqlDbType.NVarChar, item.HoTen?.Trim(), 120);
                AddParam(cmd, "@SoDienThoai", SqlDbType.NVarChar, item.SoDienThoai?.Trim(), 20);
                AddParam(cmd, "@Email", SqlDbType.NVarChar, item.Email?.Trim(), 150);
                AddParam(cmd, "@SoGiayTo", SqlDbType.NVarChar, item.SoGiayTo?.Trim(), 30);
                AddParam(cmd, "@NgaySinh", SqlDbType.DateTime, item.NgaySinh?.Date);
                AddParam(cmd, "@GioiTinh", SqlDbType.Int, item.GioiTinh);
                AddParam(cmd, "@DiaChi", SqlDbType.NVarChar, item.DiaChi?.Trim(), -1);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemUserAccountAsync(
        UserAccount item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.UserName))
            return Task.FromResult(Result.Fail(400, "Tên đăng nhập không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : item.UserName.Trim();

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[dbo].[UpdateItemUserAccount]",
            cmd =>
            {
                AddParam(cmd, "@UserName", SqlDbType.NVarChar, item.UserName.Trim(), 50);
                AddParam(cmd, "@PasswordHash", SqlDbType.NVarChar, item.PasswordHash, 500);
                AddParam(cmd, "@Status", SqlDbType.Int, item.Status);
                AddParam(cmd, "@LastLogin", SqlDbType.DateTime, item.LastLogin);
                AddParam(cmd, "@AccessFailedCount", SqlDbType.Int, item.AccessFailedCount);
                AddParam(cmd, "@LockoutEnd", SqlDbType.DateTime, item.LockoutEnd);
                AddParam(cmd, "@LastFailedLoginAt", SqlDbType.DateTime, item.LastFailedLoginAt);
                AddParam(cmd, "@PasswordChangedAt", SqlDbType.DateTime, item.PasswordChangedAt);
                AddParam(cmd, "@HoTen", SqlDbType.NVarChar, item.HoTen?.Trim(), 120);
                AddParam(cmd, "@SoDienThoai", SqlDbType.NVarChar, item.SoDienThoai?.Trim(), 20);
                AddParam(cmd, "@Email", SqlDbType.NVarChar, item.Email?.Trim(), 150);
                AddParam(cmd, "@SoGiayTo", SqlDbType.NVarChar, item.SoGiayTo?.Trim(), 30);
                AddParam(cmd, "@NgaySinh", SqlDbType.DateTime, item.NgaySinh?.Date);
                AddParam(cmd, "@GioiTinh", SqlDbType.Int, item.GioiTinh);
                AddParam(cmd, "@DiaChi", SqlDbType.NVarChar, item.DiaChi?.Trim(), -1);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            cancellationToken: cancellationToken);
    }

    public Task<Result> PatchItemUserAccountAsync(
        string userName,
        string colName,
        string? colValue,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(colName))
            return Task.FromResult(Result.Fail(400, "Tham số cập nhật không hợp lệ."));

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[dbo].[PatchItemUserAccount]",
            cmd =>
            {
                AddParam(cmd, "@UserName", SqlDbType.NVarChar, userName.Trim(), 50);
                AddParam(cmd, "@ColName", SqlDbType.NVarChar, colName.Trim(), 128);
                AddParam(cmd, "@ColValue", SqlDbType.NVarChar, colValue ?? string.Empty, -1);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser.Trim(), 50);
            },
            transaction,
            connection,
            _logger,
            cancellationToken: cancellationToken);
    }

    public async Task<int> CountActiveAdminsAsync(
        string? excludeUserName = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [dbo].[GetListUserAccount_ActiveAdmin](@ExcludeUserName);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return 0;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(
                cmd,
                "@ExcludeUserName",
                SqlDbType.NVarChar,
                string.IsNullOrWhiteSpace(excludeUserName) ? null : excludeUserName.Trim(),
                50);

            var count = 0;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                if (HasColumn(reader, "UserName") && reader["UserName"] != DBNull.Value)
                {
                    count++;
                }
            }

            return count;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    #endregion

    #region UserRole

    public async Task<IReadOnlyList<UserRole>> GetListUserRoleAsync(
        string userName,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName)) return [];

        const string sql = """
            SELECT *
            FROM [dbo].[GetListUserRole](@UserName)
            ORDER BY [RoleName];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@UserName", SqlDbType.NVarChar, userName.Trim(), 50);

            var list = new List<UserRole>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new UserRole
                {
                    UserRoleId = HasColumn(reader, "UserRoleId") && reader["UserRoleId"] != DBNull.Value
                        ? (reader["UserRoleId"] is Guid g ? g : Guid.Parse(reader["UserRoleId"].ToString()!))
                        : null,
                    UserName = HasColumn(reader, "UserName") && reader["UserName"] != DBNull.Value
                        ? reader["UserName"].ToString()
                        : null,
                    RoleId = HasColumn(reader, "RoleId") && reader["RoleId"] != DBNull.Value
                        ? Convert.ToInt32(reader["RoleId"])
                        : null,
                    RoleName = HasColumn(reader, "RoleName") && reader["RoleName"] != DBNull.Value
                        ? reader["RoleName"].ToString()
                        : null
                });
            }

            return list;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public Task<Result> CreateItemUserRoleAsync(
        UserRole item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.UserName))
            return Task.FromResult(Result.Fail(400, "Dữ liệu phân quyền không hợp lệ."));

        var userRoleId = item.UserRoleId is null || item.UserRoleId == Guid.Empty
            ? Guid.NewGuid()
            : item.UserRoleId.Value;

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : item.UserName.Trim();

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[dbo].[CreateItemUserRole]",
            cmd =>
            {
                AddParam(cmd, "@UserRoleId", SqlDbType.UniqueIdentifier, userRoleId);
                AddParam(cmd, "@UserName", SqlDbType.NVarChar, item.UserName.Trim(), 50);
                AddParam(cmd, "@RoleId", SqlDbType.Int, item.RoleId);
                AddParam(cmd, "@RoleName", SqlDbType.NVarChar, item.RoleName?.Trim(), 255);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            cancellationToken: cancellationToken);
    }

    public Task<Result> DeleteRolesUserAccountAsync(
        string userName,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return Task.FromResult(Result.Fail(400, "Tên đăng nhập không hợp lệ."));

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[dbo].[DeleteRolesUserAccount]",
            cmd =>
            {
                AddParam(cmd, "@UserName", SqlDbType.NVarChar, userName.Trim(), 50);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser.Trim(), 50);
            },
            transaction,
            connection,
            _logger,
            cancellationToken: cancellationToken);
    }

    #endregion

    #region Role

    public async Task<IReadOnlyList<Role>> GetListRoleAsync(
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [dbo].[GetListRole]()
            ORDER BY [RoleName];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);

            var list = new List<Role>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new Role
                {
                    RoleId = HasColumn(reader, "RoleId") && reader["RoleId"] != DBNull.Value
                        ? Convert.ToInt32(reader["RoleId"])
                        : null,
                    RoleName = HasColumn(reader, "RoleName") && reader["RoleName"] != DBNull.Value
                        ? reader["RoleName"].ToString()
                        : null,
                    Status = HasColumn(reader, "Status") && reader["Status"] != DBNull.Value
                        ? Convert.ToInt32(reader["Status"])
                        : null
                });
            }

            return list;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    #endregion
}
