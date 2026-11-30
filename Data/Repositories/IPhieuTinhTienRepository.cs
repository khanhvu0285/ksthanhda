using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface IPhieuTinhTienRepository
{
    Task<PhieuTinhTien?> GetItemPhieuTinhTienAsync(
        Guid keyId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PhieuTinhTien>> GetListPhieuTinhTienAsync(
        DateTime? ngayNghiepVu = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemPhieuTinhTienAsync(
        PhieuTinhTien item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemPhieuTinhTienAsync(
        PhieuTinhTien item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<ChiTietPhieuTinhTien?> GetItemChiTietPhieuTinhTienAsync(
        Guid keyId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ChiTietPhieuTinhTien>> GetListChiTietPhieuTinhTienAsync(
        Guid? phieuTinhTienId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemChiTietPhieuTinhTienAsync(
        ChiTietPhieuTinhTien item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemChiTietPhieuTinhTienAsync(
        ChiTietPhieuTinhTien item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteItemChiTietPhieuTinhTienAsync(
        Guid chiTietPhieuTinhTienId,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ThanhToan>> GetListThanhToanAsync(
        Guid? phieuTinhTienId = null,
        Guid? datPhongId = null,
        Guid? caThuNganId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemThanhToanAsync(
        ThanhToan item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PhanBoCoc>> GetListPhanBoCocAsync(
        Guid? datPhongId = null,
        Guid? phieuTinhTienId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemPhanBoCocAsync(
        PhanBoCoc item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
