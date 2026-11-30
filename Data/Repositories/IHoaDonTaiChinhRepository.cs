using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface IHoaDonTaiChinhRepository
{
    Task<HoaDonTaiChinh?> GetItemAsync(
        Guid keyId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HoaDonTaiChinh>> GetListAsync(
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        int? trangThai = null,
        string? tuKhoa = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemAsync(
        HoaDonTaiChinh item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemAsync(
        HoaDonTaiChinh item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> HuyItemAsync(
        Guid hoaDonTaiChinhId,
        string lyDoHuy,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
