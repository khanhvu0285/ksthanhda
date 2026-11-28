using Hotel.Common;
using Hotel.Models.ViewModels.CanhBaos;

namespace Hotel.Services;

public interface ICanhBaoDoiSoatService
{
    Task<Result<VeSinhIndexViewModel>> GetVeSinhIndexAsync(
        string currentUser,
        int? tangFilter = null,
        int? trangThaiFilter = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> BaoBatThuongAsync(
        string currentUser,
        BaoBatThuongViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> ThemDichVuBuongPhongAsync(
        string currentUser,
        ThemDichVuBuongPhongViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result<CanhBaoIndexViewModel>> GetCanhBaoIndexAsync(
        string currentUser,
        int? loaiFilter = null,
        int? trangThaiFilter = null,
        CancellationToken cancellationToken = default);

    Task<Result<string>> QuetDoiSoatHeThongAsync(
        string currentUser,
        CancellationToken cancellationToken = default);

    Task<Result> XuLyCanhBaoAsync(
        string currentUser,
        XuLyCanhBaoViewModel model,
        CancellationToken cancellationToken = default);
}
