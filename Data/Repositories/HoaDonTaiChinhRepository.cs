using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Hotel.Data.Repositories;

public sealed class HoaDonTaiChinhRepository : SharedFunctions, IHoaDonTaiChinhRepository
{
    private readonly DbHelper _dbHelper;
    private readonly ILogger<HoaDonTaiChinhRepository> _logger;

    public HoaDonTaiChinhRepository(DbHelper dbHelper, ILogger<HoaDonTaiChinhRepository> logger)
    {
        _dbHelper = dbHelper;
        _logger = logger;
    }

    public async Task<HoaDonTaiChinh?> GetItemHoaDonTaiChinhAsync(
        Guid keyId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (keyId == Guid.Empty) return null;

        const string sql = """
            SELECT *
            FROM [TC].[GetItemHoaDonTaiChinh](@Key);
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

            return new HoaDonTaiChinh
            {
                HoaDonTaiChinhId = HasColumn(reader, "HoaDonTaiChinhId") && reader["HoaDonTaiChinhId"] != DBNull.Value
                    ? (reader["HoaDonTaiChinhId"] is Guid id ? id : Guid.Parse(reader["HoaDonTaiChinhId"].ToString()!))
                    : null,
                PhieuTinhTienId = HasColumn(reader, "PhieuTinhTienId") && reader["PhieuTinhTienId"] != DBNull.Value
                    ? (reader["PhieuTinhTienId"] is Guid p ? p : Guid.Parse(reader["PhieuTinhTienId"].ToString()!))
                    : null,
                LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                    ? (reader["LuuTruId"] is Guid l ? l : Guid.Parse(reader["LuuTruId"].ToString()!))
                    : null,
                SoPhong = HasColumn(reader, "SoPhong") && reader["SoPhong"] != DBNull.Value ? reader["SoPhong"].ToString() : null,
                Tang = HasColumn(reader, "Tang") && reader["Tang"] != DBNull.Value ? Convert.ToInt32(reader["Tang"]) : null,
                TenKhachHang = HasColumn(reader, "TenKhachHang") && reader["TenKhachHang"] != DBNull.Value ? reader["TenKhachHang"].ToString() : null,
                GioNhanPhong = HasColumn(reader, "GioNhanPhong") && reader["GioNhanPhong"] != DBNull.Value ? Convert.ToDateTime(reader["GioNhanPhong"]) : null,
                GioTraDuKien = HasColumn(reader, "GioTraDuKien") && reader["GioTraDuKien"] != DBNull.Value ? Convert.ToDateTime(reader["GioTraDuKien"]) : null,
                GioTraThucTe = HasColumn(reader, "GioTraThucTe") && reader["GioTraThucTe"] != DBNull.Value ? Convert.ToDateTime(reader["GioTraThucTe"]) : null,
                CoXuatHoaDon = HasColumn(reader, "CoXuatHoaDon") && reader["CoXuatHoaDon"] != DBNull.Value && Convert.ToBoolean(reader["CoXuatHoaDon"]),
                SoHoaDon = HasColumn(reader, "SoHoaDon") && reader["SoHoaDon"] != DBNull.Value ? reader["SoHoaDon"].ToString() : null,
                KyHieuMau = HasColumn(reader, "KyHieuMau") && reader["KyHieuMau"] != DBNull.Value ? reader["KyHieuMau"].ToString() : null,
                NgayLap = HasColumn(reader, "NgayLap") && reader["NgayLap"] != DBNull.Value ? Convert.ToDateTime(reader["NgayLap"]) : null,
                NgayNghiepVu = HasColumn(reader, "NgayNghiepVu") && reader["NgayNghiepVu"] != DBNull.Value ? Convert.ToDateTime(reader["NgayNghiepVu"]) : null,
                TenDonVi = HasColumn(reader, "TenDonVi") && reader["TenDonVi"] != DBNull.Value ? reader["TenDonVi"].ToString() : null,
                MaSoThue = HasColumn(reader, "MaSoThue") && reader["MaSoThue"] != DBNull.Value ? reader["MaSoThue"].ToString() : null,
                DiaChi = HasColumn(reader, "DiaChi") && reader["DiaChi"] != DBNull.Value ? reader["DiaChi"].ToString() : null,
                EmailNhan = HasColumn(reader, "EmailNhan") && reader["EmailNhan"] != DBNull.Value ? reader["EmailNhan"].ToString() : null,
                HinhThucThanhToanText = HasColumn(reader, "HinhThucThanhToanText") && reader["HinhThucThanhToanText"] != DBNull.Value ? reader["HinhThucThanhToanText"].ToString() : null,
                ThueSuatVat = HasColumn(reader, "ThueSuatVat") && reader["ThueSuatVat"] != DBNull.Value ? Convert.ToDecimal(reader["ThueSuatVat"]) : null,
                GiaDaGomVat = !HasColumn(reader, "GiaDaGomVat") || reader["GiaDaGomVat"] == DBNull.Value || Convert.ToBoolean(reader["GiaDaGomVat"]),
                TienTruocThue = HasColumn(reader, "TienTruocThue") && reader["TienTruocThue"] != DBNull.Value ? Convert.ToDecimal(reader["TienTruocThue"]) : 0m,
                TienThueVat = HasColumn(reader, "TienThueVat") && reader["TienThueVat"] != DBNull.Value ? Convert.ToDecimal(reader["TienThueVat"]) : 0m,
                TongThanhToan = HasColumn(reader, "TongThanhToan") && reader["TongThanhToan"] != DBNull.Value ? Convert.ToDecimal(reader["TongThanhToan"]) : 0m,
                TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value ? Convert.ToInt32(reader["TrangThai"]) : null,
                LyDoHuy = HasColumn(reader, "LyDoHuy") && reader["LyDoHuy"] != DBNull.Value ? reader["LyDoHuy"].ToString() : null,
                GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value ? reader["GhiChu"].ToString() : null,
                CreateBy = HasColumn(reader, "CreateBy") && reader["CreateBy"] != DBNull.Value ? reader["CreateBy"].ToString() : null,
                CreateDate = HasColumn(reader, "CreateDate") && reader["CreateDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreateDate"]) : null,
                ModifyBy = HasColumn(reader, "ModifyBy") && reader["ModifyBy"] != DBNull.Value ? reader["ModifyBy"].ToString() : null,
                ModifyDate = HasColumn(reader, "ModifyDate") && reader["ModifyDate"] != DBNull.Value ? Convert.ToDateTime(reader["ModifyDate"]) : null
            };
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public async Task<IReadOnlyList<HoaDonTaiChinh>> GetListHoaDonTaiChinhAsync(
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        int? trangThai = null,
        string? tuKhoa = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM [TC].[GetListHoaDonTaiChinh](@TuNgay, @DenNgay, @TrangThai, @TuKhoa)
            ORDER BY [NgayLap] DESC, [CreateDate] DESC;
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
            AddParam(cmd, "@TrangThai", SqlDbType.Int, trangThai);
            AddParam(cmd, "@TuKhoa", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim(), 100);

            var list = new List<HoaDonTaiChinh>();
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new HoaDonTaiChinh
                {
                    HoaDonTaiChinhId = HasColumn(reader, "HoaDonTaiChinhId") && reader["HoaDonTaiChinhId"] != DBNull.Value
                        ? (reader["HoaDonTaiChinhId"] is Guid id ? id : Guid.Parse(reader["HoaDonTaiChinhId"].ToString()!))
                        : null,
                    PhieuTinhTienId = HasColumn(reader, "PhieuTinhTienId") && reader["PhieuTinhTienId"] != DBNull.Value
                        ? (reader["PhieuTinhTienId"] is Guid p ? p : Guid.Parse(reader["PhieuTinhTienId"].ToString()!))
                        : null,
                    LuuTruId = HasColumn(reader, "LuuTruId") && reader["LuuTruId"] != DBNull.Value
                        ? (reader["LuuTruId"] is Guid l ? l : Guid.Parse(reader["LuuTruId"].ToString()!))
                        : null,
                    SoPhong = HasColumn(reader, "SoPhong") && reader["SoPhong"] != DBNull.Value ? reader["SoPhong"].ToString() : null,
                    Tang = HasColumn(reader, "Tang") && reader["Tang"] != DBNull.Value ? Convert.ToInt32(reader["Tang"]) : null,
                    TenKhachHang = HasColumn(reader, "TenKhachHang") && reader["TenKhachHang"] != DBNull.Value ? reader["TenKhachHang"].ToString() : null,
                    GioNhanPhong = HasColumn(reader, "GioNhanPhong") && reader["GioNhanPhong"] != DBNull.Value ? Convert.ToDateTime(reader["GioNhanPhong"]) : null,
                    GioTraDuKien = HasColumn(reader, "GioTraDuKien") && reader["GioTraDuKien"] != DBNull.Value ? Convert.ToDateTime(reader["GioTraDuKien"]) : null,
                    GioTraThucTe = HasColumn(reader, "GioTraThucTe") && reader["GioTraThucTe"] != DBNull.Value ? Convert.ToDateTime(reader["GioTraThucTe"]) : null,
                    CoXuatHoaDon = HasColumn(reader, "CoXuatHoaDon") && reader["CoXuatHoaDon"] != DBNull.Value && Convert.ToBoolean(reader["CoXuatHoaDon"]),
                    SoHoaDon = HasColumn(reader, "SoHoaDon") && reader["SoHoaDon"] != DBNull.Value ? reader["SoHoaDon"].ToString() : null,
                    KyHieuMau = HasColumn(reader, "KyHieuMau") && reader["KyHieuMau"] != DBNull.Value ? reader["KyHieuMau"].ToString() : null,
                    NgayLap = HasColumn(reader, "NgayLap") && reader["NgayLap"] != DBNull.Value ? Convert.ToDateTime(reader["NgayLap"]) : null,
                    NgayNghiepVu = HasColumn(reader, "NgayNghiepVu") && reader["NgayNghiepVu"] != DBNull.Value ? Convert.ToDateTime(reader["NgayNghiepVu"]) : null,
                    TenDonVi = HasColumn(reader, "TenDonVi") && reader["TenDonVi"] != DBNull.Value ? reader["TenDonVi"].ToString() : null,
                    MaSoThue = HasColumn(reader, "MaSoThue") && reader["MaSoThue"] != DBNull.Value ? reader["MaSoThue"].ToString() : null,
                    DiaChi = HasColumn(reader, "DiaChi") && reader["DiaChi"] != DBNull.Value ? reader["DiaChi"].ToString() : null,
                    EmailNhan = HasColumn(reader, "EmailNhan") && reader["EmailNhan"] != DBNull.Value ? reader["EmailNhan"].ToString() : null,
                    HinhThucThanhToanText = HasColumn(reader, "HinhThucThanhToanText") && reader["HinhThucThanhToanText"] != DBNull.Value ? reader["HinhThucThanhToanText"].ToString() : null,
                    ThueSuatVat = HasColumn(reader, "ThueSuatVat") && reader["ThueSuatVat"] != DBNull.Value ? Convert.ToDecimal(reader["ThueSuatVat"]) : null,
                    GiaDaGomVat = !HasColumn(reader, "GiaDaGomVat") || reader["GiaDaGomVat"] == DBNull.Value || Convert.ToBoolean(reader["GiaDaGomVat"]),
                    TienTruocThue = HasColumn(reader, "TienTruocThue") && reader["TienTruocThue"] != DBNull.Value ? Convert.ToDecimal(reader["TienTruocThue"]) : 0m,
                    TienThueVat = HasColumn(reader, "TienThueVat") && reader["TienThueVat"] != DBNull.Value ? Convert.ToDecimal(reader["TienThueVat"]) : 0m,
                    TongThanhToan = HasColumn(reader, "TongThanhToan") && reader["TongThanhToan"] != DBNull.Value ? Convert.ToDecimal(reader["TongThanhToan"]) : 0m,
                    TrangThai = HasColumn(reader, "TrangThai") && reader["TrangThai"] != DBNull.Value ? Convert.ToInt32(reader["TrangThai"]) : null,
                    LyDoHuy = HasColumn(reader, "LyDoHuy") && reader["LyDoHuy"] != DBNull.Value ? reader["LyDoHuy"].ToString() : null,
                    GhiChu = HasColumn(reader, "GhiChu") && reader["GhiChu"] != DBNull.Value ? reader["GhiChu"].ToString() : null,
                    CreateBy = HasColumn(reader, "CreateBy") && reader["CreateBy"] != DBNull.Value ? reader["CreateBy"].ToString() : null,
                    CreateDate = HasColumn(reader, "CreateDate") && reader["CreateDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreateDate"]) : null,
                    ModifyBy = HasColumn(reader, "ModifyBy") && reader["ModifyBy"] != DBNull.Value ? reader["ModifyBy"].ToString() : null,
                    ModifyDate = HasColumn(reader, "ModifyDate") && reader["ModifyDate"] != DBNull.Value ? Convert.ToDateTime(reader["ModifyDate"]) : null
                });
            }

            return list;
        }
        finally
        {
            if (shouldDispose) await conn.DisposeAsync();
        }
    }

    public Task<Result<Guid>> CreateItemHoaDonTaiChinhAsync(
        HoaDonTaiChinh item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || !item.PhieuTinhTienId.HasValue || item.PhieuTinhTienId == Guid.Empty)
            return Task.FromResult(Result<Guid>.Fail(400, "Thông tin phiếu tính tiền không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser)
            ? item.CurrentUser.Trim()
            : (!string.IsNullOrWhiteSpace(item.CreateBy) ? item.CreateBy.Trim() : "system");

        var id = item.HoaDonTaiChinhId is null || item.HoaDonTaiChinhId == Guid.Empty
            ? Guid.NewGuid()
            : item.HoaDonTaiChinhId.Value;

        return ExecuteStoredProcedureWithIdAsync(
            _dbHelper,
            "[TC].[CreateItemHoaDonTaiChinh]",
            "@HoaDonTaiChinhId",
            id,
            cmd =>
            {
                AddParam(cmd, "@PhieuTinhTienId", SqlDbType.UniqueIdentifier, item.PhieuTinhTienId.Value);
                AddParam(cmd, "@KyHieuMau", SqlDbType.NVarChar, item.KyHieuMau?.Trim(), 30);
                AddParam(cmd, "@NgayNghiepVu", SqlDbType.Date, item.NgayNghiepVu?.Date);
                AddParam(cmd, "@TenDonVi", SqlDbType.NVarChar, item.TenDonVi?.Trim(), 200);
                AddParam(cmd, "@MaSoThue", SqlDbType.NVarChar, item.MaSoThue?.Trim(), 30);
                AddParam(cmd, "@DiaChi", SqlDbType.NVarChar, item.DiaChi?.Trim(), 300);
                AddParam(cmd, "@EmailNhan", SqlDbType.NVarChar, item.EmailNhan?.Trim(), 150);
                AddParam(cmd, "@HinhThucThanhToanText", SqlDbType.NVarChar, item.HinhThucThanhToanText?.Trim(), 60);
                AddParam(cmd, "@ThueSuatVat", SqlDbType.Decimal, item.ThueSuatVat ?? 0m);
                AddParam(cmd, "@GiaDaGomVat", SqlDbType.Bit, item.GiaDaGomVat);
                AddParam(cmd, "@TienTruocThue", SqlDbType.Decimal, item.TienTruocThue);
                AddParam(cmd, "@TienThueVat", SqlDbType.Decimal, item.TienThueVat);
                AddParam(cmd, "@TongThanhToan", SqlDbType.Decimal, item.TongThanhToan);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            duplicateMessage: "Phiếu tính tiền này đã xuất biên lai trước đó.",
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi lập biên lai.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> UpdateItemHoaDonTaiChinhAsync(
        HoaDonTaiChinh item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (item is null || !item.HoaDonTaiChinhId.HasValue || item.HoaDonTaiChinhId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã biên lai không hợp lệ."));

        var currentUser = !string.IsNullOrWhiteSpace(item.CurrentUser)
            ? item.CurrentUser.Trim()
            : (!string.IsNullOrWhiteSpace(item.ModifyBy) ? item.ModifyBy.Trim() : "system");

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[TC].[UpdateItemHoaDonTaiChinh]",
            cmd =>
            {
                AddParam(cmd, "@HoaDonTaiChinhId", SqlDbType.UniqueIdentifier, item.HoaDonTaiChinhId.Value);
                AddParam(cmd, "@KyHieuMau", SqlDbType.NVarChar, item.KyHieuMau?.Trim(), 30);
                AddParam(cmd, "@TenDonVi", SqlDbType.NVarChar, item.TenDonVi?.Trim(), 200);
                AddParam(cmd, "@MaSoThue", SqlDbType.NVarChar, item.MaSoThue?.Trim(), 30);
                AddParam(cmd, "@DiaChi", SqlDbType.NVarChar, item.DiaChi?.Trim(), 300);
                AddParam(cmd, "@EmailNhan", SqlDbType.NVarChar, item.EmailNhan?.Trim(), 150);
                AddParam(cmd, "@HinhThucThanhToanText", SqlDbType.NVarChar, item.HinhThucThanhToanText?.Trim(), 60);
                AddParam(cmd, "@ThueSuatVat", SqlDbType.Decimal, item.ThueSuatVat);
                AddParam(cmd, "@GiaDaGomVat", SqlDbType.Bit, item.GiaDaGomVat);
                AddParam(cmd, "@TienTruocThue", SqlDbType.Decimal, item.TienTruocThue);
                AddParam(cmd, "@TienThueVat", SqlDbType.Decimal, item.TienThueVat);
                AddParam(cmd, "@TongThanhToan", SqlDbType.Decimal, item.TongThanhToan);
                AddParam(cmd, "@GhiChu", SqlDbType.NVarChar, item.GhiChu?.Trim(), 500);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, currentUser, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi cập nhật biên lai.",
            cancellationToken: cancellationToken);
    }

    public Task<Result> HuyItemHoaDonTaiChinhAsync(
        Guid hoaDonTaiChinhId,
        string lyDoHuy,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (hoaDonTaiChinhId == Guid.Empty)
            return Task.FromResult(Result.Fail(400, "Mã biên lai không hợp lệ."));

        var user = !string.IsNullOrWhiteSpace(currentUser) ? currentUser.Trim() : "system";

        return ExecuteStoredProcedureAsync(
            _dbHelper,
            "[TC].[HuyItemHoaDonTaiChinh]",
            cmd =>
            {
                AddParam(cmd, "@HoaDonTaiChinhId", SqlDbType.UniqueIdentifier, hoaDonTaiChinhId);
                AddParam(cmd, "@LyDoHuy", SqlDbType.NVarChar, lyDoHuy.Trim(), 300);
                AddParam(cmd, "@CurrentUser", SqlDbType.NVarChar, user, 50);
            },
            transaction,
            connection,
            _logger,
            defaultErrorMessage: "Lỗi cơ sở dữ liệu khi hủy biên lai.",
            cancellationToken: cancellationToken);
    }
}
