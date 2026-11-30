using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface IHoaDonTaiChinhRepository
{
    Task<HoaDonTaiChinh?> GetItemHoaDonTaiChinhAsync(
        Guid keyId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HoaDonTaiChinh>> GetListHoaDonTaiChinhAsync(
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        int? trangThai = null,
        string? tuKhoa = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemHoaDonTaiChinhAsync(
        HoaDonTaiChinh item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemHoaDonTaiChinhAsync(
        HoaDonTaiChinh item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> HuyItemHoaDonTaiChinhAsync(
        Guid hoaDonTaiChinhId,
        string lyDoHuy,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
