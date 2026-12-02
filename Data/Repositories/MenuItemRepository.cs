using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class MenuItemRepository : SharedFunctions, IMenuItemRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<MenuItemRepository> _logger;

    public MenuItemRepository(DbHelper dbHelper, ILogger<MenuItemRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    public async Task<MenuItem?> GetItemMenuItemAsync(
        Guid menuId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (menuId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [DM].[GetItemMenuItem](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, menuId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return MapMenuItem(reader);
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<MenuItem>> GetListMenuItemAsync(
        string? userName = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [DM].[GetListMenuItem](@UserName)
            ORDER BY [ServiceLevel], [DisplaySequence], [MenuItemName];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(
                cmd,
                "@UserName",
                SqlDbType.NVarChar,
                string.IsNullOrWhiteSpace(userName) ? null : userName.Trim(),
                50);

            var list = new List<MenuItem>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(MapMenuItem(reader));
            }

            return list;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public Task<Result> CreateItemMenuItemAsync(
        MenuItem item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.MenuItemName))
            return Task.FromResult(Result.Fail(400, "Dữ liệu menu không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[CreateItemMenuItem]",
            cmd =>
            {
                BindMenuColumns(cmd, item);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Menu đã tồn tại.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo menu.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemMenuItemAsync(
        MenuItem item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.MenuId is null || item.MenuId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã menu không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[UpdateItemMenuItem]",
            cmd =>
            {
                AddParam(cmd, "@MenuId", SqlDbType.UniqueIdentifier, item.MenuId.Value);
                BindMenuColumns(cmd, item);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Menu bị trùng lặp.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật menu.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> PatchItemMenuItemAsync(
        Guid menuId,
        string colName,
        string? colValue,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (menuId == Guid.Empty || string.IsNullOrWhiteSpace(colName))
            return Task.FromResult(Result.Fail(400, "Tham số cập nhật menu không hợp lệ."));

        var actor = !string.IsNullOrWhiteSpace(currentUser) ? currentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[PatchItemMenuItem]",
            cmd =>
            {
                AddParam(cmd, "@MenuId", SqlDbType.UniqueIdentifier, menuId);
                AddParam(cmd, "@ColName", SqlDbType.NVarChar, colName.Trim(), 128);
                AddParam(cmd, "@ColValue", SqlDbType.NVarChar, colValue ?? string.Empty, -1);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, actor, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật thuộc tính menu.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> DeleteItemMenuItemAsync(
        Guid menuId,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (menuId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã menu không hợp lệ."));

        var actor = !string.IsNullOrWhiteSpace(currentUser) ? currentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[DeleteItemMenuItem]",
            cmd =>
            {
                AddParam(cmd, "@MenuId", SqlDbType.UniqueIdentifier, menuId);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, actor, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi xóa menu.",
            cancellationToken: cancellationToken);
    }

    private static void BindMenuColumns(SqlCommand cmd, MenuItem item)
    {
        AddParam(cmd, "@MenuItemName", SqlDbType.NVarChar, item.MenuItemName?.Trim(), 100);
        AddParam(cmd, "@Description", SqlDbType.NVarChar, item.Description?.Trim(), 250);
        AddParam(cmd, "@Url", SqlDbType.NVarChar, item.Url?.Trim(), 200);
        AddParam(cmd, "@ControllerName", SqlDbType.NVarChar, item.ControllerName?.Trim(), 50);
        AddParam(cmd, "@ActionName", SqlDbType.NVarChar, item.ActionName?.Trim(), 50);
        AddParam(cmd, "@DisplaySequence", SqlDbType.SmallInt, item.DisplaySequence);
        AddParam(cmd, "@ParentMenuItemId", SqlDbType.Int, item.ParentMenuItemId);
        AddParam(cmd, "@SvgPath", SqlDbType.NVarChar, item.SvgPath?.Trim(), 1000);
        AddParam(cmd, "@Icon", SqlDbType.NVarChar, item.Icon?.Trim(), 50);
        AddParam(cmd, "@UserRole", SqlDbType.NVarChar, item.UserRole?.Trim(), 500);
        AddParam(cmd, "@ServiceType", SqlDbType.Int, item.ServiceType);
        AddParam(cmd, "@ServiceLevel", SqlDbType.Int, item.ServiceLevel);
    }

    private static MenuItem MapMenuItem(SqlDataReader reader) => new()
    {
        MenuId = GetGuidOrNull(reader, "MenuId"),
        MenuItemName = GetStringOrNull(reader, "MenuItemName"),
        Description = GetStringOrNull(reader, "Description"),
        Url = GetStringOrNull(reader, "Url"),
        ControllerName = GetStringOrNull(reader, "ControllerName"),
        ActionName = GetStringOrNull(reader, "ActionName"),
        DisplaySequence = GetShortOrNull(reader, "DisplaySequence"),
        ParentMenuItemId = GetIntOrNull(reader, "ParentMenuItemId"),
        SvgPath = GetStringOrNull(reader, "SvgPath"),
        Icon = GetStringOrNull(reader, "Icon"),
        UserRole = GetStringOrNull(reader, "UserRole"),
        ServiceType = GetIntOrNull(reader, "ServiceType"),
        ServiceLevel = GetIntOrNull(reader, "ServiceLevel")
    };

    private static Guid? GetGuidOrNull(SqlDataReader reader, string column) =>
        HasColumn(reader, column) && reader[column] != DBNull.Value
            ? (reader[column] is Guid g ? g : Guid.Parse(reader[column].ToString()!))
            : null;

    private static string? GetStringOrNull(SqlDataReader reader, string column) =>
        HasColumn(reader, column) && reader[column] != DBNull.Value
            ? reader[column].ToString()
            : null;

    private static int? GetIntOrNull(SqlDataReader reader, string column) =>
        HasColumn(reader, column) && reader[column] != DBNull.Value
            ? Convert.ToInt32(reader[column])
            : null;

    private static short? GetShortOrNull(SqlDataReader reader, string column) =>
        HasColumn(reader, column) && reader[column] != DBNull.Value
            ? Convert.ToInt16(reader[column])
            : null;
}
