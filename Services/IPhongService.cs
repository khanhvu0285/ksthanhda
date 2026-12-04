using Hotel.Common;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.PhieuTinhTiens;
using Hotel.Models.ViewModels.Phongs;

namespace Hotel.Services;

public interface IPhongService
{
    Task<Result<PhongIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        Guid? loaiPhongIdFilter,
        int? trangThaiPhongFilter,
        int? tangFilter = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> SaveAsync(
        string currentUser,
        PhongSaveViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> ChangeTrangThaiAsync(
        string currentUser,
        PhongDoiTrangThaiViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        string currentUser,
        Guid phongId,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LichSuTrangThaiPhong>>> GetLichSuAsync(
        string currentUser,
        Guid? phongId,
        CancellationToken cancellationToken = default);

    Task<Result<PhieuTinhTienDetailViewModel>> GetStayDetailAsync(
        string currentUser,
        Guid luuTruId,
        CancellationToken cancellationToken = default);
}
