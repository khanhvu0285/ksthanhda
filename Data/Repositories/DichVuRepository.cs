using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class DichVuRepository : SharedFunctions, IDichVuRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<DichVuRepository> _logger;

    public DichVuRepository(DbHelper dbHelper, ILogger<DichVuRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region DichVu

    public async Task<DichVu?> GetItemDichVuAsync(
        Guid dichVuId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (dichVuId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [DM].[GetItemDichVu](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, dichVuId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new DichVu
            {
                DichVuId = HasColumn(reader, "DichVuId") && reader["DichVuId"] != DBNull.Value
                    ? (reader["DichVuId"] is Guid g ? g : Guid.Parse(reader["DichVuId"].ToString()!))
                    : null,
                TenDichVu = HasColumn(reader, "TenDichVu") && reader["TenDichVu"] != DBNull.Value
                    ? reader["TenDichVu"].ToString()
                    : null,
                DonViTinh = HasColumn(reader, "DonViTinh") && reader["DonViTinh"] != DBNull.Value
                    ? reader["DonViTinh"].ToString()
                    : null,
                DonGia = HasColumn(reader, "DonGia") && reader["DonGia"] != DBNull.Value
                    ? Convert.ToDecimal(reader["DonGia"])
                    : null,
                NhomDichVu = HasColumn(reader, "NhomDichVu") && reader["NhomDichVu"] != DBNull.Value
                    ? Convert.ToInt32(reader["NhomDichVu"])
                    : null,
                TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                    ? Convert.ToInt32(reader["TrangThai"])
                    : null
            };
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<DichVu>> GetListDichVuAsync(
        string? tuKhoa = null,
        int? nhomDichVu = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [DM].[GetListDichVu](@TuKhoa, @NhomDichVu, @TrangThai)
            ORDER BY [NhomDichVu], [TenDichVu];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@TuKhoa", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim(), 100);
            AddParam(cmd, "@NhomDichVu", SqlDbType.Int, nhomDichVu);
            AddParam(cmd, "@TrangThai", SqlDbType.Int, trangThai);

            var list = new List<DichVu>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new DichVu
                {
                    DichVuId = HasColumn(reader, "DichVuId") && reader["DichVuId"] != DBNull.Value
                        ? (reader["DichVuId"] is Guid g ? g : Guid.Parse(reader["DichVuId"].ToString()!))
                        : null,
                    TenDichVu = HasColumn(reader, "TenDichVu") && reader["TenDichVu"] != DBNull.Value
                        ? reader["TenDichVu"].ToString()
                        : null,
                    DonViTinh = HasColumn(reader, "DonViTinh") && reader["DonViTinh"] != DBNull.Value
                        ? reader["DonViTinh"].ToString()
                        : null,
                    DonGia = HasColumn(reader, "DonGia") && reader["DonGia"] != DBNull.Value
                        ? Convert.ToDecimal(reader["DonGia"])
                        : null,
                    NhomDichVu = HasColumn(reader, "NhomDichVu") && reader["NhomDichVu"] != DBNull.Value
                        ? Convert.ToInt32(reader["NhomDichVu"])
                        : null,
                    TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                        ? Convert.ToInt32(reader["TrangThai"])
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

    public Task<Result<Guid>> CreateItemDichVuAsync(
        DichVu item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.TenDichVu))
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu dịch vụ không hợp lệ."));

        var id = item.DichVuId is null || item.DichVuId == Guid.Empty ? Guid.NewGuid() : item.DichVuId.Value;
        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[DM].[CreateItemDichVu]",
            "@DichVuId",
            id,
            cmd =>
            {
                AddParam(cmd, "@TenDichVu", SqlDbType.NVarChar, item.TenDichVu.Trim(), 100);
                AddParam(cmd, "@DonViTinh", SqlDbType.NVarChar, item.DonViTinh?.Trim(), 30);
                AddParam(cmd, "@DonGia", SqlDbType.Decimal, item.DonGia);
                AddParam(cmd, "@NhomDichVu", SqlDbType.Int, item.NhomDichVu);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Tên dịch vụ bị trùng lặp.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo dịch vụ.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemDichVuAsync(
        DichVu item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.DichVuId is null || item.DichVuId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã dịch vụ không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[UpdateItemDichVu]",
            cmd =>
            {
                AddParam(cmd, "@DichVuId", SqlDbType.UniqueIdentifier, item.DichVuId.Value);
                AddParam(cmd, "@TenDichVu", SqlDbType.NVarChar, item.TenDichVu?.Trim(), 100);
                AddParam(cmd, "@DonViTinh", SqlDbType.NVarChar, item.DonViTinh?.Trim(), 30);
                AddParam(cmd, "@DonGia", SqlDbType.Decimal, item.DonGia);
                AddParam(cmd, "@NhomDichVu", SqlDbType.Int, item.NhomDichVu);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Tên dịch vụ bị trùng lặp.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật dịch vụ.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> DeleteItemDichVuAsync(
        Guid dichVuId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (dichVuId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã dịch vụ không hợp lệ."));

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[DeleteItemDichVu]",
            cmd =>
            {
                AddParam(cmd, "@DichVuId", SqlDbType.UniqueIdentifier, dichVuId);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi xóa dịch vụ.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
