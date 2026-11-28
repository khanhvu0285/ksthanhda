using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class CanhBaoDoiSoatRepository : SharedFunctions, ICanhBaoDoiSoatRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<CanhBaoDoiSoatRepository> _logger;

    public CanhBaoDoiSoatRepository(DbHelper dbHelper, ILogger<CanhBaoDoiSoatRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region CanhBaoDoiSoat

    public async Task<CanhBaoDoiSoat?> GetItemCanhBaoDoiSoatAsync(
        Guid canhBaoId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (canhBaoId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [GS].[GetItemCanhBaoDoiSoat](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, canhBaoId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new CanhBaoDoiSoat
            {
                CanhBaoId = HasColumn(reader, "CanhBaoId") && reader["CanhBaoId"] != DBNull.Value
                    ? (reader["CanhBaoId"] is Guid g1 ? g1 : Guid.Parse(reader["CanhBaoId"].ToString()!))
                    : null,
                PhongId = HasColumn(reader, "PhongId") && reader["PhongId"] != DBNull.Value
                    ? (reader["PhongId"] is Guid g2 ? g2 : Guid.Parse(reader["PhongId"].ToString()!))
                    : null,
                SoPhong = HasColumn(reader, "SoPhong") && reader["SoPhong"] != DBNull.Value
                    ? reader["SoPhong"].ToString()
                    : null,
                Tang = HasColumn(reader, "Tang") && reader["Tang"] != DBNull.Value
                    ? Convert.ToInt32(reader["Tang"])
                    : null,
                LoaiCanhBao = HasColumn(reader, "LoaiCanhBao") && reader["LoaiCanhBao"] != DBNull.Value
                    ? Convert.ToInt32(reader["LoaiCanhBao"])
                    : null,
                MucDo = HasColumn(reader, "MucDo") && reader["MucDo"] != DBNull.Value
                    ? Convert.ToInt32(reader["MucDo"])
                    : null,
                MoTa = HasColumn(reader, "MoTa") && reader["MoTa"] != DBNull.Value
                    ? reader["MoTa"].ToString()
                    : null,
                TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                    ? Convert.ToInt32(reader["TrangThai"])
                    : null,
                GhiChuXuLy = HasColumn(reader, "GhiChuXuLy") && reader["GhiChuXuLy"] != DBNull.Value
                    ? reader["GhiChuXuLy"].ToString()
                    : null,
                NguoiBao = HasColumn(reader, "NguoiBao") && reader["NguoiBao"] != DBNull.Value
                    ? reader["NguoiBao"].ToString()
                    : null,
                ThoiGianPhatHien = HasColumn(reader, "ThoiGianPhatHien") && reader["ThoiGianPhatHien"] != DBNull.Value
                    ? Convert.ToDateTime(reader["ThoiGianPhatHien"])
                    : null,
                NguoiXuLy = HasColumn(reader, "NguoiXuLy") && reader["NguoiXuLy"] != DBNull.Value
                    ? reader["NguoiXuLy"].ToString()
                    : null,
                ThoiGianXuLy = HasColumn(reader, "ThoiGianXuLy") && reader["ThoiGianXuLy"] != DBNull.Value
                    ? Convert.ToDateTime(reader["ThoiGianXuLy"])
                    : null
            };
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<CanhBaoDoiSoat>> GetListCanhBaoDoiSoatAsync(
        Guid? phongId = null,
        int? loaiCanhBao = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [GS].[GetListCanhBaoDoiSoat](@PhongId, @LoaiCanhBao, @TrangThai)
            ORDER BY [TrangThai] ASC, [MucDo] DESC, [ThoiGianPhatHien] DESC;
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
            AddParam(cmd, "@LoaiCanhBao", SqlDbType.Int, loaiCanhBao);
            AddParam(cmd, "@TrangThai", SqlDbType.Int, trangThai);

            var list = new List<CanhBaoDoiSoat>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new CanhBaoDoiSoat
                {
                    CanhBaoId = HasColumn(reader, "CanhBaoId") && reader["CanhBaoId"] != DBNull.Value
                        ? (reader["CanhBaoId"] is Guid g1 ? g1 : Guid.Parse(reader["CanhBaoId"].ToString()!))
                        : null,
                    PhongId = HasColumn(reader, "PhongId") && reader["PhongId"] != DBNull.Value
                        ? (reader["PhongId"] is Guid g2 ? g2 : Guid.Parse(reader["PhongId"].ToString()!))
                        : null,
                    SoPhong = HasColumn(reader, "SoPhong") && reader["SoPhong"] != DBNull.Value
                        ? reader["SoPhong"].ToString()
                        : null,
                    Tang = HasColumn(reader, "Tang") && reader["Tang"] != DBNull.Value
                        ? Convert.ToInt32(reader["Tang"])
                        : null,
                    LoaiCanhBao = HasColumn(reader, "LoaiCanhBao") && reader["LoaiCanhBao"] != DBNull.Value
                        ? Convert.ToInt32(reader["LoaiCanhBao"])
                        : null,
                    MucDo = HasColumn(reader, "MucDo") && reader["MucDo"] != DBNull.Value
                        ? Convert.ToInt32(reader["MucDo"])
                        : null,
                    MoTa = HasColumn(reader, "MoTa") && reader["MoTa"] != DBNull.Value
                        ? reader["MoTa"].ToString()
                        : null,
                    TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                        ? Convert.ToInt32(reader["TrangThai"])
                        : null,
                    GhiChuXuLy = HasColumn(reader, "GhiChuXuLy") && reader["GhiChuXuLy"] != DBNull.Value
                        ? reader["GhiChuXuLy"].ToString()
                        : null,
                    NguoiBao = HasColumn(reader, "NguoiBao") && reader["NguoiBao"] != DBNull.Value
                        ? reader["NguoiBao"].ToString()
                        : null,
                    ThoiGianPhatHien = HasColumn(reader, "ThoiGianPhatHien") && reader["ThoiGianPhatHien"] != DBNull.Value
                        ? Convert.ToDateTime(reader["ThoiGianPhatHien"])
                        : null,
                    NguoiXuLy = HasColumn(reader, "NguoiXuLy") && reader["NguoiXuLy"] != DBNull.Value
                        ? reader["NguoiXuLy"].ToString()
                        : null,
                    ThoiGianXuLy = HasColumn(reader, "ThoiGianXuLy") && reader["ThoiGianXuLy"] != DBNull.Value
                        ? Convert.ToDateTime(reader["ThoiGianXuLy"])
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

    public Task<Result<Guid>> CreateItemCanhBaoDoiSoatAsync(
        CanhBaoDoiSoat item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.PhongId is null || item.PhongId == Guid.Empty || string.IsNullOrWhiteSpace(item.MoTa))
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu cảnh báo đối soát không hợp lệ."));

        var id = item.CanhBaoId is null || item.CanhBaoId == Guid.Empty ? Guid.NewGuid() : item.CanhBaoId.Value;
        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser)
            ? item.CurrentUser.Trim()
            : (!string.IsNullOrWhiteSpace(item.CreateBy) ? item.CreateBy.Trim() : "system");

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[GS].[CreateItemCanhBaoDoiSoat]",
            "@CanhBaoId",
            id,
            cmd =>
            {
                AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, item.PhongId.Value);
                AddParam(cmd, "@LoaiCanhBao", SqlDbType.Int, item.LoaiCanhBao ?? (int)LoaiCanhBaoDoiSoatEnum.UnexpectedOccupancy);
                AddParam(cmd, "@MucDo", SqlDbType.Int, item.MucDo ?? (int)MucDoCanhBaoEnum.TrungBinh);
                AddParam(cmd, "@MoTa", SqlDbType.NVarChar, item.MoTa.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo cảnh báo đối soát.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemCanhBaoDoiSoatAsync(
        CanhBaoDoiSoat item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.CanhBaoId is null || item.CanhBaoId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã cảnh báo đối soát không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser)
            ? item.CurrentUser.Trim()
            : (!string.IsNullOrWhiteSpace(item.ModifyBy) ? item.ModifyBy.Trim() : "system");

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[GS].[UpdateItemCanhBaoDoiSoat]",
            cmd =>
            {
                AddParam(cmd, "@CanhBaoId", SqlDbType.UniqueIdentifier, item.CanhBaoId.Value);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@GhiChuXuLy", SqlDbType.NVarChar, item.GhiChuXuLy?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật cảnh báo đối soát.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
