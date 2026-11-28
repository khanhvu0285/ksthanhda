using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class LichSuTrangThaiPhongRepository : SharedFunctions, ILichSuTrangThaiPhongRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<LichSuTrangThaiPhongRepository> _logger;

    public LichSuTrangThaiPhongRepository(DbHelper dbHelper, ILogger<LichSuTrangThaiPhongRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region LichSuTrangThaiPhong

    public async Task<LichSuTrangThaiPhong?> GetItemLichSuTrangThaiPhongAsync(
        Guid lichSuId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (lichSuId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [LT].[GetItemLichSuTrangThaiPhong](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, lichSuId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new LichSuTrangThaiPhong
            {
                LichSuId = HasColumn(reader, "LichSuId") && reader["LichSuId"] != DBNull.Value
                    ? (reader["LichSuId"] is Guid g ? g : Guid.Parse(reader["LichSuId"].ToString()!))
                    : null,
                PhongId = HasColumn(reader, "PhongId") && reader["PhongId"] != DBNull.Value
                    ? (reader["PhongId"] is Guid p ? p : Guid.Parse(reader["PhongId"].ToString()!))
                    : null,
                SoPhong = HasColumn(reader, "SoPhong") && reader["SoPhong"] != DBNull.Value
                    ? reader["SoPhong"].ToString()
                    : null,
                Tang = HasColumn(reader, "Tang") && reader["Tang"] != DBNull.Value
                    ? Convert.ToInt32(reader["Tang"])
                    : null,
                TuTrangThai = HasColumn(reader, "TuTrangThai") && reader["TuTrangThai"] != DBNull.Value
                    ? Convert.ToInt32(reader["TuTrangThai"])
                    : null,
                DenTrangThai = HasColumn(reader, "DenTrangThai") && reader["DenTrangThai"] != DBNull.Value
                    ? Convert.ToInt32(reader["DenTrangThai"])
                    : null,
                HanhDongNguon = HasColumn(reader, "HanhDongNguon") && reader["HanhDongNguon"] != DBNull.Value
                    ? reader["HanhDongNguon"].ToString()
                    : null,
                LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                    ? (reader["LuuTruId"] is Guid lt ? lt : Guid.Parse(reader["LuuTruId"].ToString()!))
                    : null,
                DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                    ? (reader["DatPhongId"] is Guid dp ? dp : Guid.Parse(reader["DatPhongId"].ToString()!))
                    : null,
                GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                    ? reader["GhiChu"].ToString()
                    : null,
                CreateBy = HasColumn(reader, "CreateBy") && reader["CreateBy"] != DBNull.Value
                    ? reader["CreateBy"].ToString()
                    : null,
                CreateDate = HasColumn(reader, "CreateDate") && reader["CreateDate"] != DBNull.Value
                    ? Convert.ToDateTime(reader["CreateDate"])
                    : null
            };
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<LichSuTrangThaiPhong>> GetListLichSuTrangThaiPhongAsync(
        Guid? phongId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [LT].[GetListLichSuTrangThaiPhong](@PhongId)
            ORDER BY [CreateDate] DESC;
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, phongId);

            var list = new List<LichSuTrangThaiPhong>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new LichSuTrangThaiPhong
                {
                    LichSuId = HasColumn(reader, "LichSuId") && reader["LichSuId"] != DBNull.Value
                        ? (reader["LichSuId"] is Guid g ? g : Guid.Parse(reader["LichSuId"].ToString()!))
                        : null,
                    PhongId = HasColumn(reader, "PhongId") && reader["PhongId"] != DBNull.Value
                        ? (reader["PhongId"] is Guid p ? p : Guid.Parse(reader["PhongId"].ToString()!))
                        : null,
                    SoPhong = HasColumn(reader, "SoPhong") && reader["SoPhong"] != DBNull.Value
                        ? reader["SoPhong"].ToString()
                        : null,
                    Tang = HasColumn(reader, "Tang") && reader["Tang"] != DBNull.Value
                        ? Convert.ToInt32(reader["Tang"])
                        : null,
                    TuTrangThai = HasColumn(reader, "TuTrangThai") && reader["TuTrangThai"] != DBNull.Value
                        ? Convert.ToInt32(reader["TuTrangThai"])
                        : null,
                    DenTrangThai = HasColumn(reader, "DenTrangThai") && reader["DenTrangThai"] != DBNull.Value
                        ? Convert.ToInt32(reader["DenTrangThai"])
                        : null,
                    HanhDongNguon = HasColumn(reader, "HanhDongNguon") && reader["HanhDongNguon"] != DBNull.Value
                        ? reader["HanhDongNguon"].ToString()
                        : null,
                    LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                        ? (reader["LuuTruId"] is Guid lt ? lt : Guid.Parse(reader["LuuTruId"].ToString()!))
                        : null,
                    DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                        ? (reader["DatPhongId"] is Guid dp ? dp : Guid.Parse(reader["DatPhongId"].ToString()!))
                        : null,
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                        ? reader["GhiChu"].ToString()
                        : null,
                    CreateBy = HasColumn(reader, "CreateBy") && reader["CreateBy"] != DBNull.Value
                        ? reader["CreateBy"].ToString()
                        : null,
                    CreateDate = HasColumn(reader, "CreateDate") && reader["CreateDate"] != DBNull.Value
                        ? Convert.ToDateTime(reader["CreateDate"])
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

    public Task<Result<Guid>> CreateItemLichSuTrangThaiPhongAsync(
        LichSuTrangThaiPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.PhongId is null || item.PhongId == Guid.Empty)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu lịch sử trạng thái phòng không hợp lệ."));

        var id = item.LichSuId is null || item.LichSuId == Guid.Empty ? Guid.NewGuid() : item.LichSuId.Value;
        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[LT].[CreateItemLichSuTrangThaiPhong]",
            "@LichSuId",
            id,
            cmd =>
            {
                AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, item.PhongId.Value);
                AddParam(cmd, "@TuTrangThai", SqlDbType.Int, item.TuTrangThai);
                AddParam(cmd, "@DenTrangThai", SqlDbType.Int, item.DenTrangThai);
                AddParam(cmd, "@HanhDongNguon", SqlDbType.NVarChar, item.HanhDongNguon, 50);
                AddParam(cmd, "@LuuTruId", SqlDbType.UniqueIdentifier, item.LuuTruId);
                AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, item.DatPhongId);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi ghi lịch sử trạng thái phòng.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
