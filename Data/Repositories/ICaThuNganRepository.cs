using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface ICaThuNganRepository
{
    Task<CaThuNgan?> GetItemCaThuNganAsync(
        Guid caThuNganId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CaThuNgan>> GetListCaThuNganAsync(
        string? nguoiDung = null,
        int? trangThai = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemCaThuNganAsync(
        CaThuNgan item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateItemCaThuNganAsync(
        CaThuNgan item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
