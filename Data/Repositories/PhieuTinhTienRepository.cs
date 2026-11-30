using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class PhieuTinhTienRepository : SharedFunctions, IPhieuTinhTienRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<PhieuTinhTienRepository> _logger;

    public PhieuTinhTienRepository(DbHelper dbHelper, ILogger<PhieuTinhTienRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    #region PhieuTinhTien

    public async Task<PhieuTinhTien?> GetItemPhieuTinhTienAsync(
        Guid keyId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (keyId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [TC].[GetItemPhieuTinhTien](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, keyId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new PhieuTinhTien
            {
                PhieuTinhTienId = HasColumn(reader, "PhieuTinhTienId") && reader["PhieuTinhTienId"] != DBNull.Value
                    ? (reader["PhieuTinhTienId"] is Guid g ? g : Guid.Parse(reader["PhieuTinhTienId"].ToString()!))
                    : null,
                LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                    ? (reader["LuuTruId"] is Guid lt ? lt : Guid.Parse(reader["LuuTruId"].ToString()!))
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
                TenKhachHang = HasColumn(reader, "TenKhachHang") && reader["TenKhachHang"] != DBNull.Value
                    ? reader["TenKhachHang"].ToString()
                    : null,
                CoXuatHoaDon = HasColumn(reader, "CoXuatHoaDon") && reader["CoXuatHoaDon"] != DBNull.Value
                    && Convert.ToBoolean(reader["CoXuatHoaDon"]),
                NgayNghiepVu = HasColumn(reader, "NgayNghiepVu") && reader["NgayNghiepVu"] != DBNull.Value
                    ? Convert.ToDateTime(reader["NgayNghiepVu"])
                    : null,
                TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                    ? Convert.ToInt32(reader["TrangThai"])
                    : null,
                GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                    ? reader["GhiChu"].ToString()
                    : null,
                TongChiPhi = HasColumn(reader, "TongChiPhi") && reader["TongChiPhi"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TongChiPhi"])
                    : 0m,
                TongDaThu = HasColumn(reader, "TongDaThu") && reader["TongDaThu"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TongDaThu"])
                    : 0m
            };
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<PhieuTinhTien>> GetListPhieuTinhTienAsync(
        DateTime? ngayNghiepVu = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [TC].[GetListPhieuTinhTien](@NgayNghiepVu, @TrangThai)
            ORDER BY [NgayNghiepVu] DESC, [Tang], [SoPhong];
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@NgayNghiepVu", SqlDbType.Date, ngayNghiepVu?.Date);
            AddParam(cmd, "@TrangThai", SqlDbType.Int, trangThai);

            var list = new List<PhieuTinhTien>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new PhieuTinhTien
                {
                    PhieuTinhTienId = HasColumn(reader, "PhieuTinhTienId") && reader["PhieuTinhTienId"] != DBNull.Value
                        ? (reader["PhieuTinhTienId"] is Guid g ? g : Guid.Parse(reader["PhieuTinhTienId"].ToString()!))
                        : null,
                    LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                        ? (reader["LuuTruId"] is Guid lt ? lt : Guid.Parse(reader["LuuTruId"].ToString()!))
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
                    TenKhachHang = HasColumn(reader, "TenKhachHang") && reader["TenKhachHang"] != DBNull.Value
                        ? reader["TenKhachHang"].ToString()
                        : null,
                    CoXuatHoaDon = HasColumn(reader, "CoXuatHoaDon") && reader["CoXuatHoaDon"] != DBNull.Value
                        && Convert.ToBoolean(reader["CoXuatHoaDon"]),
                    NgayNghiepVu = HasColumn(reader, "NgayNghiepVu") && reader["NgayNghiepVu"] != DBNull.Value
                        ? Convert.ToDateTime(reader["NgayNghiepVu"])
                        : null,
                    TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value
                        ? Convert.ToInt32(reader["TrangThai"])
                        : null,
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                        ? reader["GhiChu"].ToString()
                        : null,
                    TongChiPhi = HasColumn(reader, "TongChiPhi") && reader["TongChiPhi"] != DBNull.Value
                        ? Convert.ToDecimal(reader["TongChiPhi"])
                        : 0m,
                    TongDaThu = HasColumn(reader, "TongDaThu") && reader["TongDaThu"] != DBNull.Value
                        ? Convert.ToDecimal(reader["TongDaThu"])
                        : 0m
                });
            }

            return list;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public Task<Result<Guid>> CreateItemPhieuTinhTienAsync(
        PhieuTinhTien item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu phiếu tính tiền không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.PhieuTinhTienId is null || item.PhieuTinhTienId == Guid.Empty ? Guid.NewGuid() : item.PhieuTinhTienId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[TC].[CreateItemPhieuTinhTien]",
            "@PhieuTinhTienId",
            id,
            cmd =>
            {
                AddParam(cmd, "@LuuTruId", SqlDbType.UniqueIdentifier, item.LuuTruId);
                AddParam(cmd, "@NgayNghiepVu", SqlDbType.Date, item.NgayNghiepVu?.Date);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi tạo phiếu tính tiền.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemPhieuTinhTienAsync(
        PhieuTinhTien item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.PhieuTinhTienId is null || item.PhieuTinhTienId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã phiếu tính tiền không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[TC].[UpdateItemPhieuTinhTien]",
            cmd =>
            {
                AddParam(cmd, "@PhieuTinhTienId", SqlDbType.UniqueIdentifier, item.PhieuTinhTienId.Value);
                AddParam(cmd, "@TrangThai", SqlDbType.Int, item.TrangThai);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật phiếu tính tiền.",
            cancellationToken: cancellationToken);
    }

    #endregion

    #region ChiTietPhieuTinhTien

    public async Task<ChiTietPhieuTinhTien?> GetItemChiTietPhieuTinhTienAsync(
        Guid keyId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (keyId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [TC].[GetItemChiTietPhieuTinhTien](@Key);
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return null;
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@Key", SqlDbType.NVarChar, keyId.ToString(), 50);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return new ChiTietPhieuTinhTien
            {
                ChiTietPhieuTinhTienId = HasColumn(reader, "ChiTietPhieuTinhTienId") && reader["ChiTietPhieuTinhTienId"] != DBNull.Value
                    ? (reader["ChiTietPhieuTinhTienId"] is Guid g ? g : Guid.Parse(reader["ChiTietPhieuTinhTienId"].ToString()!))
                    : null,
                PhieuTinhTienId = HasColumn(reader, "PhieuTinhTienId") && reader["PhieuTinhTienId"] != DBNull.Value
                    ? (reader["PhieuTinhTienId"] is Guid p ? p : Guid.Parse(reader["PhieuTinhTienId"].ToString()!))
                    : null,
                LoaiDong = HasColumn(reader, "LoaiDong") && reader["LoaiDong"] != DBNull.Value
                    ? Convert.ToInt32(reader["LoaiDong"])
                    : null,
                DichVuId = HasColumn(reader, "DichVuId") && reader["DichVuId"] != DBNull.Value
                    ? (reader["DichVuId"] is Guid dv ? dv : Guid.Parse(reader["DichVuId"].ToString()!))
                    : null,
                TenDichVu = HasColumn(reader, "TenDichVu") && reader["TenDichVu"] != DBNull.Value
                    ? reader["TenDichVu"].ToString()
                    : null,
                DonViTinh = HasColumn(reader, "DonViTinh") && reader["DonViTinh"] != DBNull.Value
                    ? reader["DonViTinh"].ToString()
                    : null,
                NhomDichVu = HasColumn(reader, "NhomDichVu") && reader["NhomDichVu"] != DBNull.Value
                    ? Convert.ToInt32(reader["NhomDichVu"])
                    : null,
                DienGiai = HasColumn(reader, "DienGiai") && reader["DienGiai"] != DBNull.Value
                    ? reader["DienGiai"].ToString()
                    : null,
                SoLuong = HasColumn(reader, "SoLuong") && reader["SoLuong"] != DBNull.Value
                    ? Convert.ToDecimal(reader["SoLuong"])
                    : null,
                DonGia = HasColumn(reader, "DonGia") && reader["DonGia"] != DBNull.Value
                    ? Convert.ToDecimal(reader["DonGia"])
                    : null,
                ThanhTien = HasColumn(reader, "ThanhTien") && reader["ThanhTien"] != DBNull.Value
                    ? Convert.ToDecimal(reader["ThanhTien"])
                    : null,
                LyDoDieuChinh = HasColumn(reader, "LyDoDieuChinh") && reader["LyDoDieuChinh"] != DBNull.Value
                    ? reader["LyDoDieuChinh"].ToString()
                    : null,
                NgayNghiepVu = HasColumn(reader, "NgayNghiepVu") && reader["NgayNghiepVu"] != DBNull.Value
                    ? Convert.ToDateTime(reader["NgayNghiepVu"])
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

    public async Task<IReadOnlyList<ChiTietPhieuTinhTien>> GetListChiTietPhieuTinhTienAsync(
        Guid? phieuTinhTienId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [TC].[GetListChiTietPhieuTinhTien](@PhieuTinhTienId)
            ORDER BY [CreateDate] ASC;
            """;

        var conn = (SqlConnection?)(connection ?? _dbHelper.GetConnection());
        if (conn is null) return [];
        var shouldDispose = connection is null;

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = new SqlCommand(sql, conn, (SqlTransaction?)transaction);
            AddParam(cmd, "@PhieuTinhTienId", SqlDbType.UniqueIdentifier, phieuTinhTienId);

            var list = new List<ChiTietPhieuTinhTien>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new ChiTietPhieuTinhTien
                {
                    ChiTietPhieuTinhTienId = HasColumn(reader, "ChiTietPhieuTinhTienId") && reader["ChiTietPhieuTinhTienId"] != DBNull.Value
                        ? (reader["ChiTietPhieuTinhTienId"] is Guid g ? g : Guid.Parse(reader["ChiTietPhieuTinhTienId"].ToString()!))
                        : null,
                    PhieuTinhTienId = HasColumn(reader, "PhieuTinhTienId") && reader["PhieuTinhTienId"] != DBNull.Value
                        ? (reader["PhieuTinhTienId"] is Guid p ? p : Guid.Parse(reader["PhieuTinhTienId"].ToString()!))
                        : null,
                    LoaiDong = HasColumn(reader, "LoaiDong") && reader["LoaiDong"] != DBNull.Value
                        ? Convert.ToInt32(reader["LoaiDong"])
                        : null,
                    DichVuId = HasColumn(reader, "DichVuId") && reader["DichVuId"] != DBNull.Value
                        ? (reader["DichVuId"] is Guid dv ? dv : Guid.Parse(reader["DichVuId"].ToString()!))
                        : null,
                    TenDichVu = HasColumn(reader, "TenDichVu") && reader["TenDichVu"] != DBNull.Value
                        ? reader["TenDichVu"].ToString()
                        : null,
                    DonViTinh = HasColumn(reader, "DonViTinh") && reader["DonViTinh"] != DBNull.Value
                        ? reader["DonViTinh"].ToString()
                        : null,
                    NhomDichVu = HasColumn(reader, "NhomDichVu") && reader["NhomDichVu"] != DBNull.Value
                        ? Convert.ToInt32(reader["NhomDichVu"])
                        : null,
                    DienGiai = HasColumn(reader, "DienGiai") && reader["DienGiai"] != DBNull.Value
                        ? reader["DienGiai"].ToString()
                        : null,
                    SoLuong = HasColumn(reader, "SoLuong") && reader["SoLuong"] != DBNull.Value
                        ? Convert.ToDecimal(reader["SoLuong"])
                        : null,
                    DonGia = HasColumn(reader, "DonGia") && reader["DonGia"] != DBNull.Value
                        ? Convert.ToDecimal(reader["DonGia"])
                        : null,
                    ThanhTien = HasColumn(reader, "ThanhTien") && reader["ThanhTien"] != DBNull.Value
                        ? Convert.ToDecimal(reader["ThanhTien"])
                        : null,
                    LyDoDieuChinh = HasColumn(reader, "LyDoDieuChinh") && reader["LyDoDieuChinh"] != DBNull.Value
                        ? reader["LyDoDieuChinh"].ToString()
                        : null,
                    NgayNghiepVu = HasColumn(reader, "NgayNghiepVu") && reader["NgayNghiepVu"] != DBNull.Value
                        ? Convert.ToDateTime(reader["NgayNghiepVu"])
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

    public Task<Result<Guid>> CreateItemChiTietPhieuTinhTienAsync(
        ChiTietPhieuTinhTien item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu chi tiết phiếu tính tiền không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.ChiTietPhieuTinhTienId is null || item.ChiTietPhieuTinhTienId == Guid.Empty
            ? Guid.NewGuid()
            : item.ChiTietPhieuTinhTienId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[TC].[CreateItemChiTietPhieuTinhTien]",
            "@ChiTietPhieuTinhTienId",
            id,
            cmd =>
            {
                AddParam(cmd, "@PhieuTinhTienId", SqlDbType.UniqueIdentifier, item.PhieuTinhTienId);
                AddParam(cmd, "@LoaiDong", SqlDbType.Int, item.LoaiDong);
                AddParam(cmd, "@DichVuId", SqlDbType.UniqueIdentifier, item.DichVuId);
                AddParam(cmd, "@DienGiai", SqlDbType.NVarChar, item.DienGiai?.Trim(), 200);
                AddParam(cmd, "@SoLuong", SqlDbType.Decimal, item.SoLuong);
                AddParam(cmd, "@DonGia", SqlDbType.Decimal, item.DonGia);
                AddParam(cmd, "@LyDoDieuChinh", SqlDbType.NVarChar, item.LyDoDieuChinh?.Trim(), 500);
                AddParam(cmd, "@NgayNghiepVu", SqlDbType.Date, item.NgayNghiepVu?.Date);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi ghi chi tiết phiếu tính tiền.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemChiTietPhieuTinhTienAsync(
        ChiTietPhieuTinhTien item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || item.ChiTietPhieuTinhTienId is null || item.ChiTietPhieuTinhTienId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã dòng chi tiết phiếu tính tiền không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[TC].[UpdateItemChiTietPhieuTinhTien]",
            cmd =>
            {
                AddParam(cmd, "@ChiTietPhieuTinhTienId", SqlDbType.UniqueIdentifier, item.ChiTietPhieuTinhTienId.Value);
                AddParam(cmd, "@DienGiai", SqlDbType.NVarChar, item.DienGiai?.Trim(), 200);
                AddParam(cmd, "@SoLuong", SqlDbType.Decimal, item.SoLuong);
                AddParam(cmd, "@DonGia", SqlDbType.Decimal, item.DonGia);
                AddParam(cmd, "@LyDoDieuChinh", SqlDbType.NVarChar, item.LyDoDieuChinh?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật chi tiết phiếu tính tiền.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> DeleteItemChiTietPhieuTinhTienAsync(
        Guid chiTietPhieuTinhTienId,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (chiTietPhieuTinhTienId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã dòng chi tiết phiếu tính tiền không hợp lệ."));

        var user = !string.IsNullOrWhiteSpace(currentUser) ? currentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[TC].[DeleteItemChiTietPhieuTinhTien]",
            cmd =>
            {
                AddParam(cmd, "@ChiTietPhieuTinhTienId", SqlDbType.UniqueIdentifier, chiTietPhieuTinhTienId);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, user, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi xóa chi tiết phiếu tính tiền.",
            cancellationToken: cancellationToken);
    }

    #endregion

    #region ThanhToan

    public async Task<IReadOnlyList<ThanhToan>> GetListThanhToanAsync(
        Guid? phieuTinhTienId = null,
        Guid? datPhongId = null,
        Guid? caThuNganId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [TC].[GetListThanhToan](@PhieuTinhTienId, @DatPhongId, @CaThuNganId)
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
            AddParam(cmd, "@PhieuTinhTienId", SqlDbType.UniqueIdentifier, phieuTinhTienId);
            AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, datPhongId);
            AddParam(cmd, "@CaThuNganId", SqlDbType.UniqueIdentifier, caThuNganId);

            var list = new List<ThanhToan>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new ThanhToan
                {
                    ThanhToanId = HasColumn(reader, "ThanhToanId") && reader["ThanhToanId"] != DBNull.Value
                        ? (reader["ThanhToanId"] is Guid g ? g : Guid.Parse(reader["ThanhToanId"].ToString()!))
                        : null,
                    PhieuTinhTienId = HasColumn(reader, "PhieuTinhTienId") && reader["PhieuTinhTienId"] != DBNull.Value
                        ? (reader["PhieuTinhTienId"] is Guid f ? f : Guid.Parse(reader["PhieuTinhTienId"].ToString()!))
                        : null,
                    DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                        ? (reader["DatPhongId"] is Guid dp ? dp : Guid.Parse(reader["DatPhongId"].ToString()!))
                        : null,
                    CaThuNganId = HasColumn(reader, "CaThuNganId") && reader["CaThuNganId"] != DBNull.Value
                        ? (reader["CaThuNganId"] is Guid ca ? ca : Guid.Parse(reader["CaThuNganId"].ToString()!))
                        : null,
                    LoaiGiaoDich = HasColumn(reader, "LoaiGiaoDich") && reader["LoaiGiaoDich"] != DBNull.Value
                        ? Convert.ToInt32(reader["LoaiGiaoDich"])
                        : null,
                    PhuongThuc = HasColumn(reader, "PhuongThuc") && reader["PhuongThuc"] != DBNull.Value
                        ? Convert.ToInt32(reader["PhuongThuc"])
                        : null,
                    SoTien = HasColumn(reader, "SoTien") && reader["SoTien"] != DBNull.Value
                        ? Convert.ToDecimal(reader["SoTien"])
                        : null,
                    GiaoDichGocId = HasColumn(reader, "GiaoDichGocId") && reader["GiaoDichGocId"] != DBNull.Value
                        ? (reader["GiaoDichGocId"] is Guid goc ? goc : Guid.Parse(reader["GiaoDichGocId"].ToString()!))
                        : null,
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value
                        ? reader["GhiChu"].ToString()
                        : null,
                    NgayNghiepVu = HasColumn(reader, "NgayNghiepVu") && reader["NgayNghiepVu"] != DBNull.Value
                        ? Convert.ToDateTime(reader["NgayNghiepVu"])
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

    public Task<Result<Guid>> CreateItemThanhToanAsync(
        ThanhToan item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu thanh toán không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.ThanhToanId is null || item.ThanhToanId == Guid.Empty ? Guid.NewGuid() : item.ThanhToanId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[TC].[CreateItemThanhToan]",
            "@ThanhToanId",
            id,
            cmd =>
            {
                AddParam(cmd, "@PhieuTinhTienId", SqlDbType.UniqueIdentifier, item.PhieuTinhTienId);
                AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, item.DatPhongId);
                AddParam(cmd, "@CaThuNganId", SqlDbType.UniqueIdentifier, item.CaThuNganId);
                AddParam(cmd, "@LoaiGiaoDich", SqlDbType.Int, item.LoaiGiaoDich);
                AddParam(cmd, "@PhuongThuc", SqlDbType.Int, item.PhuongThuc);
                AddParam(cmd, "@SoTien", SqlDbType.Decimal, item.SoTien);
                AddParam(cmd, "@GiaoDichGocId", SqlDbType.UniqueIdentifier, item.GiaoDichGocId);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@NgayNghiepVu", SqlDbType.Date, item.NgayNghiepVu?.Date);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Giao dịch gốc này đã được hoàn tiền trước đó.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi ghi nhận thanh toán.",
            cancellationToken: cancellationToken);
    }

    #endregion

    #region PhanBoCoc

    public async Task<IReadOnlyList<PhanBoCoc>> GetListPhanBoCocAsync(
        Guid? datPhongId = null,
        Guid? phieuTinhTienId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [TC].[GetListPhanBoCoc](@DatPhongId, @PhieuTinhTienId)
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
            AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, datPhongId);
            AddParam(cmd, "@PhieuTinhTienId", SqlDbType.UniqueIdentifier, phieuTinhTienId);

            var list = new List<PhanBoCoc>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new PhanBoCoc
                {
                    PhanBoCocId = HasColumn(reader, "PhanBoCocId") && reader["PhanBoCocId"] != DBNull.Value
                        ? (reader["PhanBoCocId"] is Guid g ? g : Guid.Parse(reader["PhanBoCocId"].ToString()!))
                        : null,
                    DatPhongId = HasColumn(reader, "DatPhongId") && reader["DatPhongId"] != DBNull.Value
                        ? (reader["DatPhongId"] is Guid dp ? dp : Guid.Parse(reader["DatPhongId"].ToString()!))
                        : null,
                    MaDatPhong = HasColumn(reader, "MaDatPhong") && reader["MaDatPhong"] != DBNull.Value
                        ? reader["MaDatPhong"].ToString()
                        : null,
                    PhieuTinhTienId = HasColumn(reader, "PhieuTinhTienId") && reader["PhieuTinhTienId"] != DBNull.Value
                        ? (reader["PhieuTinhTienId"] is Guid f ? f : Guid.Parse(reader["PhieuTinhTienId"].ToString()!))
                        : null,
                    SoTien = HasColumn(reader, "SoTien") && reader["SoTien"] != DBNull.Value
                        ? Convert.ToDecimal(reader["SoTien"])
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

    public Task<Result<Guid>> CreateItemPhanBoCocAsync(
        PhanBoCoc item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null)
            return Task.FromResult(Result<Guid>.Fail(400, "Dữ liệu phân bổ cọc không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser) ? item.CurrentUser.Trim() : "system";
        var id = item.PhanBoCocId is null || item.PhanBoCocId == Guid.Empty ? Guid.NewGuid() : item.PhanBoCocId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[TC].[CreateItemPhanBoCoc]",
            "@PhanBoCocId",
            id,
            cmd =>
            {
                AddParam(cmd, "@DatPhongId", SqlDbType.UniqueIdentifier, item.DatPhongId);
                AddParam(cmd, "@PhieuTinhTienId", SqlDbType.UniqueIdentifier, item.PhieuTinhTienId);
                AddParam(cmd, "@SoTien", SqlDbType.Decimal, item.SoTien);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi phân bổ tiền cọc.",
            cancellationToken: cancellationToken);
    }

    #endregion
}
