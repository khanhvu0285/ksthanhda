using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class CaThuNganRepository : SharedFunctions, ICaThuNganRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<CaThuNganRepository> _logger;

    public CaThuNganRepository(DbHelper dbHelper, ILogger<CaThuNganRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region CaThuNgan

    public async Task<CaThuNgan?> GetItemCaThuNganAsync(
        Guid caThuNganId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (caThuNganId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [TC].[GetItemCaThuNgan](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, caThuNganId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new CaThuNgan
            {
                CaThuNganId = HasColumn(reader, "CaThuNganId") && reader["CaThuNganId"] != DBNull.Value
                    ? (reader["CaThuNganId"] is Guid g ? g : Guid.Parse(reader["CaThuNganId"].ToString()!))
                    : null,
                NguoiDung = HasColumn(reader, "NguoiDung") && reader["NguoiDung"] != DBNull.Value
                    ? reader["NguoiDung"].ToString()
                    : null,
                ThoiGianMo = HasColumn(reader, "ThoiGianMo") && reader["ThoiGianMo"] != DBNull.Value
                    ? Convert.ToDateTime(reader["ThoiGianMo"])
                    : null,
                ThoiGianDong = HasColumn(reader, "ThoiGianDong") && reader["ThoiGianDong"] != DBNull.Value
                    ? Convert.ToDateTime(reader["ThoiGianDong"])
                    : null,
                TienDauCa = HasColumn(reader, "TienDauCa") && reader["TienDauCa"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TienDauCa"])
                    : null,
                TienMatDuKien = HasColumn(reader, "TienMatDuKien") && reader["TienMatDuKien"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TienMatDuKien"])
                    : null,
                TienMatThucTe = HasColumn(reader, "TienMatThucTe") && reader["TienMatThucTe"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TienMatThucTe"])
                    : null,
                ChenhLech = HasColumn(reader, "ChenhLech") && reader["ChenhLech"] != DBNull.Value
                    ? Convert.ToDecimal(reader["ChenhLech"])
                    : null,
                TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                    ? Convert.ToInt32(reader["TrangThai"])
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

    public async Task<IReadOnlyList<CaThuNgan>> GetListCaThuNganAsync(
        string? nguoiDung = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [TC].[GetListCaThuNgan](@NguoiDung, @TrangThai)
            ORDER BY [ThoiGianMo] DESC;
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@NguoiDung", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(nguoiDung) ? null : nguoiDung.Trim(), 50);
            AddParam(cmd, "@TrangThai", SqlDbType.Int, trangThai);

            var list = new List<CaThuNgan>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new CaThuNgan
                {
                    CaThuNganId = HasColumn(reader, "CaThuNganId") && reader["CaThuNganId"] != DBNull.Value
                        ? (reader["CaThuNganId"] is Guid g ? g : Guid.Parse(reader["CaThuNganId"].ToString()!))
                        : null,
                    NguoiDung = HasColumn(reader, "NguoiDung") && reader["NguoiDung"] != DBNull.Value
                        ? reader["NguoiDung"].ToString()
                        : null,
                    ThoiGianMo = HasColumn(reader, "ThoiGianMo") && reader["ThoiGianMo"] != DBNull.Value
                        ? Convert.ToDateTime(reader["ThoiGianMo"])
                        : null,
                    ThoiGianDong = HasColumn(reader, "ThoiGianDong") && reader["ThoiGianDong"] != DBNull.Value
                        ? Convert.ToDateTime(reader["ThoiGianDong"])
                        : null,
                    TienDauCa = HasColumn(reader, "TienDauCa") && reader["TienDauCa"] != DBNull.Value
                        ? Convert.ToDecimal(reader["TienDauCa"])
                        : null,
                    TienMatDuKien = HasColumn(reader, "TienMatDuKien") && reader["TienMatDuKien"] != DBNull.Value
                        ? Convert.ToDecimal(reader["TienMatDuKien"])
                        : null,
                    TienMatThucTe = HasColumn(reader, "TienMatThucTe") && reader["TienMatThucTe"] != DBNull.Value
                        ? Convert.ToDecimal(reader["TienMatThucTe"])
                        : null,
                    ChenhLech = HasColumn(reader, "ChenhLech") && reader["ChenhLech"] != DBNull.Value
                        ? Convert.ToDecimal(reader["ChenhLech"])
                        : null,
                    TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                        ? Convert.ToInt32(reader["TrangThai"])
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

    public Task<Result<Guid>> CreateItemCaThuNganAsync(
        CaThuNgan item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu ca thu ngân không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.CaThuNganId is null || item.CaThuNganId == Guid.Empty ? Guid.NewGuid() : item.CaThuNganId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[TC].[CreateItemCaThuNgan]",
            "@CaThuNganId",
            id,
            cmd =>
            {
                AddParam(cmd, "@NguoiDung", SqlDbType.NVarChar, item.NguoiDung?.Trim() ?? currentUser, 50);
                AddParam(cmd, "@TienDauCa", SqlDbType.Decimal, item.TienDauCa);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Bạn đang có một ca thu ngân chưa đóng.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi mở ca thu ngân.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemCaThuNganAsync(
        CaThuNgan item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.CaThuNganId is null || item.CaThuNganId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã ca thu ngân không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[TC].[UpdateItemCaThuNgan]",
            cmd =>
            {
                AddParam(cmd, "@CaThuNganId", SqlDbType.UniqueIdentifier, item.CaThuNganId.Value);
                AddParam(cmd, "@TienMatThucTe", SqlDbType.Decimal, item.TienMatThucTe);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi đóng ca thu ngân.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
