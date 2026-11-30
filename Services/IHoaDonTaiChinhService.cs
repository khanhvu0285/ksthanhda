using System.Data.Common;
using Hotel.Common;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;

namespace Hotel.Services;

public interface IHoaDonTaiChinhService
{
    Task<Result<HoaDonTaiChinhIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? tuNgay,
        DateTime? denNgay,
        int? trangThaiFilter,
        string? tuKhoa,
        CancellationToken cancellationToken = default);

    Task<Result<HoaDonTaiChinhDetailViewModel>> GetDetailAsync(
        string currentUser,
        Guid keyId,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> LuuHoaDonAsync(
        string currentUser,
        HoaDonTaiChinhSaveViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> HuyHoaDonAsync(
        string currentUser,
        HoaDonTaiChinhHuyViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> UpsertInTransactionAsync(
        Guid phieuTinhTienId,
        string? tenDonVi,
        string? maSoThue,
        string? diaChi,
        string? emailNhan,
        decimal baseTotal,
        string? hinhThucThanhToanText,
        decimal thueSuatVat,
        bool giaDaGomVat,
        string? kyHieuMau,
        string? ghiChu,
        string currentUser,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken = default);
}
