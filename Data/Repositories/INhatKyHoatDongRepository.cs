using System.Data.Common;
using Hotel.Common;
using Hotel.Models.Entities;

namespace Hotel.Data.Repositories;

public interface INhatKyHoatDongRepository
{
    Task<IReadOnlyList<NhatKyHoatDong>> GetListNhatKyHoatDongAsync(
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        string? tenBang = null,
        string? nguoiThucHien = null,
        string? tuKhoa = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateItemNhatKyHoatDongAsync(
        NhatKyHoatDong item,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
