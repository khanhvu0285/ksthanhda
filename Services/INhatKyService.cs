using System.Data.Common;
using Hotel.Common;
using Hotel.Models.ViewModels.NhatKys;

namespace Hotel.Services;

public interface INhatKyService
{
    Task<Result<NhatKyIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? tuNgay,
        DateTime? denNgay,
        string? tenBang,
        string? nguoiThucHien,
        string? tuKhoa,
        CancellationToken cancellationToken = default);

    Task GhiAsync(
        string currentUser,
        string tenBang,
        Guid? banGhiId,
        string hanhDong,
        string noiDung,
        string? duLieuCu = null,
        string? duLieuMoi = null,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);
}
