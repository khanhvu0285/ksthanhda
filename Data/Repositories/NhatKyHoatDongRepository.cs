using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class NhatKyHoatDongRepository : SharedFunctions, INhatKyHoatDongRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<NhatKyHoatDongRepository> _logger;

    public NhatKyHoatDongRepository(DbHelper dbHelper, ILogger<NhatKyHoatDongRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region NhatKyHoatDong

    public async Task<IReadOnlyList<NhatKyHoatDong>> GetListNhatKyHoatDongAsync(
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        string? tenBang = null,
        string? nguoiThucHien = null,
        string? tuKhoa = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [GS].[GetListNhatKyHoatDong](@TuNgay, @DenNgay, @TenBang, @NguoiThucHien, @TuKhoa)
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
            AddParam(cmd, "@TuNgay", SqlDbType.Date, tuNgay?.Date);
            AddParam(cmd, "@DenNgay", SqlDbType.Date, denNgay?.Date);
            AddParam(cmd, "@TenBang", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(tenBang) ? null : tenBang.Trim(), 50);
            AddParam(cmd, "@NguoiThucHien", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(nguoiThucHien) ? null : nguoiThucHien.Trim(), 50);
            AddParam(cmd, "@TuKhoa", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim(), 100);

            var list = new List<NhatKyHoatDong>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new NhatKyHoatDong
                {
                    NhatKyId = HasColumn(reader, "NhatKyId") && reader["NhatKyId"] != DBNull.Value
                        ? (reader["NhatKyId"] is Guid g ? g : Guid.Parse(reader["NhatKyId"].ToString()!))
                        : null,
                    TenBang = HasColumn(reader, "TenBang") && reader["TenBang"] != DBNull.Value
                        ? reader["TenBang"].ToString()
                        : null,
                    BanGhiId = HasColumn(reader, "BanGhiId") && reader["BanGhiId"] != DBNull.Value
                        ? (reader["BanGhiId"] is Guid bg ? bg : Guid.Parse(reader["BanGhiId"].ToString()!))
                        : null,
                    HanhDong = HasColumn(reader, "HanhDong") && reader["HanhDong"] != DBNull.Value
                        ? reader["HanhDong"].ToString()
                        : null,
                    NoiDung = HasColumn(reader, "NoiDung") && reader["NoiDung"] != DBNull.Value
                        ? reader["NoiDung"].ToString()
                        : null,
                    DuLieuCu = HasColumn(reader, "DuLieuCu") && reader["DuLieuCu"] != DBNull.Value
                        ? reader["DuLieuCu"].ToString()
                        : null,
                    DuLieuMoi = HasColumn(reader, "DuLieuMoi") && reader["DuLieuMoi"] != DBNull.Value
                        ? reader["DuLieuMoi"].ToString()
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

    public Task<Result<Guid>> CreateItemNhatKyHoatDongAsync(
        NhatKyHoatDong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu nhật ký không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.NhatKyId is null || item.NhatKyId == Guid.Empty ? Guid.NewGuid() : item.NhatKyId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[GS].[CreateItemNhatKyHoatDong]",
            "@NhatKyId",
            id,
            cmd =>
            {
                AddParam(cmd, "@TenBang", SqlDbType.NVarChar, item.TenBang?.Trim(), 50);
                AddParam(cmd, "@BanGhiId", SqlDbType.UniqueIdentifier, item.BanGhiId);
                AddParam(cmd, "@HanhDong", SqlDbType.NVarChar, item.HanhDong?.Trim(), 50);
                AddParam(cmd, "@NoiDung", SqlDbType.NVarChar, item.NoiDung?.Trim(), 1000);
                AddParam(cmd, "@DuLieuCu", SqlDbType.NVarChar, item.DuLieuCu, -1);
                AddParam(cmd, "@DuLieuMoi", SqlDbType.NVarChar, item.DuLieuMoi, -1);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi ghi nhật ký hoạt động.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
