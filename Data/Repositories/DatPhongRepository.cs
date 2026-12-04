using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class DatPhongRepository : SharedFunctions, IDatPhongRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<DatPhongRepository> _logger;

    public DatPhongRepository(DbHelper dbHelper, ILogger<DatPhongRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region DatPhong

    public async Task<string> GetNewMaDatPhongAsync(
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT [DP].[GetNewMaDatPhong]();";

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return $"DP{DateTime.Now:yyMMdd}0001";
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            var val = await cmd.ExecuteScalarAsync(cancellationToken);
            return val is null || val == DBNull.Value ? $"DP{DateTime.Now:yyMMdd}0001" : val.ToString()!;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public async Task<DatPhong?> GetItemDatPhongAsync(
        string key,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;

        const string sql = """
            SELECT *
            FROM [DP].[GetItemDatPhong](@Key);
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

            return new DatPhong
            {
                DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                    ? (reader["DatPhongId"] is Guid g ? g : Guid.Parse(reader["DatPhongId"].ToString()!))
                    : null,
                MaDatPhong = HasColumn(reader, "MaDatPhong") && reader["MaDatPhong"] != DBNull.Value
                    ? reader["MaDatPhong"].ToString()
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
                NguonDat = HasColumn(reader, "NguonDat") && reader["NguonDat"] != DBNull.Value
                    ? Convert.ToInt32(reader["NguonDat"])
                    : null,
                NgayNhanDuKien = HasColumn(reader, "NgayNhanDuKien") && reader["NgayNhanDuKien"] != DBNull.Value
                    ? Convert.ToDateTime(reader["NgayNhanDuKien"])
                    : null,
                NgayTraDuKien = HasColumn(reader, "NgayTraDuKien") && reader["NgayTraDuKien"] != DBNull.Value
                    ? Convert.ToDateTime(reader["NgayTraDuKien"])
                    : null,
                GioHenMoi = HasColumn(reader, "GioHenMoi") && reader["GioHenMoi"] != DBNull.Value
                    ? Convert.ToDateTime(reader["GioHenMoi"])
                    : null,
                TongTienCoc = HasColumn(reader, "TongTienCoc") && reader["TongTienCoc"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TongTienCoc"])
                    : null,
                SoPhongDuKien = HasColumn(reader, "SoPhongDuKien") && reader["SoPhongDuKien"] != DBNull.Value
                    ? Convert.ToInt32(reader["SoPhongDuKien"])
                    : null,
                SoNguoiDuKien = HasColumn(reader, "SoNguoiDuKien") && reader["SoNguoiDuKien"] != DBNull.Value
                    ? Convert.ToInt32(reader["SoNguoiDuKien"])
                    : null,
                SoPhongThucTe = HasColumn(reader, "SoPhongThucTe") && reader["SoPhongThucTe"] != DBNull.Value
                    ? Convert.ToInt32(reader["SoPhongThucTe"])
                    : null,
                SoKhachThucTe = HasColumn(reader, "SoKhachThucTe") && reader["SoKhachThucTe"] != DBNull.Value
                    ? Convert.ToInt32(reader["SoKhachThucTe"])
                    : null,
                HinhThucThueDuKien = HasColumn(reader, "HinhThucThueDuKien") && reader["HinhThucThueDuKien"] != DBNull.Value
                    ? Convert.ToInt32(reader["HinhThucThueDuKien"])
                    : null,
                LaDatUocChung = HasColumn(reader, "LaDatUocChung") && reader["LaDatUocChung"] != DBNull.Value
                    ? Convert.ToBoolean(reader["LaDatUocChung"])
                    : null,
                UocChungDaChot = HasColumn(reader, "UocChungDaChot") && reader["UocChungDaChot"] != DBNull.Value
                    ? Convert.ToBoolean(reader["UocChungDaChot"])
                    : null,
                TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                    ? Convert.ToInt32(reader["TrangThai"])
                    : null,
                LyDoHuy = HasColumn(reader, "LyDoHuy") && reader["LyDoHuy"] != DBNull.Value
                    ? reader["LyDoHuy"].ToString()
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

    public async Task<IReadOnlyList<DatPhong>> GetListDatPhongAsync(
        string? tuKhoa = null,
        int? trangThai = null,
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [DP].[GetListDatPhong](@TuKhoa, @TrangThai, @TuNgay, @DenNgay);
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
            AddParam(cmd, "@TuNgay", SqlDbType.Date, tuNgay?.Date);
            AddParam(cmd, "@DenNgay", SqlDbType.Date, denNgay?.Date);

            var list = new List<DatPhong>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new DatPhong
                {
                    DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                        ? (reader["DatPhongId"] is Guid g ? g : Guid.Parse(reader["DatPhongId"].ToString()!))
                        : null,
                    MaDatPhong = HasColumn(reader, "MaDatPhong") && reader["MaDatPhong"] != DBNull.Value
                        ? reader["MaDatPhong"].ToString()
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
                    NguonDat = HasColumn(reader, "NguonDat") && reader["NguonDat"] != DBNull.Value
                        ? Convert.ToInt32(reader["NguonDat"])
                        : null,
                    NgayNhanDuKien = HasColumn(reader, "NgayNhanDuKien") && reader["NgayNhanDuKien"] != DBNull.Value
                        ? Convert.ToDateTime(reader["NgayNhanDuKien"])
                        : null,
                    NgayTraDuKien = HasColumn(reader, "NgayTraDuKien") && reader["NgayTraDuKien"] != DBNull.Value
                        ? Convert.ToDateTime(reader["NgayTraDuKien"])
                        : null,
                    GioHenMoi = HasColumn(reader, "GioHenMoi") && reader["GioHenMoi"] != DBNull.Value
                        ? Convert.ToDateTime(reader["GioHenMoi"])
                        : null,
                    TongTienCoc = HasColumn(reader, "TongTienCoc") && reader["TongTienCoc"] != DBNull.Value
                        ? Convert.ToDecimal(reader["TongTienCoc"])
                        : null,
                    SoPhongDuKien = HasColumn(reader, "SoPhongDuKien") && reader["SoPhongDuKien"] != DBNull.Value
                        ? Convert.ToInt32(reader["SoPhongDuKien"])
                        : null,
                    SoNguoiDuKien = HasColumn(reader, "SoNguoiDuKien") && reader["SoNguoiDuKien"] != DBNull.Value
                        ? Convert.ToInt32(reader["SoNguoiDuKien"])
                        : null,
                    SoPhongThucTe = HasColumn(reader, "SoPhongThucTe") && reader["SoPhongThucTe"] != DBNull.Value
                        ? Convert.ToInt32(reader["SoPhongThucTe"])
                        : null,
                    SoKhachThucTe = HasColumn(reader, "SoKhachThucTe") && reader["SoKhachThucTe"] != DBNull.Value
                        ? Convert.ToInt32(reader["SoKhachThucTe"])
                        : null,
                    HinhThucThueDuKien = HasColumn(reader, "HinhThucThueDuKien") && reader["HinhThucThueDuKien"] != DBNull.Value
                        ? Convert.ToInt32(reader["HinhThucThueDuKien"])
                        : null,
                    LaDatUocChung = HasColumn(reader, "LaDatUocChung") && reader["LaDatUocChung"] != DBNull.Value
                        ? Convert.ToBoolean(reader["LaDatUocChung"])
                        : null,
                    UocChungDaChot = HasColumn(reader, "UocChungDaChot") && reader["UocChungDaChot"] != DBNull.Value
                        ? Convert.ToBoolean(reader["UocChungDaChot"])
                        : null,
                    TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                        ? Convert.ToInt32(reader["TrangThai"])
                        : null,
                    LyDoHuy = HasColumn(reader, "LyDoHuy") && reader["LyDoHuy"] != DBNull.Value
                        ? reader["LyDoHuy"].ToString()
                        : null,
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                        ? reader["GhiChu"].ToString()
                        : null
                });
            }

            return list
                .OrderByDescending(x => x.NgayNhanDuKien)
                .ToList();
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public Task<Result<Guid>> CreateItemDatPhongAsync(
        DatPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu đặt phòng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.DatPhongId is null || item.DatPhongId == Guid.Empty ? Guid.NewGuid() : item.DatPhongId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[DP].[CreateItemDatPhong]",
            "@DatPhongId",
            id,
            cmd =>
            {
                AddParam(cmd, "@MaDatPhong", SqlDbType.NVarChar, item.MaDatPhong?.Trim(), 30);
                AddParam(cmd, "@KhachHangId", SqlDbType.UniqueIdentifier, item.KhachHangId);
                AddParam(cmd, "@NguonDat", SqlDbType.Int, item.NguonDat);
                AddParam(cmd, "@NgayNhanDuKien", SqlDbType.DateTime, item.NgayNhanDuKien);
                AddParam(cmd, "@NgayTraDuKien", SqlDbType.DateTime, item.NgayTraDuKien);
                AddParam(cmd, "@GioHenMoi", SqlDbType.DateTime, item.GioHenMoi);
                AddParam(cmd, "@TongTienCoc", SqlDbType.Decimal, item.TongTienCoc);
                AddParam(cmd, "@SoPhongDuKien", SqlDbType.Int, item.SoPhongDuKien);
                AddParam(cmd, "@SoNguoiDuKien", SqlDbType.Int, item.SoNguoiDuKien);
                AddParam(cmd, "@SoPhongThucTe", SqlDbType.Int, item.SoPhongThucTe);
                AddParam(cmd, "@SoKhachThucTe", SqlDbType.Int, item.SoKhachThucTe);
                AddParam(cmd, "@HinhThucThueDuKien", SqlDbType.Int, item.HinhThucThueDuKien);
                AddParam(cmd, "@LaDatUocChung", SqlDbType.Bit, item.LaDatUocChung);
                AddParam(cmd, "@UocChungDaChot", SqlDbType.Bit, item.UocChungDaChot);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Mã đặt phòng bị trùng lặp.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo đặt phòng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemDatPhongAsync(
        DatPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.DatPhongId is null || item.DatPhongId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã đặt phòng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DP].[UpdateItemDatPhong]",
            cmd =>
            {
                AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, item.DatPhongId.Value);
                AddParam(cmd, "@NgayNhanDuKien", SqlDbType.DateTime, item.NgayNhanDuKien);
                AddParam(cmd, "@NgayTraDuKien", SqlDbType.DateTime, item.NgayTraDuKien);
                AddParam(cmd, "@GioHenMoi", SqlDbType.DateTime, item.GioHenMoi);
                AddParam(cmd, "@TongTienCoc", SqlDbType.Decimal, item.TongTienCoc);
                AddParam(cmd, "@SoPhongDuKien", SqlDbType.Int, item.SoPhongDuKien);
                AddParam(cmd, "@SoNguoiDuKien", SqlDbType.Int, item.SoNguoiDuKien);
                AddParam(cmd, "@SoPhongThucTe", SqlDbType.Int, item.SoPhongThucTe);
                AddParam(cmd, "@SoKhachThucTe", SqlDbType.Int, item.SoKhachThucTe);
                AddParam(cmd, "@HinhThucThueDuKien", SqlDbType.Int, item.HinhThucThueDuKien);
                AddParam(cmd, "@LaDatUocChung", SqlDbType.Bit, item.LaDatUocChung);
                AddParam(cmd, "@UocChungDaChot", SqlDbType.Bit, item.UocChungDaChot);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@LyDoHuy", SqlDbType.NVarChar, item.LyDoHuy?.Trim(), 500);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật đặt phòng.",
            cancellationToken: cancellationToken);
    }

    #endregion

    #region ChiTietDatPhong

    public async Task<ChiTietDatPhong?> GetItemChiTietDatPhongAsync(
        Guid chiTietDatPhongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (chiTietDatPhongId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [DP].[GetItemChiTietDatPhong](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, chiTietDatPhongId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new ChiTietDatPhong
            {
                ChiTietDatPhongId = HasColumn(reader, "ChiTietDatPhongId") && reader["ChiTietDatPhongId"] != DBNull.Value
                    ? (reader["ChiTietDatPhongId"] is Guid g ? g : Guid.Parse(reader["ChiTietDatPhongId"].ToString()!))
                    : null,
                DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                    ? (reader["DatPhongId"] is Guid dp ? dp : Guid.Parse(reader["DatPhongId"].ToString()!))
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
                HinhThucThue = HasColumn(reader, "HinhThucThue") && reader["HinhThucThue"] != DBNull.Value
                    ? Convert.ToInt32(reader["HinhThucThue"])
                    : null,
                DonGiaDuKien = HasColumn(reader, "DonGiaDuKien") && reader["DonGiaDuKien"] != DBNull.Value
                    ? Convert.ToDecimal(reader["DonGiaDuKien"])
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

    public async Task<IReadOnlyList<ChiTietDatPhong>> GetListChiTietDatPhongAsync(
        Guid? datPhongId = null,
        Guid? phongId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [DP].[GetListChiTietDatPhong](@DatPhongId, @PhongId)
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
            AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, datPhongId);
            AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, phongId);

            var list = new List<ChiTietDatPhong>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new ChiTietDatPhong
                {
                    ChiTietDatPhongId = HasColumn(reader, "ChiTietDatPhongId") && reader["ChiTietDatPhongId"] != DBNull.Value
                        ? (reader["ChiTietDatPhongId"] is Guid g ? g : Guid.Parse(reader["ChiTietDatPhongId"].ToString()!))
                        : null,
                    DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                        ? (reader["DatPhongId"] is Guid dp ? dp : Guid.Parse(reader["DatPhongId"].ToString()!))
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
                    HinhThucThue = HasColumn(reader, "HinhThucThue") && reader["HinhThucThue"] != DBNull.Value
                        ? Convert.ToInt32(reader["HinhThucThue"])
                        : null,
                    DonGiaDuKien = HasColumn(reader, "DonGiaDuKien") && reader["DonGiaDuKien"] != DBNull.Value
                        ? Convert.ToDecimal(reader["DonGiaDuKien"])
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

    public Task<Result<Guid>> CreateItemChiTietDatPhongAsync(
        ChiTietDatPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu chi tiết đặt phòng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.ChiTietDatPhongId is null || item.ChiTietDatPhongId == Guid.Empty ? Guid.NewGuid() : item.ChiTietDatPhongId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[DP].[CreateItemChiTietDatPhong]",
            "@ChiTietDatPhongId",
            id,
            cmd =>
            {
                AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, item.DatPhongId);
                AddParam(cmd, "@PhongId", SqlDbType.UniqueIdentifier, item.PhongId);
                AddParam(cmd, "@HinhThucThue", SqlDbType.Int, item.HinhThucThue);
                AddParam(cmd, "@DonGiaDuKien", SqlDbType.Decimal, item.DonGiaDuKien);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi thêm chi tiết đặt phòng.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemChiTietDatPhongAsync(
        ChiTietDatPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.ChiTietDatPhongId is null || item.ChiTietDatPhongId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã chi tiết đặt phòng không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[DP].[UpdateItemChiTietDatPhong]",
            cmd =>
            {
                AddParam(cmd, "@ChiTietDatPhongId", SqlDbType.UniqueIdentifier, item.ChiTietDatPhongId.Value);
                AddParam(cmd, "@HinhThucThue", SqlDbType.Int, item.HinhThucThue);
                AddParam(cmd, "@DonGiaDuKien", SqlDbType.Decimal, item.DonGiaDuKien);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật chi tiết đặt phòng.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
