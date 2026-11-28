using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface ILuuTruRepository
{
    Task<LuuTru?> GetItemLuuTruAsync(
        Guid luuTruId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LuuTru>> GetListLuuTruAsync(
        string? tuKhoa = null,
        Guid? phongId = null,
        int? trangThai = null,
        bool? coXuatHoaDon = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemLuuTruAsync(
        LuuTru item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemLuuTruAsync(
        LuuTru item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LichSuDoiPhong>> GetListLichSuDoiPhongAsync(
        Guid? luuTruId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemLichSuDoiPhongAsync(
        LichSuDoiPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LuuTruKhach>> GetListLuuTruKhachAsync(
        Guid? luuTruId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemLuuTruKhachAsync(
        LuuTruKhach item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteItemLuuTruKhachAsync(
        Guid luuTruKhachId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemLuuTruDaiDienAsync(
        LuuTru item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
