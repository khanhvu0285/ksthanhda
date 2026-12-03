using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class KhachHangRepository : SharedFunctions, IKhachHangRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<KhachHangRepository> _logger;

    public KhachHangRepository(DbHelper dbHelper, ILogger<KhachHangRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region KhachHang

    public async Task<KhachHang?> GetItemKhachHangAsync(
        Guid khachHangId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (khachHangId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [DP].[GetItemKhachHang](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, khachHangId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new KhachHang
            {
                KhachHangId = HasColumn(reader, "KhachHangId") && reader["KhachHangId"] != DBNull.Value
                    ? (reader["KhachHangId"] is Guid g ? g : Guid.Parse(reader["KhachHangId"].ToString()!))
                    : null,
                HoTen = HasColumn(reader, "HoTen") && reader["HoTen"] != DBNull.Value
                    ? reader["HoTen"].ToString()
                    : null,
                NgaySinh = HasColumn(reader, "NgaySinh") && reader["NgaySinh"] != DBNull.Value
                    ? Convert.ToDateTime(reader["NgaySinh"])
                    : null,
                SoDienThoai = HasColumn(reader, "SoDienThoai") && reader["SoDienThoai"] != DBNull.Value
                    ? reader["SoDienThoai"].ToString()
                    : null,
                SoGiayTo = HasColumn(reader, "SoGiayTo") && reader["SoGiayTo"] != DBNull.Value
                    ? reader["SoGiayTo"].ToString()
                    : null,
                GioiTinh = HasColumn(reader, "GioiTinh") && reader["GioiTinh"] != DBNull.Value
                    ? Convert.ToInt32(reader["GioiTinh"])
                    : null,
                QuocTich = HasColumn(reader, "QuocTich") && reader["QuocTich"] != DBNull.Value
                    ? reader["QuocTich"].ToString()
                    : null,
                DiaChi = HasColumn(reader, "DiaChi") && reader["DiaChi"] != DBNull.Value
                    ? reader["DiaChi"].ToString()
                    : null,
                CccdMatTruoc = HasColumn(reader, "CccdMatTruoc") && reader["CccdMatTruoc"] != DBNull.Value
                    ? (byte[])reader["CccdMatTruoc"]
                    : null,
                CccdMatSau = HasColumn(reader, "CccdMatSau") && reader["CccdMatSau"] != DBNull.Value
                    ? (byte[])reader["CccdMatSau"]
                    : null,
                CoCccdMatTruoc = HasColumn(reader, "CoCccdMatTruoc") && reader["CoCccdMatTruoc"] != DBNull.Value
                    && Convert.ToBoolean(reader["CoCccdMatTruoc"]),
                CoCccdMatSau = HasColumn(reader, "CoCccdMatSau") && reader["CoCccdMatSau"] != DBNull.Value
                    && Convert.ToBoolean(reader["CoCccdMatSau"]),
                GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                    ? reader["GhiChu"].ToString()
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

    public async Task<IReadOnlyList<KhachHang>> GetListKhachHangAsync(
        string? tuKhoa = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [DP].[GetListKhachHang](@TuKhoa, @TrangThai)
            ORDER BY [HoTen];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@TuKhoa", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim(), 120);
            AddParam(cmd, "@TrangThai", SqlDbType.Int, trangThai);

            var list = new List<KhachHang>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new KhachHang
                {
                    KhachHangId = HasColumn(reader, "KhachHangId") && reader["KhachHangId"] != DBNull.Value
                        ? (reader["KhachHangId"] is Guid g ? g : Guid.Parse(reader["KhachHangId"].ToString()!))
                        : null,
                    HoTen = HasColumn(reader, "HoTen") && reader["HoTen"] != DBNull.Value
                        ? reader["HoTen"].ToString()
                        : null,
                    NgaySinh = HasColumn(reader, "NgaySinh") && reader["NgaySinh"] != DBNull.Value
                        ? Convert.ToDateTime(reader["NgaySinh"])
                        : null,
                    SoDienThoai = HasColumn(reader, "SoDienThoai") && reader["SoDienThoai"] != DBNull.Value
                        ? reader["SoDienThoai"].ToString()
                        : null,
                    SoGiayTo = HasColumn(reader, "SoGiayTo") && reader["SoGiayTo"] != DBNull.Value
                        ? reader["SoGiayTo"].ToString()
                        : null,
                    GioiTinh = HasColumn(reader, "GioiTinh") && reader["GioiTinh"] != DBNull.Value
                        ? Convert.ToInt32(reader["GioiTinh"])
                        : null,
                    QuocTich = HasColumn(reader, "QuocTich") && reader["QuocTich"] != DBNull.Value
                        ? reader["QuocTich"].ToString()
                        : null,
                    DiaChi = HasColumn(reader, "DiaChi") && reader["DiaChi"] != DBNull.Value
                        ? reader["DiaChi"].ToString()
                        : null,
                    CoCccdMatTruoc = HasColumn(reader, "CoCccdMatTruoc") && reader["CoCccdMatTruoc"] != DBNull.Value
                        && Convert.ToBoolean(reader["CoCccdMatTruoc"]),
                    CoCccdMatSau = HasColumn(reader, "CoCccdMatSau") && reader["CoCccdMatSau"] != DBNull.Value
                        && Convert.ToBoolean(reader["CoCccdMatSau"]),
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                        ? reader["GhiChu"].ToString()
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

    public Task<Result<Guid>> CreateItemKhachHangAsync(
        KhachHang item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.HoTen))
            return Task.FromResult(Result<Guid>.Fail(400, "Vui lòng nhập họ tên khách hàng."));

        var id = item.KhachHangId is null || item.KhachHangId == Guid.Empty ? Guid.NewGuid() : item.KhachHangId.Value;
        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[DP].[CreateItemKhachHang]",
            "@KhachHangId",
            id,
            cmd =>
            {
                AddParam(cmd, "@HoTen", SqlDbType.NVarChar, item.HoTen.Trim(), 120);
                AddParam(cmd, "@NgaySinh", SqlDbType.DateTime, item.NgaySinh?.Date);
                AddParam(cmd, "@SoDienThoai", SqlDbType.NVarChar, item.SoDienThoai?.Trim(), 20);
                AddParam(cmd, "@SoGiayTo", SqlDbType.NVarChar, item.SoGiayTo?.Trim(), 30);
                AddParam(cmd, "@GioiTinh", SqlDbType.Int, item.GioiTinh);
                AddParam(cmd, "@QuocTich", SqlDbType.NVarChar, item.QuocTich?.Trim(), 60);
                AddParam(cmd, "@DiaChi", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(item.DiaChi) ? null : item.DiaChi.Trim(), -1);
                AddParam(cmd, "@CccdMatTruoc", SqlDbType.VarBinary, item.CccdMatTruoc, -1);
                AddParam(cmd, "@CccdMatSau", SqlDbType.VarBinary, item.CccdMatSau, -1);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo khách hàng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemKhachHangAsync(
        KhachHang item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.KhachHangId is null || item.KhachHangId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã khách hàng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DP].[UpdateItemKhachHang]",
            cmd =>
            {
                AddParam(cmd, "@KhachHangId", SqlDbType.UniqueIdentifier, item.KhachHangId.Value);
                AddParam(cmd, "@HoTen", SqlDbType.NVarChar, item.HoTen?.Trim(), 120);
                AddParam(cmd, "@NgaySinh", SqlDbType.DateTime, item.NgaySinh?.Date);
                AddParam(cmd, "@SoDienThoai", SqlDbType.NVarChar, item.SoDienThoai?.Trim(), 20);
                AddParam(cmd, "@SoGiayTo", SqlDbType.NVarChar, item.SoGiayTo?.Trim(), 30);
                AddParam(cmd, "@GioiTinh", SqlDbType.Int, item.GioiTinh);
                AddParam(cmd, "@QuocTich", SqlDbType.NVarChar, item.QuocTich?.Trim(), 60);
                AddParam(cmd, "@DiaChi", SqlDbType.NVarChar, item.DiaChi?.Trim(), -1);
                AddParam(cmd, "@CccdMatTruoc", SqlDbType.VarBinary, item.CccdMatTruoc, -1);
                AddParam(cmd, "@CccdMatSau", SqlDbType.VarBinary, item.CccdMatSau, -1);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật khách hàng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> DeleteItemKhachHangAsync(
        Guid khachHangId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (khachHangId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã khách hàng không hợp lệ."));

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DP].[DeleteItemKhachHang]",
            cmd =>
            {
                AddParam(cmd, "@KhachHangId", SqlDbType.UniqueIdentifier, khachHangId);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi xóa khách hàng.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
