using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.Folios;

namespace Hotel.Services;

public sealed class FolioService : IFolioService
{
    private readonly IFolioRepository _folios;
    private readonly ILuuTruRepository _luuTrus;
    private readonly IPhongRepository _phongs;
    private readonly ILoaiPhongRepository _loaiPhongs;
    private readonly IDichVuRepository _dichVus;
    private readonly IKhachHangRepository _khachHangs;
    private readonly ICaThuNganRepository _caThuNgans;
    private readonly INhatKyService _nhatKy;
    private readonly BusinessDateProvider _businessDateProvider;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly TransactionHelper _transactionHelper;
    private readonly IRoomChargeService _roomCharges;

    public FolioService(
        IFolioRepository folios,
        ILuuTruRepository luuTrus,
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        IDichVuRepository dichVus,
        IKhachHangRepository khachHangs,
        ICaThuNganRepository caThuNgans,
        INhatKyService nhatKy,
        BusinessDateProvider businessDateProvider,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        TransactionHelper transactionHelper,
        IRoomChargeService roomCharges)
    {
        _folios = folios;
        _luuTrus = luuTrus;
        _phongs = phongs;
        _loaiPhongs = loaiPhongs;
        _dichVus = dichVus;
        _khachHangs = khachHangs;
        _caThuNgans = caThuNgans;
        _nhatKy = nhatKy;
        _businessDateProvider = businessDateProvider;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _transactionHelper = transactionHelper;
        _roomCharges = roomCharges;
    }

    public async Task<Result<FolioIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? ngayFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<FolioIndexViewModel>.Fail(403, "Bạn không có quyền xem danh sách Folio.");
        }

        var items = await _folios.GetListFolioAsync(ngayFilter, trangThaiFilter, cancellationToken: cancellationToken);
        return Result<FolioIndexViewModel>.Ok(new FolioIndexViewModel
        {
            Items = items,
            NgayFilter = ngayFilter,
            TrangThaiFilter = trangThaiFilter
        });
    }

    public async Task<Result<FolioDetailViewModel>> GetDetailAsync(
        string currentUser,
        Guid keyId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<FolioDetailViewModel>.Fail(403, "Bạn không có quyền xem chi tiết Folio.");
        }

        var folio = await _folios.GetItemFolioAsync(keyId, cancellationToken: cancellationToken);
        if (folio is null || folio.FolioId is null || folio.LuuTruId is null)
        {
            return Result<FolioDetailViewModel>.Fail(404, "Không tìm thấy phiếu tính tiền (Folio).");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(folio.LuuTruId.Value, cancellationToken: cancellationToken)
            ?? new LuuTru();
        var chiTiet = await _folios.GetListChiTietFolioAsync(folio.FolioId.Value, cancellationToken: cancellationToken);

        // Tự động tính lại SL (giờ/đêm/ngày) cho các dòng Tiền phòng khi mở Folio.
        var syncedLines = await _roomCharges.SyncAsync(
            folio, luuTru, chiTiet, currentUser, cancellationToken: cancellationToken);
        if (syncedLines > 0)
        {
            folio = await _folios.GetItemFolioAsync(folio.FolioId.Value, cancellationToken: cancellationToken) ?? folio;
            chiTiet = await _folios.GetListChiTietFolioAsync(folio.FolioId.Value, cancellationToken: cancellationToken);
        }

        var thanhToans = await _folios.GetListThanhToanAsync(folio.FolioId.Value, cancellationToken: cancellationToken);
        var phanBoCocs = await _folios.GetListPhanBoCocAsync(folioId: folio.FolioId.Value, cancellationToken: cancellationToken);
        var doiPhongs = await _luuTrus.GetListLichSuDoiPhongAsync(folio.LuuTruId.Value, cancellationToken: cancellationToken);
        var khachTrongPhongs = await _luuTrus.GetListLuuTruKhachAsync(folio.LuuTruId.Value, cancellationToken: cancellationToken);

        var dichVus = await _dichVus.GetListDichVuAsync(trangThai: 1, cancellationToken: cancellationToken);
        var dvOptions = dichVus
            .Where(d => d.DichVuId.HasValue)
            .Select(d => new SelectOptionItem(
                d.DichVuId!.Value.ToString(),
                $"{d.TenDichVu} — {(d.DonGia ?? 0m):#,##0}đ/{d.DonViTinh ?? "lượt"}"))
            .ToList();

        var existingKhachIds = khachTrongPhongs
            .Where(x => x.KhachHangId.HasValue)
            .Select(x => x.KhachHangId!.Value)
            .ToHashSet();

        var khs = await _khachHangs.GetListKhachHangAsync(trangThai: 1, cancellationToken: cancellationToken);
        var khOptions = khs
            .Where(k => k.KhachHangId.HasValue && !existingKhachIds.Contains(k.KhachHangId!.Value))
            .Select(k => new SelectOptionItem(
                k.KhachHangId!.Value.ToString(),
                string.IsNullOrWhiteSpace(k.SoDienThoai) ? (k.HoTen ?? string.Empty) : $"{k.HoTen} ({k.SoDienThoai})"))
            .ToList();

        var openShifts = await _caThuNgans.GetListCaThuNganAsync(
            currentUser,
            (int)TrangThaiCaThuNganEnum.DangMo,
            cancellationToken: cancellationToken);

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase);

        decimal giaPhuThuQuaGio = 0m;
        var soKhachToiDa = 2;
        if (luuTru.PhongId.HasValue)
        {
            var phong = await _phongs.GetItemPhongAsync(luuTru.PhongId.Value.ToString(), cancellationToken: cancellationToken);
            if (phong?.LoaiPhongId is not null)
            {
                var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, cancellationToken: cancellationToken);
                giaPhuThuQuaGio = loaiPhong?.GiaPhuThuQuaGio ?? 0m;
                soKhachToiDa = loaiPhong?.SoKhachToiDa is > 0 ? loaiPhong.SoKhachToiDa.Value : 2;
            }
        }

        return Result<FolioDetailViewModel>.Ok(new FolioDetailViewModel
        {
            Folio = folio,
            LuuTru = luuTru,
            ChiTiet = chiTiet,
            ThanhToans = thanhToans,
            PhanBoCocs = phanBoCocs,
            LichSuDoiPhongs = doiPhongs,
            KhachTrongPhongs = khachTrongPhongs,
            DichVuList = dichVus,
            DichVuOptions = dvOptions,
            KhachHangOptions = khOptions,
            GiaPhuThuQuaGioMacDinh = giaPhuThuQuaGio,
            SoKhachToiDa = soKhachToiDa,
            CoCaThuNganMo = openShifts.Count > 0,
            CoQuyenQuanTri = isAdmin
        });
    }

    public async Task<Result<Guid>> ThemDongAsync(
        string currentUser,
        ThemDongFolioViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Bạn không có quyền thêm chi phí vào Folio.");
        }

        if (!Enum.IsDefined(typeof(LoaiDongFolioEnum), model.LoaiDong))
        {
            return Result<Guid>.Fail(400, "Loại dòng chi phí không hợp lệ.");
        }

        if (model.LoaiDong is (int)LoaiDongFolioEnum.GiamGia or (int)LoaiDongFolioEnum.DieuChinh
            && string.IsNullOrWhiteSpace(model.LyDoDieuChinh))
        {
            return Result<Guid>.Fail(400, "Giảm giá hoặc điều chỉnh doanh thu bắt buộc phải nhập lý do.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var folio = await _folios.GetItemFolioAsync(model.FolioId, tx.Transaction, tx.Connection, cancellationToken);
        if (folio is null || folio.FolioId is null || folio.LuuTruId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy Folio.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(folio.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null || luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Phòng đã trả (Check-out), chỉ được xem lại thông tin Folio, không thể thêm dịch vụ hoặc phụ thu.");
        }

        var dienGiai = model.DienGiai?.Trim();
        var donGia = model.DonGia;

        if (model.LoaiDong == (int)LoaiDongFolioEnum.PhuThuQuaGio)
        {
            if (folio.PhongId.HasValue)
            {
                var phong = await _phongs.GetItemPhongAsync(folio.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
                if (phong?.LoaiPhongId is not null)
                {
                    var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken);
                    var roomOvertimeRate = loaiPhong?.GiaPhuThuQuaGio ?? 0m;
                    if (roomOvertimeRate > 0m)
                    {
                        donGia = roomOvertimeRate;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(dienGiai))
            {
                dienGiai = $"Phụ thu quá giờ {RoomDisplayHelper.FormatRoom(folio.SoPhong, folio.Tang)}";
            }
        }
        else if (model.LoaiDong == (int)LoaiDongFolioEnum.DichVu && model.DichVuId.HasValue && model.DichVuId.Value != Guid.Empty)
        {
            var dv = await _dichVus.GetItemDichVuAsync(model.DichVuId.Value, tx.Transaction, tx.Connection, cancellationToken);
            if (dv is null)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(404, "Không tìm thấy dịch vụ được chọn.");
            }
            if (string.IsNullOrWhiteSpace(dienGiai))
                dienGiai = dv.TenDichVu;
            donGia = dv.DonGia ?? 0m;
        }

        if (string.IsNullOrWhiteSpace(dienGiai))
        {
            dienGiai = EnumExtensions.GetLoaiDongFolioDescription(model.LoaiDong);
        }

        if (model.LoaiDong == (int)LoaiDongFolioEnum.GiamGia && donGia > 0)
        {
            donGia = -donGia;
        }

        var thanhTienCheck = Math.Round(model.SoLuong * donGia, 0, MidpointRounding.AwayFromZero);
        if (model.LoaiDong is (int)LoaiDongFolioEnum.GiamGia or (int)LoaiDongFolioEnum.DieuChinh
            && Math.Abs(thanhTienCheck) > 200_000m)
        {
            var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
            if (!roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase))
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(403, "Giảm giá hoặc điều chỉnh doanh thu vượt ngưỡng 200.000đ cần Quản trị viên (Admin) duyệt.");
            }
        }

        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);

        var createLine = await _folios.CreateItemChiTietFolioAsync(
            new ChiTietFolio
            {
                FolioId = folio.FolioId.Value,
                LoaiDong = model.LoaiDong,
                DichVuId = model.DichVuId,
                DienGiai = dienGiai,
                SoLuong = model.SoLuong,
                DonGia = donGia,
                LyDoDieuChinh = model.LyDoDieuChinh?.Trim(),
                NgayNghiepVu = businessDate,
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!createLine.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return createLine;
        }

        await SyncFolioSettlementStatusAsync(folio.FolioId.Value, currentUser, tx.Transaction, tx.Connection, cancellationToken);

        var hanhDong = model.LoaiDong is (int)LoaiDongFolioEnum.GiamGia or (int)LoaiDongFolioEnum.DieuChinh
            ? "DieuChinhDoanhThu"
            : "ThemChiPhiFolio";

        var thanhTien = Math.Round(model.SoLuong * donGia, 0, MidpointRounding.AwayFromZero);
        await _nhatKy.GhiAsync(
            currentUser,
            "ChiTietFolio",
            createLine.Data,
            hanhDong,
            $"Folio {RoomDisplayHelper.FormatRoom(folio.SoPhong, folio.Tang)} ({folio.TenKhachHang}): {dienGiai} x{model.SoLuong:0.##} = {thanhTien:#,##0}đ"
            + (string.IsNullOrWhiteSpace(model.LyDoDieuChinh) ? "" : $" | Lý do: {model.LyDoDieuChinh.Trim()}"),
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return createLine;
    }

    public async Task<Result> SuaDongAsync(
        string currentUser,
        SuaDongFolioViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền sửa chi tiết Folio.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var existing = await _folios.GetItemChiTietFolioAsync(model.ChiTietFolioId, tx.Transaction, tx.Connection, cancellationToken);
        if (existing is null || existing.FolioId != model.FolioId)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy dòng chi tiết Folio cần sửa.");
        }

        var folio = await _folios.GetItemFolioAsync(model.FolioId, tx.Transaction, tx.Connection, cancellationToken);
        if (folio is null || folio.FolioId is null || folio.LuuTruId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy Folio.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(folio.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null || luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Chỉ được sửa chi tiết Folio khi khách đang lưu trú (chưa trả phòng).");
        }

        var loaiDong = existing.LoaiDong ?? (int)LoaiDongFolioEnum.DichVu;
        if (loaiDong is (int)LoaiDongFolioEnum.GiamGia or (int)LoaiDongFolioEnum.DieuChinh
            && string.IsNullOrWhiteSpace(model.LyDoDieuChinh))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Giảm giá hoặc điều chỉnh doanh thu bắt buộc phải nhập lý do.");
        }

        var donGia = model.DonGia;
        if (loaiDong == (int)LoaiDongFolioEnum.DichVu && existing.DichVuId.HasValue && existing.DichVuId.Value != Guid.Empty)
        {
            var dv = await _dichVus.GetItemDichVuAsync(existing.DichVuId.Value, tx.Transaction, tx.Connection, cancellationToken);
            donGia = dv?.DonGia ?? existing.DonGia ?? 0m;
        }
        else if (loaiDong == (int)LoaiDongFolioEnum.PhuThuQuaGio && folio.PhongId.HasValue)
        {
            var phong = await _phongs.GetItemPhongAsync(folio.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
            if (phong?.LoaiPhongId is not null)
            {
                var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken);
                if ((loaiPhong?.GiaPhuThuQuaGio ?? 0m) > 0m)
                {
                    donGia = loaiPhong!.GiaPhuThuQuaGio!.Value;
                }
            }
        }
        else if (loaiDong == (int)LoaiDongFolioEnum.GiamGia && donGia > 0m)
        {
            donGia = -donGia;
        }

        var newTotalCheck = Math.Round(model.SoLuong * donGia, 0, MidpointRounding.AwayFromZero);
        if (loaiDong is (int)LoaiDongFolioEnum.GiamGia or (int)LoaiDongFolioEnum.DieuChinh
            && Math.Abs(newTotalCheck) > 200_000m)
        {
            var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
            if (!roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase))
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(403, "Sửa giảm giá hoặc điều chỉnh doanh thu vượt ngưỡng 200.000đ cần Quản trị viên (Admin) duyệt.");
            }
        }

        var dienGiai = !string.IsNullOrWhiteSpace(model.DienGiai)
            ? model.DienGiai.Trim()
            : existing.DienGiai;

        var updateRes = await _folios.UpdateItemChiTietFolioAsync(
            new ChiTietFolio
            {
                ChiTietFolioId = model.ChiTietFolioId,
                FolioId = model.FolioId,
                DienGiai = dienGiai,
                SoLuong = model.SoLuong,
                DonGia = donGia,
                LyDoDieuChinh = model.LyDoDieuChinh?.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!updateRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return updateRes;
        }

        await SyncFolioSettlementStatusAsync(folio.FolioId.Value, currentUser, tx.Transaction, tx.Connection, cancellationToken);

        var newTotal = Math.Round(model.SoLuong * donGia, 0, MidpointRounding.AwayFromZero);
        var duLieuCu = $"DienGiai={existing.DienGiai}; SoLuong={existing.SoLuong:0.##}; DonGia={existing.DonGia:0}; ThanhTien={existing.ThanhTien:0}; LyDo={existing.LyDoDieuChinh}";
        var duLieuMoi = $"DienGiai={dienGiai}; SoLuong={model.SoLuong:0.##}; DonGia={donGia:0}; ThanhTien={newTotal:0}; LyDo={model.LyDoDieuChinh?.Trim()}";

        await _nhatKy.GhiAsync(
            currentUser,
            "ChiTietFolio",
            model.ChiTietFolioId,
            "SuaChiTietFolio",
            $"Sửa dòng Folio {RoomDisplayHelper.FormatRoom(folio.SoPhong, folio.Tang)} ({folio.TenKhachHang}): {dienGiai} | SL {(existing.SoLuong ?? 0m):0.##} -> {model.SoLuong:0.##}, Thành tiền {(existing.ThanhTien ?? 0m):#,##0}đ -> {newTotal:#,##0}đ",
            duLieuCu: duLieuCu,
            duLieuMoi: duLieuMoi,
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return updateRes;
    }

    public async Task<Result> XoaDongAsync(
        string currentUser,
        XoaDongFolioViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền xóa chi tiết Folio.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var existing = await _folios.GetItemChiTietFolioAsync(model.ChiTietFolioId, tx.Transaction, tx.Connection, cancellationToken);
        if (existing is null || existing.FolioId != model.FolioId)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy dòng chi tiết Folio cần xóa.");
        }

        var folio = await _folios.GetItemFolioAsync(model.FolioId, tx.Transaction, tx.Connection, cancellationToken);
        if (folio is null || folio.FolioId is null || folio.LuuTruId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy Folio.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(folio.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null || luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Chỉ được sửa hoặc xóa chi tiết Folio khi khách đang lưu trú (chưa trả phòng).");
        }

        var deleteRes = await _folios.DeleteItemChiTietFolioAsync(
            model.ChiTietFolioId,
            currentUser,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!deleteRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return deleteRes;
        }

        await SyncFolioSettlementStatusAsync(folio.FolioId.Value, currentUser, tx.Transaction, tx.Connection, cancellationToken);

        var duLieuCu = $"LoaiDong={existing.LoaiDong}; DienGiai={existing.DienGiai}; SoLuong={existing.SoLuong:0.##}; DonGia={existing.DonGia:0}; ThanhTien={existing.ThanhTien:0}; LyDo={existing.LyDoDieuChinh}";

        await _nhatKy.GhiAsync(
            currentUser,
            "ChiTietFolio",
            model.ChiTietFolioId,
            "XoaChiTietFolio",
            $"Xóa dòng Folio {RoomDisplayHelper.FormatRoom(folio.SoPhong, folio.Tang)} ({folio.TenKhachHang}): {existing.DienGiai} x{(existing.SoLuong ?? 0m):0.##} = {(existing.ThanhTien ?? 0m):#,##0}đ",
            duLieuCu: duLieuCu,
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return deleteRes;
    }

    private async Task SyncFolioSettlementStatusAsync(
        Guid folioId,
        string currentUser,
        System.Data.Common.DbTransaction transaction,
        System.Data.Common.DbConnection connection,
        CancellationToken cancellationToken)
    {
        var refreshed = await _folios.GetItemFolioAsync(folioId, transaction, connection, cancellationToken);
        if (refreshed is null) return;

        int? nextStatus = null;
        if (refreshed.ConNo <= 0m && refreshed.TrangThai == (int)TrangThaiFolioEnum.DangMo)
        {
            nextStatus = (int)TrangThaiFolioEnum.DaQuyetToan;
        }
        else if (refreshed.ConNo > 0m && refreshed.TrangThai == (int)TrangThaiFolioEnum.DaQuyetToan)
        {
            nextStatus = (int)TrangThaiFolioEnum.DangMo;
        }

        if (nextStatus.HasValue)
        {
            await _folios.UpdateItemFolioAsync(
                new Folio
                {
                    FolioId = folioId,
                    TrangThai = nextStatus.Value,
                    CurrentUser = currentUser
                },
                transaction,
                connection,
                cancellationToken);
        }
    }

    public async Task<Result<Guid>> GhiNhanThanhToanAsync(
        string currentUser,
        GhiNhanThanhToanViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Bạn không có quyền ghi nhận thanh toán.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var folio = await _folios.GetItemFolioAsync(model.FolioId, tx.Transaction, tx.Connection, cancellationToken);
        if (folio is null || folio.FolioId is null || folio.LuuTruId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy Folio.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(folio.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy lượt lưu trú gắn với Folio.");
        }

        if (luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO && folio.ConNo == 0m)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Khách đã trả phòng và thanh toán hoàn tất, Folio đã khóa chỉ cho phép xem lại.");
        }

        if (model.LoaiGiaoDich == (int)LoaiGiaoDichEnum.HoanTien)
        {
            if (string.IsNullOrWhiteSpace(model.LyDo))
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, "Hoàn tiền bắt buộc phải nhập lý do.");
            }
            if (model.SoTien > folio.TongDaThu)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, $"Số tiền hoàn ({model.SoTien:#,##0}đ) không được vượt quá tổng đã thu ({folio.TongDaThu:#,##0}đ).");
            }
        }

        Guid? openCaId = null;
        var openShifts = await _caThuNgans.GetListCaThuNganAsync(
            currentUser,
            (int)TrangThaiCaThuNganEnum.DangMo,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (openShifts.Count > 0 && openShifts[0].CaThuNganId is not null)
        {
            openCaId = openShifts[0].CaThuNganId;
        }
        else if (model.PhuongThuc == (int)PhuongThucThanhToanEnum.TienMat)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Giao dịch tiền mặt yêu cầu mở Ca thu ngân của bạn trước.");
        }

        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);

        var payRes = await _folios.CreateItemThanhToanAsync(
            new ThanhToan
            {
                FolioId = folio.FolioId.Value,
                CaThuNganId = openCaId,
                LoaiGiaoDich = model.LoaiGiaoDich,
                PhuongThuc = model.PhuongThuc,
                SoTien = model.SoTien,
                GiaoDichGocId = model.GiaoDichGocId,
                LyDo = model.LyDo?.Trim(),
                NgayNghiepVu = businessDate,
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!payRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return payRes;
        }

        await SyncFolioSettlementStatusAsync(folio.FolioId.Value, currentUser, tx.Transaction, tx.Connection, cancellationToken);

        await _nhatKy.GhiAsync(
            currentUser,
            "ThanhToan",
            payRes.Data,
            model.LoaiGiaoDich == (int)LoaiGiaoDichEnum.HoanTien ? "HoanTien" : "ThuTien",
            $"{EnumExtensions.GetLoaiGiaoDichDescription(model.LoaiGiaoDich)} {model.SoTien:#,##0}đ ({EnumExtensions.GetPhuongThucDescription(model.PhuongThuc)}) cho {RoomDisplayHelper.FormatRoom(folio.SoPhong, folio.Tang)} ({folio.TenKhachHang}).",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return payRes;
    }
}
