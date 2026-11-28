using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface IDatPhongRepository
{
    Task<string> GetNewMaDatPhongAsync(
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<DatPhong?> GetItemDatPhongAsync(
        string key,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DatPhong>> GetListDatPhongAsync(
        string? tuKhoa = null,
        int? trangThai = null,
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemDatPhongAsync(
        DatPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemDatPhongAsync(
        DatPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<ChiTietDatPhong?> GetItemChiTietDatPhongAsync(
        Guid chiTietDatPhongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ChiTietDatPhong>> GetListChiTietDatPhongAsync(
        Guid? datPhongId = null,
        Guid? phongId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemChiTietDatPhongAsync(
        ChiTietDatPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemChiTietDatPhongAsync(
        ChiTietDatPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
