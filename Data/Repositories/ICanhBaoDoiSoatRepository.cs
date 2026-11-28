using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface ICanhBaoDoiSoatRepository
{
    Task<CanhBaoDoiSoat?> GetItemCanhBaoDoiSoatAsync(
        Guid canhBaoId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CanhBaoDoiSoat>> GetListCanhBaoDoiSoatAsync(
        Guid? phongId = null,
        int? loaiCanhBao = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemCanhBaoDoiSoatAsync(
        CanhBaoDoiSoat item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemCanhBaoDoiSoatAsync(
        CanhBaoDoiSoat item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
