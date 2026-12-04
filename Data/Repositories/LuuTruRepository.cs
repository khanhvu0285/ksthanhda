using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class LuuTruRepository : SharedFunctions, ILuuTruRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<LuuTruRepository> _logger;

    public LuuTruRepository(DbHelper dbHelper, ILogger<LuuTruRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region LuuTru

    public async Task<LuuTru?> GetItemLuuTruAsync(
        Guid luuTruId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (luuTruId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [LT].[GetItemLuuTru](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, luuTruId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new LuuTru
            {
                LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                    ? (reader["LuuTruId"] is Guid g ? g : Guid.Parse(reader["LuuTruId"].ToString()!))
                    : null,
                DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                    ? (reader["DatPhongId"] is Guid dp ? dp : Guid.Parse(reader["DatPhongId"].ToString()!))
                    : null,
                MaDatPhong = HasColumn(reader, "MaDatPhong") && reader["MaDatPhong"] != DBNull.Value
                    ? reader["MaDatPhong"].ToString()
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
                TenLoaiPhong = HasColumn(reader, "TenLoaiPhong") && reader["TenLoaiPhong"] != DBNull.Value
                    ? reader["TenLoaiPhong"].ToString()
                    : null,
                KhachHangId = HasColumn(reader, "KhachHangId") && reader["KhachHangId"] != DBNull.Value
                    ? (reader["KhachHangId"] is Guid kh ? kh : Guid.Parse(reader["KhachHangId"].ToString()!))
                    : null,
                TenKhachHang = HasColumn(reader, "TenKhachHang") && reader["TenKhachHang"] != DBNull.Value
                    ? reader["TenKhachHang"].ToString()
                    : null,
                SoDienThoai = HasColumn(reader, "SoDienThoai") && reader["SoDienThoai"] != DBNull.Value
                    ? reader["SoDienThoai"].ToString()
                    : null,
                HinhThucThue = HasColumn(reader, "HinhThucThue") && reader["HinhThucThue"] != DBNull.Value
                    ? Convert.ToInt32(reader["HinhThucThue"])
                    : null,
                DonGiaApDung = HasColumn(reader, "DonGiaApDung") && reader["DonGiaApDung"] != DBNull.Value
                    ? Convert.ToDecimal(reader["DonGiaApDung"])
                    : null,
                GioNhanPhong = HasColumn(reader, "GioNhanPhong") && reader["GioNhanPhong"] != DBNull.Value
                    ? Convert.ToDateTime(reader["GioNhanPhong"])
                    : null,
                GioTraDuKien = HasColumn(reader, "GioTraDuKien") && reader["GioTraDuKien"] != DBNull.Value
                    ? Convert.ToDateTime(reader["GioTraDuKien"])
                    : null,
                GioTraThucTe = HasColumn(reader, "GioTraThucTe") && reader["GioTraThucTe"] != DBNull.Value
                    ? Convert.ToDateTime(reader["GioTraThucTe"])
                    : null,
                SoNguoiO = HasColumn(reader, "SoNguoiO") && reader["SoNguoiO"] != DBNull.Value
                    ? Convert.ToInt32(reader["SoNguoiO"])
                    : null,
                CoXuatHoaDon = HasColumn(reader, "CoXuatHoaDon") && reader["CoXuatHoaDon"] != DBNull.Value
                    && Convert.ToBoolean(reader["CoXuatHoaDon"]),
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

    public async Task<IReadOnlyList<LuuTru>> GetListLuuTruAsync(
        string? tuKhoa = null,
        Guid? phongId = null,
        int? trangThai = null,
        bool? coXuatHoaDon = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [LT].[GetListLuuTru](@TuKhoa, @PhongId, @TrangThai, @CoXuatHoaDon);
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
            AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, phongId);
            AddParam(cmd, "@TrangThai", SqlDbType.Int, trangThai);
            AddParam(cmd, "@CoXuatHoaDon", SqlDbType.Bit, coXuatHoaDon);

            var list = new List<LuuTru>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new LuuTru
                {
                    LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                        ? (reader["LuuTruId"] is Guid g ? g : Guid.Parse(reader["LuuTruId"].ToString()!))
                        : null,
                    DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                        ? (reader["DatPhongId"] is Guid dp ? dp : Guid.Parse(reader["DatPhongId"].ToString()!))
                        : null,
                    MaDatPhong = HasColumn(reader, "MaDatPhong") && reader["MaDatPhong"] != DBNull.Value
                        ? reader["MaDatPhong"].ToString()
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
                    TenLoaiPhong = HasColumn(reader, "TenLoaiPhong") && reader["TenLoaiPhong"] != DBNull.Value
                        ? reader["TenLoaiPhong"].ToString()
                        : null,
                    KhachHangId = HasColumn(reader, "KhachHangId") && reader["KhachHangId"] != DBNull.Value
                        ? (reader["KhachHangId"] is Guid kh ? kh : Guid.Parse(reader["KhachHangId"].ToString()!))
                        : null,
                    TenKhachHang = HasColumn(reader, "TenKhachHang") && reader["TenKhachHang"] != DBNull.Value
                        ? reader["TenKhachHang"].ToString()
                        : null,
                    SoDienThoai = HasColumn(reader, "SoDienThoai") && reader["SoDienThoai"] != DBNull.Value
                        ? reader["SoDienThoai"].ToString()
                        : null,
                    HinhThucThue = HasColumn(reader, "HinhThucThue") && reader["HinhThucThue"] != DBNull.Value
                        ? Convert.ToInt32(reader["HinhThucThue"])
                        : null,
                    DonGiaApDung = HasColumn(reader, "DonGiaApDung") && reader["DonGiaApDung"] != DBNull.Value
                        ? Convert.ToDecimal(reader["DonGiaApDung"])
                        : null,
                    GioNhanPhong = HasColumn(reader, "GioNhanPhong") && reader["GioNhanPhong"] != DBNull.Value
                        ? Convert.ToDateTime(reader["GioNhanPhong"])
                        : null,
                    GioTraDuKien = HasColumn(reader, "GioTraDuKien") && reader["GioTraDuKien"] != DBNull.Value
                        ? Convert.ToDateTime(reader["GioTraDuKien"])
                        : null,
                    GioTraThucTe = HasColumn(reader, "GioTraThucTe") && reader["GioTraThucTe"] != DBNull.Value
                        ? Convert.ToDateTime(reader["GioTraThucTe"])
                        : null,
                    SoNguoiO = HasColumn(reader, "SoNguoiO") && reader["SoNguoiO"] != DBNull.Value
                        ? Convert.ToInt32(reader["SoNguoiO"])
                        : null,
                    CoXuatHoaDon = HasColumn(reader, "CoXuatHoaDon") && reader["CoXuatHoaDon"] != DBNull.Value
                        && Convert.ToBoolean(reader["CoXuatHoaDon"]),
                    TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                        ? Convert.ToInt32(reader["TrangThai"])
                        : null,
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                        ? reader["GhiChu"].ToString()
                        : null
                });
            }

            return list
                .OrderByDescending(x => x.GioNhanPhong)
                .ToList();
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public Task<Result<Guid>> CreateItemLuuTruAsync(
        LuuTru item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu lưu trú không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.LuuTruId is null || item.LuuTruId == Guid.Empty ? Guid.NewGuid() : item.LuuTruId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[LT].[CreateItemLuuTru]",
            "@LuuTruId",
            id,
            cmd =>
            {
                AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, item.DatPhongId);
                AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, item.PhongId);
                AddParam(cmd, "@KhachHangId", SqlDbType.UniqueIdentifier, item.KhachHangId);
                AddParam(cmd, "@HinhThucThue", SqlDbType.Int, item.HinhThucThue);
                AddParam(cmd, "@DonGiaApDung", SqlDbType.Decimal, item.DonGiaApDung);
                AddParam(cmd, "@GioNhanPhong", SqlDbType.DateTime, item.GioNhanPhong);
                AddParam(cmd, "@GioTraDuKien", SqlDbType.DateTime, item.GioTraDuKien);
                AddParam(cmd, "@SoNguoiO", SqlDbType.Int, item.SoNguoiO);
                AddParam(cmd, "@CoXuatHoaDon", SqlDbType.Bit, item.CoXuatHoaDon);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Phòng này đang có khách lưu trú chưa trả phòng.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo hồ sơ lưu trú.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemLuuTruAsync(
        LuuTru item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.LuuTruId is null || item.LuuTruId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã lưu trú không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[LT].[UpdateItemLuuTru]",
            cmd =>
            {
                AddParam(cmd, "@LuuTruId", SqlDbType.UniqueIdentifier, item.LuuTruId.Value);
                AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, item.PhongId);
                AddParam(cmd, "@HinhThucThue", SqlDbType.Int, item.HinhThucThue);
                AddParam(cmd, "@DonGiaApDung", SqlDbType.Decimal, item.DonGiaApDung);
                AddParam(cmd, "@GioTraDuKien", SqlDbType.DateTime, item.GioTraDuKien);
                AddParam(cmd, "@GioTraThucTe", SqlDbType.DateTime, item.GioTraThucTe);
                AddParam(cmd, "@SoNguoiO", SqlDbType.Int, item.SoNguoiO);
                AddParam(cmd, "@CoXuatHoaDon", SqlDbType.Bit, item.CoXuatHoaDon);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Phòng đích đang có khách lưu trú.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật lưu trú.",
            cancellationToken: cancellationToken);
    }

    #endregion

    #region LichSuDoiPhong

    public async Task<IReadOnlyList<LichSuDoiPhong>> GetListLichSuDoiPhongAsync(
        Guid? luuTruId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [LT].[GetListLichSuDoiPhong](@LuuTruId)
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
            AddParam(cmd, "@LuuTruId", SqlDbType.UniqueIdentifier, luuTruId);

            var list = new List<LichSuDoiPhong>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new LichSuDoiPhong
                {
                    LichSuDoiPhongId = HasColumn(reader, "LichSuDoiPhongId") && reader["LichSuDoiPhongId"] != DBNull.Value
                        ? (reader["LichSuDoiPhongId"] is Guid g ? g : Guid.Parse(reader["LichSuDoiPhongId"].ToString()!))
                        : null,
                    LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                        ? (reader["LuuTruId"] is Guid lt ? lt : Guid.Parse(reader["LuuTruId"].ToString()!))
                        : null,
                    TuPhongId = HasColumn(reader, "TuPhongId") && reader["TuPhongId"] != DBNull.Value
                        ? (reader["TuPhongId"] is Guid tp ? tp : Guid.Parse(reader["TuPhongId"].ToString()!))
                        : null,
                    TuSoPhong = HasColumn(reader, "TuSoPhong") && reader["TuSoPhong"] != DBNull.Value
                        ? reader["TuSoPhong"].ToString()
                        : null,
                    TuTang = HasColumn(reader, "TuTang") && reader["TuTang"] != DBNull.Value
                        ? Convert.ToInt32(reader["TuTang"])
                        : null,
                    DenPhongId = HasColumn(reader, "DenPhongId") && reader["DenPhongId"] != DBNull.Value
                        ? (reader["DenPhongId"] is Guid dp ? dp : Guid.Parse(reader["DenPhongId"].ToString()!))
                        : null,
                    DenSoPhong = HasColumn(reader, "DenSoPhong") && reader["DenSoPhong"] != DBNull.Value
                        ? reader["DenSoPhong"].ToString()
                        : null,
                    DenTang = HasColumn(reader, "DenTang") && reader["DenTang"] != DBNull.Value
                        ? Convert.ToInt32(reader["DenTang"])
                        : null,
                    LyDo = HasColumn(reader, "LyDo") && reader["LyDo"] != DBNull.Value
                        ? reader["LyDo"].ToString()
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

    public Task<Result<Guid>> CreateItemLichSuDoiPhongAsync(
        LichSuDoiPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu lịch sử đổi phòng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.LichSuDoiPhongId is null || item.LichSuDoiPhongId == Guid.Empty ? Guid.NewGuid() : item.LichSuDoiPhongId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[LT].[CreateItemLichSuDoiPhong]",
            "@LichSuDoiPhongId",
            id,
            cmd =>
            {
                AddParam(cmd, "@LuuTruId", SqlDbType.UniqueIdentifier, item.LuuTruId);
                AddParam(cmd, "@TuPhongId", SqlDbType.UniqueIdentifier, item.TuPhongId);
                AddParam(cmd, "@DenPhongId", SqlDbType.UniqueIdentifier, item.DenPhongId);
                AddParam(cmd, "@LyDo", SqlDbType.NVarChar, item.LyDo?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi ghi lịch sử đổi phòng.",
            cancellationToken: cancellationToken);
    }

    #endregion

    #region LuuTruKhach

    public async Task<IReadOnlyList<LuuTruKhach>> GetListLuuTruKhachAsync(
        Guid? luuTruId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [LT].[GetListLuuTruKhach](@LuuTruId)
            ORDER BY [LaKhachChinh] DESC, [HoTen];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@LuuTruId", SqlDbType.UniqueIdentifier, luuTruId);

            var list = new List<LuuTruKhach>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new LuuTruKhach
                {
                    LuuTruKhachId = HasColumn(reader, "LuuTruKhachId") && reader["LuuTruKhachId"] != DBNull.Value
                        ? (reader["LuuTruKhachId"] is Guid g ? g : Guid.Parse(reader["LuuTruKhachId"].ToString()!))
                        : null,
                    LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                        ? (reader["LuuTruId"] is Guid lt ? lt : Guid.Parse(reader["LuuTruId"].ToString()!))
                        : null,
                    KhachHangId = HasColumn(reader, "KhachHangId") && reader["KhachHangId"] != DBNull.Value
                        ? (reader["KhachHangId"] is Guid kh ? kh : Guid.Parse(reader["KhachHangId"].ToString()!))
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
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                        ? reader["GhiChu"].ToString()
                        : null,
                    CoCccdMatTruoc = HasColumn(reader, "CoCccdMatTruoc") && reader["CoCccdMatTruoc"] != DBNull.Value
                        && Convert.ToBoolean(reader["CoCccdMatTruoc"]),
                    CoCccdMatSau = HasColumn(reader, "CoCccdMatSau") && reader["CoCccdMatSau"] != DBNull.Value
                        && Convert.ToBoolean(reader["CoCccdMatSau"]),
                    LaKhachChinh = HasColumn(reader, "LaKhachChinh") && reader["LaKhachChinh"] != DBNull.Value
                        && Convert.ToBoolean(reader["LaKhachChinh"])
                });
            }

            return list;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public Task<Result<Guid>> CreateItemLuuTruKhachAsync(
        LuuTruKhach item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu khách ở cùng phòng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.LuuTruKhachId is null || item.LuuTruKhachId == Guid.Empty ? Guid.NewGuid() : item.LuuTruKhachId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[LT].[CreateItemLuuTruKhach]",
            "@LuuTruKhachId",
            id,
            cmd =>
            {
                AddParam(cmd, "@LuuTruId", SqlDbType.UniqueIdentifier, item.LuuTruId);
                AddParam(cmd, "@KhachHangId", SqlDbType.UniqueIdentifier, item.KhachHangId);
                AddParam(cmd, "@LaKhachChinh", SqlDbType.Bit, item.LaKhachChinh);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Khách hàng này đã có trong danh sách phòng.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi xếp khách vào phòng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> DeleteItemLuuTruKhachAsync(
        Guid luuTruKhachId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (luuTruKhachId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã khách lưu trú không hợp lệ."));

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[LT].[DeleteItemLuuTruKhach]",
            cmd =>
            {
                AddParam(cmd, "@LuuTruKhachId", SqlDbType.UniqueIdentifier, luuTruKhachId);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi gỡ khách khỏi phòng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemLuuTruDaiDienAsync(
        LuuTru item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.LuuTruId is null || item.LuuTruId == Guid.Empty
            || item.KhachHangId is null || item.KhachHangId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Thông tin đổi người đại diện không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[LT].[UpdateItemLuuTruDaiDien]",
            cmd =>
            {
                AddParam(cmd, "@LuuTruId", SqlDbType.UniqueIdentifier, item.LuuTruId.Value);
                AddParam(cmd, "@KhachHangId", SqlDbType.UniqueIdentifier, item.KhachHangId.Value);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi đổi người đại diện phòng.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
