using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.PhieuTinhTiens;

namespace Hotel.Services;

public sealed class PhieuTinhTienService : IPhieuTinhTienService
{
    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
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
    private readonly IHoaDonTaiChinhRepository _hoaDons;
    private readonly IHoaDonTaiChinhService _hoaDonService;

    public PhieuTinhTienService(
        IPhieuTinhTienRepository phieuTinhTiens,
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
        IRoomChargeService roomCharges,
        IHoaDonTaiChinhRepository hoaDons,
        IHoaDonTaiChinhService hoaDonService)
    {
        _phieuTinhTiens = phieuTinhTiens;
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
        _hoaDons = hoaDons;
        _hoaDonService = hoaDonService;
    }

    public async Task<Result<PhieuTinhTienIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? ngayFilter,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<PhieuTinhTienIndexViewModel>.Fail(403, "Bạn không có quyền xem danh sách phiếu tính tiền.");
        }

        var items = await _phieuTinhTiens.GetListPhieuTinhTienAsync(ngayFilter, trangThaiFilter, cancellationToken: cancellationToken);
        if (items.Count > 0)
        {
            var phieuByLuuTru = items
                .Where(f => f.LuuTruId.HasValue)
                .ToDictionary(f => f.LuuTruId!.Value, f => f);

            var activeStays = await _luuTrus.GetListLuuTruAsync(
                null,
                null,
                (int)TrangThaiLuuTruEnum.DangO,
                cancellationToken: cancellationToken);

            var (anyUpdated, _) = await _roomCharges.SyncActiveStaysAsync(
                activeStays,
                phieuByLuuTru,
                currentUser,
                cancellationToken);

            if (anyUpdated)
            {
                items = await _phieuTinhTiens.GetListPhieuTinhTienAsync(ngayFilter, trangThaiFilter, cancellationToken: cancellationToken);
            }
        }

        var allItems = trangThaiFilter.HasValue
            ? await _phieuTinhTiens.GetListPhieuTinhTienAsync(ngayFilter, null, cancellationToken: cancellationToken)
            : items;
        var statusCounts = allItems
            .GroupBy(x => x.TrangThai ?? (int)TrangThaiPhieuTinhTienEnum.DangMo)
            .ToDictionary(g => g.Key, g => g.Count());

        return Result<PhieuTinhTienIndexViewModel>.Ok(new PhieuTinhTienIndexViewModel
        {
            Items = items,
            NgayFilter = ngayFilter,
            TrangThaiFilter = trangThaiFilter,
            TotalAllCount = allItems.Count,
            StatusCounts = statusCounts,
            TongConNoAll = allItems.Where(x => x.ConNo > 0).Sum(x => x.ConNo)
        });
    }

    public async Task<Result<PhieuTinhTienDetailViewModel>> GetDetailAsync(
        string currentUser,
        Guid keyId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<PhieuTinhTienDetailViewModel>.Fail(403, "Bạn không có quyền xem chi tiết phiếu tính tiền.");
        }

        var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(keyId, cancellationToken: cancellationToken);
        if (phieu is null || phieu.PhieuTinhTienId is null || phieu.LuuTruId is null)
        {
            return Result<PhieuTinhTienDetailViewModel>.Fail(404, "Không tìm thấy phiếu tính tiền.");
        }

        var phieuId = phieu.PhieuTinhTienId.Value;
        var luuTruId = phieu.LuuTruId.Value;

        var luuTru = await _luuTrus.GetItemLuuTruAsync(luuTruId, cancellationToken: cancellationToken)
            ?? new LuuTru();
        var chiTiet = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(phieuId, cancellationToken: cancellationToken);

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

        // Tự động tính lại SL (giờ/đêm/ngày) cho các dòng Tiền phòng khi mở Phiếu tính tiền.
        var now = _businessDateProvider.GetLocalNow();
        var syncedLines = await _roomCharges.SyncAsync(
            phieu,
            luuTru,
            chiTiet,
            currentUser,
            cancellationToken: cancellationToken,
            endOverride: now,
            giaPhuThuQuaGio: giaPhuThuQuaGio);
        if (syncedLines > 0)
        {
            phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(phieuId, cancellationToken: cancellationToken) ?? phieu;
            chiTiet = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(phieuId, cancellationToken: cancellationToken);
        }

        var durationSummary = _roomCharges.BuildStayDurationSummary(luuTru, giaPhuThuQuaGio, now, chiTiet);

        var thanhToans = await _phieuTinhTiens.GetListThanhToanAsync(phieuId, cancellationToken: cancellationToken);
        var phanBoCocs = await _phieuTinhTiens.GetListPhanBoCocAsync(phieuTinhTienId: phieuId, cancellationToken: cancellationToken);
        var doiPhongs = await _luuTrus.GetListLichSuDoiPhongAsync(luuTruId, cancellationToken: cancellationToken);
        var khachTrongPhongs = await _luuTrus.GetListLuuTruKhachAsync(luuTruId, cancellationToken: cancellationToken);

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
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);
        var hoaDon = await _hoaDons.GetItemHoaDonTaiChinhAsync(phieuId, cancellationToken: cancellationToken);

        return Result<PhieuTinhTienDetailViewModel>.Ok(new PhieuTinhTienDetailViewModel
        {
            PhieuTinhTien = phieu,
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
            CoQuyenQuanTri = isAdmin,
            ThoiGianOInfo = durationSummary,
            HoaDonTaiChinh = hoaDon
        });
    }

    public async Task<Result<Guid>> ThemDongAsync(
        string currentUser,
        ThemDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Bạn không có quyền thêm chi phí vào phiếu tính tiền.");
        }

        if (!Enum.IsDefined(typeof(LoaiDongPhieuTinhTienEnum), model.LoaiDong))
        {
            return Result<Guid>.Fail(400, "Loại dòng chi phí không hợp lệ.");
        }

        if (model.LoaiDong is (int)LoaiDongPhieuTinhTienEnum.GiamGia or (int)LoaiDongPhieuTinhTienEnum.DieuChinh
            && string.IsNullOrWhiteSpace(model.LyDoDieuChinh))
        {
            return Result<Guid>.Fail(400, "Giảm giá hoặc điều chỉnh doanh thu bắt buộc phải nhập lý do.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(model.PhieuTinhTienId, tx.Transaction, tx.Connection, cancellationToken);
        if (phieu is null || phieu.PhieuTinhTienId is null || phieu.LuuTruId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy phiếu tính tiền.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(phieu.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null || luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Phòng đã trả, chỉ được xem lại thông tin phiếu tính tiền, không thể thêm dịch vụ hoặc phụ thu.");
        }

        var dienGiai = model.DienGiai?.Trim();
        var donGia = model.DonGia;

        if (model.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.PhuThuQuaGio)
        {
            if (phieu.PhongId.HasValue)
            {
                var phong = await _phongs.GetItemPhongAsync(phieu.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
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
                dienGiai = $"Phụ thu quá giờ {RoomDisplayHelper.FormatRoom(phieu.SoPhong, phieu.Tang)}";
            }
        }
        else if (model.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.DichVu && model.DichVuId.HasValue && model.DichVuId.Value != Guid.Empty)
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
            dienGiai = EnumExtensions.GetLoaiDongPhieuTinhTienDescription(model.LoaiDong);
        }

        if (model.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.GiamGia && donGia > 0)
        {
            donGia = -donGia;
        }

        if (donGia < 0m && model.LoaiDong is not ((int)LoaiDongPhieuTinhTienEnum.GiamGia or (int)LoaiDongPhieuTinhTienEnum.DieuChinh))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Đơn giá không được âm. Vui lòng dùng loại dòng Giảm giá/Điều chỉnh và nhập lý do.");
        }

        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);

        var createLine = await _phieuTinhTiens.CreateItemChiTietPhieuTinhTienAsync(
            new ChiTietPhieuTinhTien
            {
                PhieuTinhTienId = phieu.PhieuTinhTienId.Value,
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

        await SyncSettlementStatusAsync(phieu.PhieuTinhTienId.Value, currentUser, tx.Transaction, tx.Connection, cancellationToken);

        var hanhDong = model.LoaiDong is (int)LoaiDongPhieuTinhTienEnum.GiamGia or (int)LoaiDongPhieuTinhTienEnum.DieuChinh
            ? "DieuChinhDoanhThu"
            : "ThemChiPhiPhieuTinhTien";

        var thanhTien = Math.Round(model.SoLuong * donGia, 0, MidpointRounding.AwayFromZero);
        await _nhatKy.GhiAsync(
            currentUser,
            "ChiTietPhieuTinhTien",
            createLine.Data,
            hanhDong,
            $"Phiếu tính tiền {RoomDisplayHelper.FormatRoom(phieu.SoPhong, phieu.Tang)} ({phieu.TenKhachHang}): {dienGiai} x{model.SoLuong:0.##} = {thanhTien:#,##0}đ"
            + (string.IsNullOrWhiteSpace(model.LyDoDieuChinh) ? "" : $" | Lý do: {model.LyDoDieuChinh.Trim()}"),
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return createLine;
    }

    public async Task<Result> SuaDongAsync(
        string currentUser,
        SuaDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền sửa chi tiết phiếu tính tiền.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var existing = await _phieuTinhTiens.GetItemChiTietPhieuTinhTienAsync(model.ChiTietPhieuTinhTienId, tx.Transaction, tx.Connection, cancellationToken);
        if (existing is null || existing.PhieuTinhTienId != model.PhieuTinhTienId)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy dòng chi tiết phiếu tính tiền cần sửa.");
        }

        if (existing.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.TienPhong)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Không thể sửa dòng tiền phòng. Vui lòng dùng chức năng đổi phòng hoặc điều chỉnh phù hợp.");
        }

        var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(model.PhieuTinhTienId, tx.Transaction, tx.Connection, cancellationToken);
        if (phieu is null || phieu.PhieuTinhTienId is null || phieu.LuuTruId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phiếu tính tiền.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(phieu.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null || luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Chỉ được sửa chi tiết phiếu tính tiền khi khách đang lưu trú (chưa trả phòng).");
        }

        var loaiDong = existing.LoaiDong ?? (int)LoaiDongPhieuTinhTienEnum.DichVu;
        if (loaiDong is (int)LoaiDongPhieuTinhTienEnum.GiamGia or (int)LoaiDongPhieuTinhTienEnum.DieuChinh
            && string.IsNullOrWhiteSpace(model.LyDoDieuChinh))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Giảm giá hoặc điều chỉnh doanh thu bắt buộc phải nhập lý do.");
        }

        var donGia = model.DonGia;
        if (loaiDong == (int)LoaiDongPhieuTinhTienEnum.DichVu && existing.DichVuId.HasValue && existing.DichVuId.Value != Guid.Empty)
        {
            var dv = await _dichVus.GetItemDichVuAsync(existing.DichVuId.Value, tx.Transaction, tx.Connection, cancellationToken);
            donGia = dv?.DonGia ?? existing.DonGia ?? 0m;
        }
        else if (loaiDong == (int)LoaiDongPhieuTinhTienEnum.PhuThuQuaGio && phieu.PhongId.HasValue)
        {
            var phong = await _phongs.GetItemPhongAsync(phieu.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
            if (phong?.LoaiPhongId is not null)
            {
                var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken);
                if (loaiPhong?.GiaPhuThuQuaGio is decimal overtimeRate && overtimeRate > 0m)
                {
                    donGia = overtimeRate;
                }
            }
        }
        else if (loaiDong == (int)LoaiDongPhieuTinhTienEnum.GiamGia && donGia > 0m)
        {
            donGia = -donGia;
        }

        if (donGia < 0m && loaiDong is not ((int)LoaiDongPhieuTinhTienEnum.GiamGia or (int)LoaiDongPhieuTinhTienEnum.DieuChinh))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Đơn giá không được âm. Vui lòng dùng loại dòng Giảm giá/Điều chỉnh và nhập lý do.");
        }

        var dienGiai = !string.IsNullOrWhiteSpace(model.DienGiai)
            ? model.DienGiai.Trim()
            : existing.DienGiai;

        var updateRes = await _phieuTinhTiens.UpdateItemChiTietPhieuTinhTienAsync(
            new ChiTietPhieuTinhTien
            {
                ChiTietPhieuTinhTienId = model.ChiTietPhieuTinhTienId,
                PhieuTinhTienId = model.PhieuTinhTienId,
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

        await SyncSettlementStatusAsync(phieu.PhieuTinhTienId.Value, currentUser, tx.Transaction, tx.Connection, cancellationToken);

        var newTotal = Math.Round(model.SoLuong * donGia, 0, MidpointRounding.AwayFromZero);
        var duLieuCu = $"DienGiai={existing.DienGiai}; SoLuong={existing.SoLuong:0.##}; DonGia={existing.DonGia:0}; ThanhTien={existing.ThanhTien:0}; LyDo={existing.LyDoDieuChinh}";
        var duLieuMoi = $"DienGiai={dienGiai}; SoLuong={model.SoLuong:0.##}; DonGia={donGia:0}; ThanhTien={newTotal:0}; LyDo={model.LyDoDieuChinh?.Trim()}";

        await _nhatKy.GhiAsync(
            currentUser,
            "ChiTietPhieuTinhTien",
            model.ChiTietPhieuTinhTienId,
            "SuaChiTietPhieuTinhTien",
            $"Sửa dòng phiếu tính tiền {RoomDisplayHelper.FormatRoom(phieu.SoPhong, phieu.Tang)} ({phieu.TenKhachHang}): {dienGiai} | SL {(existing.SoLuong ?? 0m):0.##} -> {model.SoLuong:0.##}, Thành tiền {(existing.ThanhTien ?? 0m):#,##0}đ -> {newTotal:#,##0}đ"
            + (string.IsNullOrWhiteSpace(model.LyDoDieuChinh) ? "" : $" | Lý do: {model.LyDoDieuChinh.Trim()}"),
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
        XoaDongPhieuTinhTienViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền xóa chi tiết phiếu tính tiền.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var existing = await _phieuTinhTiens.GetItemChiTietPhieuTinhTienAsync(model.ChiTietPhieuTinhTienId, tx.Transaction, tx.Connection, cancellationToken);
        if (existing is null || existing.PhieuTinhTienId != model.PhieuTinhTienId)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy dòng chi tiết phiếu tính tiền cần xóa.");
        }

        if (existing.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.TienPhong)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Không thể xóa dòng tiền phòng. Vui lòng dùng chức năng đổi phòng hoặc điều chỉnh phù hợp.");
        }

        var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(model.PhieuTinhTienId, tx.Transaction, tx.Connection, cancellationToken);
        if (phieu is null || phieu.PhieuTinhTienId is null || phieu.LuuTruId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phiếu tính tiền.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(phieu.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null || luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Chỉ được sửa hoặc xóa chi tiết phiếu tính tiền khi khách đang lưu trú (chưa trả phòng).");
        }

        var deleteRes = await _phieuTinhTiens.DeleteItemChiTietPhieuTinhTienAsync(
            model.ChiTietPhieuTinhTienId,
            currentUser,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!deleteRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return deleteRes;
        }

        await SyncSettlementStatusAsync(phieu.PhieuTinhTienId.Value, currentUser, tx.Transaction, tx.Connection, cancellationToken);

        var duLieuCu = $"LoaiDong={existing.LoaiDong}; DienGiai={existing.DienGiai}; SoLuong={existing.SoLuong:0.##}; DonGia={existing.DonGia:0}; ThanhTien={existing.ThanhTien:0}; LyDo={existing.LyDoDieuChinh}";

        await _nhatKy.GhiAsync(
            currentUser,
            "ChiTietPhieuTinhTien",
            model.ChiTietPhieuTinhTienId,
            "XoaChiTietPhieuTinhTien",
            $"Xóa dòng phiếu tính tiền {RoomDisplayHelper.FormatRoom(phieu.SoPhong, phieu.Tang)} ({phieu.TenKhachHang}): {existing.DienGiai} x{(existing.SoLuong ?? 0m):0.##} = {(existing.ThanhTien ?? 0m):#,##0}đ",
            duLieuCu: duLieuCu,
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return deleteRes;
    }

    private async Task SyncSettlementStatusAsync(
        Guid phieuTinhTienId,
        string currentUser,
        System.Data.Common.DbTransaction transaction,
        System.Data.Common.DbConnection connection,
        CancellationToken cancellationToken)
    {
        var refreshed = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(phieuTinhTienId, transaction, connection, cancellationToken);
        if (refreshed is null) return;

        int? nextStatus = null;
        if (refreshed.ConNo <= 0m && refreshed.TrangThai == (int)TrangThaiPhieuTinhTienEnum.DangMo)
        {
            nextStatus = (int)TrangThaiPhieuTinhTienEnum.DaQuyetToan;
        }
        else if (refreshed.ConNo > 0m && refreshed.TrangThai == (int)TrangThaiPhieuTinhTienEnum.DaQuyetToan)
        {
            nextStatus = (int)TrangThaiPhieuTinhTienEnum.DangMo;
        }

        if (nextStatus.HasValue)
        {
            await _phieuTinhTiens.UpdateItemPhieuTinhTienAsync(
                new PhieuTinhTien
                {
                    PhieuTinhTienId = phieuTinhTienId,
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

        var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(model.PhieuTinhTienId, tx.Transaction, tx.Connection, cancellationToken);
        if (phieu is null || phieu.PhieuTinhTienId is null || phieu.LuuTruId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy phiếu tính tiền.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(phieu.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy lượt lưu trú gắn với phiếu tính tiền.");
        }

        if (luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO && phieu.ConNo == 0m)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Khách đã trả phòng và thanh toán hoàn tất, phiếu tính tiền đã khóa chỉ cho phép xem lại.");
        }

        if (model.LoaiGiaoDich == (int)LoaiGiaoDichEnum.HoanTien)
        {
            if (string.IsNullOrWhiteSpace(model.GhiChu))
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, "Hoàn tiền bắt buộc phải nhập ghi chú / lý do.");
            }
            if (model.SoTien > phieu.TongDaThu)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, $"Số tiền hoàn ({model.SoTien:#,##0}đ) không được vượt quá tổng đã thu ({phieu.TongDaThu:#,##0}đ).");
            }
        }

        if (model.LoaiGiaoDich == (int)LoaiGiaoDichEnum.ThuTien)
        {
            var conNoHienTai = Math.Max(0m, phieu.ConNo);
            if (model.SoTien > conNoHienTai)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, $"Số tiền thu ({model.SoTien:#,##0}đ) vượt quá công nợ hiện tại ({conNoHienTai:#,##0}đ). Vui lòng điều chỉnh số tiền hoặc dùng chức năng Hoàn tiền.");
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

        var payRes = await _phieuTinhTiens.CreateItemThanhToanAsync(
            new ThanhToan
            {
                PhieuTinhTienId = phieu.PhieuTinhTienId.Value,
                CaThuNganId = openCaId,
                LoaiGiaoDich = model.LoaiGiaoDich,
                PhuongThuc = model.PhuongThuc,
                SoTien = model.SoTien,
                GiaoDichGocId = model.GiaoDichGocId,
                GhiChu = model.GhiChu?.Trim(),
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

        if (model.LoaiGiaoDich == (int)LoaiGiaoDichEnum.ThuTien && model.CoXuatHoaDon)
        {
            var invRes = await _hoaDonService.UpsertInTransactionAsync(
                phieu.PhieuTinhTienId.Value,
                model.TenDonVi,
                model.MaSoThue,
                model.DiaChi,
                model.EmailNhan,
                phieu.TongChiPhi,
                EnumExtensions.GetPhuongThucDescription(model.PhuongThuc),
                0m,
                false,
                null,
                model.GhiChu,
                currentUser,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!invRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(invRes.Code, invRes.Message ?? "Vui lòng nhập đầy đủ thông tin công ty để xuất hóa đơn.");
            }

            if (!luuTru.CoXuatHoaDon && luuTru.LuuTruId.HasValue)
            {
                await _luuTrus.UpdateItemLuuTruAsync(
                    new LuuTru
                    {
                        LuuTruId = luuTru.LuuTruId.Value,
                        CoXuatHoaDon = true,
                        CurrentUser = currentUser
                    },
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);
            }
        }

        await SyncSettlementStatusAsync(phieu.PhieuTinhTienId.Value, currentUser, tx.Transaction, tx.Connection, cancellationToken);

        await _nhatKy.GhiAsync(
            currentUser,
            "ThanhToan",
            payRes.Data,
            model.LoaiGiaoDich == (int)LoaiGiaoDichEnum.HoanTien ? "HoanTien" : "ThuTien",
            $"{EnumExtensions.GetLoaiGiaoDichDescription(model.LoaiGiaoDich)} {model.SoTien:#,##0}đ ({EnumExtensions.GetPhuongThucDescription(model.PhuongThuc)}) cho {RoomDisplayHelper.FormatRoom(phieu.SoPhong, phieu.Tang)} ({phieu.TenKhachHang}).",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return payRes;
    }
}
