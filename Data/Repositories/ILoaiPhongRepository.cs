using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface ILoaiPhongRepository
{
    Task<LoaiPhong?> GetItemLoaiPhongAsync(
        Guid loaiPhongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LoaiPhong>> GetListLoaiPhongAsync(
        string? tuKhoa = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemLoaiPhongAsync(
        LoaiPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemLoaiPhongAsync(
        LoaiPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteItemLoaiPhongAsync(
        Guid loaiPhongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
