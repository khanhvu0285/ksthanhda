using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class PhongRepository : SharedFunctions, IPhongRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<PhongRepository> _logger;

    public PhongRepository(DbHelper dbHelper, ILogger<PhongRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region Phong

    public async Task<Phong?> GetItemPhongAsync(
        string key,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;

        const string sql = """
            SELECT *
            FROM [DM].[GetItemPhong](@Key);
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

            return new Phong
            {
                PhongId = HasColumn(reader, "PhongId") && reader["PhongId"] != DBNull.Value
                    ? (reader["PhongId"] is Guid g ? g : Guid.Parse(reader["PhongId"].ToString()!))
                    : null,
                SoPhong = HasColumn(reader, "SoPhong") && reader["SoPhong"] != DBNull.Value
                    ? reader["SoPhong"].ToString()
                    : null,
                Tang = HasColumn(reader, "Tang") && reader["Tang"] != DBNull.Value
                    ? Convert.ToInt32(reader["Tang"])
                    : null,
                LoaiPhongId = HasColumn(reader, "LoaiPhongId") && reader["LoaiPhongId"] != DBNull.Value
                    ? (reader["LoaiPhongId"] is Guid lp ? lp : Guid.Parse(reader["LoaiPhongId"].ToString()!))
                    : null,
                TenLoaiPhong = HasColumn(reader, "TenLoaiPhong") && reader["TenLoaiPhong"] != DBNull.Value
                    ? reader["TenLoaiPhong"].ToString()
                    : null,
                TrangThaiPhong = HasColumn(reader, "TrangThaiPhong") && reader["TrangThaiPhong"] != DBNull.Value
                    ? Convert.ToInt32(reader["TrangThaiPhong"])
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

    public async Task<IReadOnlyList<Phong>> GetListPhongAsync(
        string? tuKhoa = null,
        Guid? loaiPhongId = null,
        int? trangThaiPhong = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [DM].[GetListPhong](@TuKhoa, @LoaiPhongId, @TrangThaiPhong)
            ORDER BY [Tang], [SoPhong];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@TuKhoa", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim(), 20);
            AddParam(cmd, "@LoaiPhongId", SqlDbType.UniqueIdentifier, loaiPhongId);
            AddParam(cmd, "@TrangThaiPhong", SqlDbType.Int, trangThaiPhong);

            var list = new List<Phong>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new Phong
                {
                    PhongId = HasColumn(reader, "PhongId") && reader["PhongId"] != DBNull.Value
                        ? (reader["PhongId"] is Guid g ? g : Guid.Parse(reader["PhongId"].ToString()!))
                        : null,
                    SoPhong = HasColumn(reader, "SoPhong") && reader["SoPhong"] != DBNull.Value
                        ? reader["SoPhong"].ToString()
                        : null,
                    Tang = HasColumn(reader, "Tang") && reader["Tang"] != DBNull.Value
                        ? Convert.ToInt32(reader["Tang"])
                        : null,
                    LoaiPhongId = HasColumn(reader, "LoaiPhongId") && reader["LoaiPhongId"] != DBNull.Value
                        ? (reader["LoaiPhongId"] is Guid lp ? lp : Guid.Parse(reader["LoaiPhongId"].ToString()!))
                        : null,
                    TenLoaiPhong = HasColumn(reader, "TenLoaiPhong") && reader["TenLoaiPhong"] != DBNull.Value
                        ? reader["TenLoaiPhong"].ToString()
                        : null,
                    GiaGio = HasColumn(reader, "GiaGio") && reader["GiaGio"] != DBNull.Value
                        ? Convert.ToDecimal(reader["GiaGio"])
                        : null,
                    GiaQuaDem = HasColumn(reader, "GiaQuaDem") && reader["GiaQuaDem"] != DBNull.Value
                        ? Convert.ToDecimal(reader["GiaQuaDem"])
                        : null,
                    GiaNgay = HasColumn(reader, "GiaNgay") && reader["GiaNgay"] != DBNull.Value
                        ? Convert.ToDecimal(reader["GiaNgay"])
                        : null,
                    TrangThaiPhong = HasColumn(reader, "TrangThaiPhong") && reader["TrangThaiPhong"] != DBNull.Value
                        ? Convert.ToInt32(reader["TrangThaiPhong"])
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

    public Task<Result<Guid>> CreateItemPhongAsync(
        Phong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.SoPhong))
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu phòng không hợp lệ."));

        var id = item.PhongId is null || item.PhongId == Guid.Empty ? Guid.NewGuid() : item.PhongId.Value;
        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[DM].[CreateItemPhong]",
            "@PhongId",
            id,
            cmd =>
            {
                AddParam(cmd, "@SoPhong", SqlDbType.NVarChar, item.SoPhong.Trim(), 20);
                AddParam(cmd, "@Tang", SqlDbType.Int, item.Tang);
                AddParam(cmd, "@LoaiPhongId", SqlDbType.UniqueIdentifier, item.LoaiPhongId);
                AddParam(cmd, "@TrangThaiPhong", SqlDbType.Int, item.TrangThaiPhong);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Số phòng tại tầng này bị trùng lặp.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo phòng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemPhongAsync(
        Phong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.PhongId is null || item.PhongId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã phòng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[UpdateItemPhong]",
            cmd =>
            {
                AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, item.PhongId.Value);
                AddParam(cmd, "@SoPhong", SqlDbType.NVarChar, item.SoPhong?.Trim(), 20);
                AddParam(cmd, "@Tang", SqlDbType.Int, item.Tang);
                AddParam(cmd, "@LoaiPhongId", SqlDbType.UniqueIdentifier, item.LoaiPhongId);
                AddParam(cmd, "@TrangThaiPhong", SqlDbType.Int, item.TrangThaiPhong);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Số phòng tại tầng này bị trùng lặp.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật phòng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> DeleteItemPhongAsync(
        Guid phongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (phongId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã phòng không hợp lệ."));

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[DeleteItemPhong]",
            cmd =>
            {
                AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, phongId);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi xóa phòng.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
