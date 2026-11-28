using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface ILichSuTrangThaiPhongRepository
{
    Task<LichSuTrangThaiPhong?> GetItemLichSuTrangThaiPhongAsync(
        Guid lichSuId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LichSuTrangThaiPhong>> GetListLichSuTrangThaiPhongAsync(
        Guid? phongId = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemLichSuTrangThaiPhongAsync(
        LichSuTrangThaiPhong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
