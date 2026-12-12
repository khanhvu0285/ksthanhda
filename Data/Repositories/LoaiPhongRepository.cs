using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class LoaiPhongRepository : SharedFunctions, ILoaiPhongRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<LoaiPhongRepository> _logger;

    public LoaiPhongRepository(DbHelper dbHelper, ILogger<LoaiPhongRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region LoaiPhong

    public async Task<LoaiPhong?> GetItemLoaiPhongAsync(
        Guid loaiPhongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (loaiPhongId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [DM].[GetItemLoaiPhong](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, loaiPhongId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new LoaiPhong
            {
                LoaiPhongId = HasColumn(reader, "LoaiPhongId") && reader["LoaiPhongId"] != DBNull.Value
                    ? (reader["LoaiPhongId"] is Guid g ? g : Guid.Parse(reader["LoaiPhongId"].ToString()!))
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
                GiaPhuThuQuaGio = HasColumn(reader, "GiaPhuThuQuaGio") && reader["GiaPhuThuQuaGio"] != DBNull.Value
                    ? Convert.ToDecimal(reader["GiaPhuThuQuaGio"])
                    : null,
                Gia1Phan3QuaDem = HasColumn(reader, "Gia1Phan3QuaDem") && reader["Gia1Phan3QuaDem"] != DBNull.Value
                    ? Convert.ToDecimal(reader["Gia1Phan3QuaDem"])
                    : null,
                Gia1Phan2QuaDem = HasColumn(reader, "Gia1Phan2QuaDem") && reader["Gia1Phan2QuaDem"] != DBNull.Value
                    ? Convert.ToDecimal(reader["Gia1Phan2QuaDem"])
                    : null,
                SoKhachToiDa = HasColumn(reader, "SoKhachToiDa") && reader["SoKhachToiDa"] != DBNull.Value
                    ? Convert.ToInt32(reader["SoKhachToiDa"])
                    : null,
                MoTa = HasColumn(reader, "MoTa") && reader["MoTa"] != DBNull.Value
                    ? reader["MoTa"].ToString()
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

    public async Task<IReadOnlyList<LoaiPhong>> GetListLoaiPhongAsync(
        string? tuKhoa = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [DM].[GetListLoaiPhong](@TuKhoa, @TrangThai)
            ORDER BY [TenLoaiPhong];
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
            AddParam(cmd, "@TrangThai", SqlDbType.Int, trangThai);

            var list = new List<LoaiPhong>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new LoaiPhong
                {
                    LoaiPhongId = HasColumn(reader, "LoaiPhongId") && reader["LoaiPhongId"] != DBNull.Value
                        ? (reader["LoaiPhongId"] is Guid g ? g : Guid.Parse(reader["LoaiPhongId"].ToString()!))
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
                    GiaPhuThuQuaGio = HasColumn(reader, "GiaPhuThuQuaGio") && reader["GiaPhuThuQuaGio"] != DBNull.Value
                        ? Convert.ToDecimal(reader["GiaPhuThuQuaGio"])
                        : null,
                    Gia1Phan3QuaDem = HasColumn(reader, "Gia1Phan3QuaDem") && reader["Gia1Phan3QuaDem"] != DBNull.Value
                        ? Convert.ToDecimal(reader["Gia1Phan3QuaDem"])
                        : null,
                    Gia1Phan2QuaDem = HasColumn(reader, "Gia1Phan2QuaDem") && reader["Gia1Phan2QuaDem"] != DBNull.Value
                        ? Convert.ToDecimal(reader["Gia1Phan2QuaDem"])
                        : null,
                    SoKhachToiDa = HasColumn(reader, "SoKhachToiDa") && reader["SoKhachToiDa"] != DBNull.Value
                        ? Convert.ToInt32(reader["SoKhachToiDa"])
                        : null,
                    MoTa = HasColumn(reader, "MoTa") && reader["MoTa"] != DBNull.Value
                        ? reader["MoTa"].ToString()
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

    public Task<Result<Guid>> CreateItemLoaiPhongAsync(
        LoaiPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.TenLoaiPhong))
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu loại phòng không hợp lệ."));

        var id = item.LoaiPhongId is null || item.LoaiPhongId == Guid.Empty ? Guid.NewGuid() : item.LoaiPhongId.Value;
        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[DM].[CreateItemLoaiPhong]",
            "@LoaiPhongId",
            id,
            cmd =>
            {
                AddParam(cmd, "@TenLoaiPhong", SqlDbType.NVarChar, item.TenLoaiPhong.Trim(), 100);
                AddParam(cmd, "@GiaGio", SqlDbType.Decimal, item.GiaGio);
                AddParam(cmd, "@GiaQuaDem", SqlDbType.Decimal, item.GiaQuaDem);
                AddParam(cmd, "@GiaNgay", SqlDbType.Decimal, item.GiaNgay);
                AddParam(cmd, "@GiaPhuThuQuaGio", SqlDbType.Decimal, item.GiaPhuThuQuaGio);
                AddParam(cmd, "@Gia1Phan3QuaDem", SqlDbType.Decimal, item.Gia1Phan3QuaDem);
                AddParam(cmd, "@Gia1Phan2QuaDem", SqlDbType.Decimal, item.Gia1Phan2QuaDem);
                AddParam(cmd, "@SoKhachToiDa", SqlDbType.Int, item.SoKhachToiDa);
                AddParam(cmd, "@MoTa", SqlDbType.NVarChar, item.MoTa?.Trim(), 500);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Tên loại phòng bị trùng lặp.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo loại phòng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemLoaiPhongAsync(
        LoaiPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.LoaiPhongId is null || item.LoaiPhongId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã loại phòng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[UpdateItemLoaiPhong]",
            cmd =>
            {
                AddParam(cmd, "@LoaiPhongId", SqlDbType.UniqueIdentifier, item.LoaiPhongId.Value);
                AddParam(cmd, "@TenLoaiPhong", SqlDbType.NVarChar, item.TenLoaiPhong?.Trim(), 100);
                AddParam(cmd, "@GiaGio", SqlDbType.Decimal, item.GiaGio);
                AddParam(cmd, "@GiaQuaDem", SqlDbType.Decimal, item.GiaQuaDem);
                AddParam(cmd, "@GiaNgay", SqlDbType.Decimal, item.GiaNgay);
                AddParam(cmd, "@GiaPhuThuQuaGio", SqlDbType.Decimal, item.GiaPhuThuQuaGio);
                AddParam(cmd, "@Gia1Phan3QuaDem", SqlDbType.Decimal, item.Gia1Phan3QuaDem);
                AddParam(cmd, "@Gia1Phan2QuaDem", SqlDbType.Decimal, item.Gia1Phan2QuaDem);
                AddParam(cmd, "@SoKhachToiDa", SqlDbType.Int, item.SoKhachToiDa);
                AddParam(cmd, "@MoTa", SqlDbType.NVarChar, item.MoTa?.Trim(), 500);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Tên loại phòng bị trùng lặp.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật loại phòng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> DeleteItemLoaiPhongAsync(
        Guid loaiPhongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (loaiPhongId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã loại phòng không hợp lệ."));

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DM].[DeleteItemLoaiPhong]",
            cmd =>
            {
                AddParam(cmd, "@LoaiPhongId", SqlDbType.UniqueIdentifier, loaiPhongId);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi xóa loại phòng.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
