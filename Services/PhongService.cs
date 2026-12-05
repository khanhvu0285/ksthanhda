using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.PhieuTinhTiens;
using Hotel.Models.ViewModels.Phongs;

namespace Hotel.Services;

public sealed class PhongService : IPhongService
{
    private readonly IPhongRepository _phongs;
    private readonly ILoaiPhongRepository _loaiPhongs;
    private readonly ILichSuTrangThaiPhongRepository _lichSuTrangThaiPhongs;
    private readonly ILuuTruRepository _luuTrus;
    private readonly IDatPhongRepository _datPhongs;
    private readonly IKhachHangRepository _khachHangs;
    private readonly IPhieuTinhTienService _phieuTinhTienService;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly TransactionHelper _transactionHelper;
    private readonly BusinessDateProvider _businessDateProvider;
    private readonly INhatKyService _nhatKy;

    public PhongService(
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        ILichSuTrangThaiPhongRepository lichSuTrangThaiPhongs,
        ILuuTruRepository luuTrus,
        IDatPhongRepository datPhongs,
        IKhachHangRepository khachHangs,
        IPhieuTinhTienService phieuTinhTienService,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        TransactionHelper transactionHelper,
        BusinessDateProvider businessDateProvider,
        INhatKyService nhatKy)
    {
        _phongs = phongs;
        _loaiPhongs = loaiPhongs;
        _lichSuTrangThaiPhongs = lichSuTrangThaiPhongs;
        _luuTrus = luuTrus;
        _datPhongs = datPhongs;
        _khachHangs = khachHangs;
        _phieuTinhTienService = phieuTinhTienService;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _transactionHelper = transactionHelper;
        _businessDateProvider = businessDateProvider;
        _nhatKy = nhatKy;
    }

    public async Task<Result<PhongIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        Guid? loaiPhongIdFilter,
        int? trangThaiPhongFilter,
        int? tangFilter = null,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope is not (DataScope.All or DataScope.HousekeepingOnly))
        {
            return Result<PhongIndexViewModel>.Fail(403, "Tài khoản chưa được cấp quyền truy cập sơ đồ phòng.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);
        var isReceptionist = roles.Contains(Roles.Receptionist, StringComparer.OrdinalIgnoreCase);
        var chiBuongPhong = scope == DataScope.HousekeepingOnly;
        var coQuyenXemGia = isAdmin || isReceptionist;

        var rooms = await _phongs.GetListPhongAsync(
            tuKhoa?.Trim(),
            loaiPhongIdFilter,
            trangThaiPhongFilter,
            cancellationToken: cancellationToken);

        var filteredRooms = tangFilter.HasValue
            ? rooms.Where(r => (r.Tang ?? 1) == tangFilter.Value).ToList()
            : rooms;

        IReadOnlyList<Phong> items = coQuyenXemGia
            ? filteredRooms
            : filteredRooms.Select(r => new Phong
            {
                PhongId = r.PhongId,
                SoPhong = r.SoPhong,
                Tang = r.Tang,
                LoaiPhongId = r.LoaiPhongId,
                TenLoaiPhong = r.TenLoaiPhong,
                GiaGio = null,
                GiaQuaDem = null,
                GiaNgay = null,
                TrangThaiPhong = r.TrangThaiPhong,
                GhiChu = r.GhiChu
            }).ToList();

        var loaiPhongs = await _loaiPhongs.GetListLoaiPhongAsync(cancellationToken: cancellationToken);
        var loaiPhongOptions = loaiPhongs
            .Where(lp => lp.LoaiPhongId.HasValue && !string.IsNullOrWhiteSpace(lp.TenLoaiPhong))
            .OrderByDescending(lp => lp.TrangThai == (int)TrangThaiLoaiPhongEnum.HoatDong)
            .ThenBy(lp => lp.TenLoaiPhong)
            .Select(lp => new SelectOptionItem(
                lp.LoaiPhongId!.Value.ToString(),
                lp.TrangThai == (int)TrangThaiLoaiPhongEnum.HoatDong
                    ? lp.TenLoaiPhong!
                    : $"{lp.TenLoaiPhong} (Ngưng)"))
            .ToList();

        var trangThaiOptions = Enum.GetValues<TrangThaiPhongEnum>()
            .Select(s => new SelectOptionItem(
                ((int)s).ToString(),
                s.GetDescription()))
            .ToList();

        var coQuyenLeTan = scope == DataScope.All && (isAdmin || isReceptionist);

        var activeStaysByPhong = new Dictionary<Guid, LuuTru>();
        var pendingBookingsByPhong = new Dictionary<Guid, PendingBookingInfo>();
        IReadOnlyList<SelectOptionItem> khOptions = [];
        if (coQuyenLeTan)
        {
            var activeStays = await _luuTrus.GetListLuuTruAsync(
                trangThai: (int)TrangThaiLuuTruEnum.DangO,
                cancellationToken: cancellationToken);
            foreach (var st in activeStays)
            {
                if (st.PhongId.HasValue && !activeStaysByPhong.ContainsKey(st.PhongId.Value))
                {
                    activeStaysByPhong[st.PhongId.Value] = st;
                }
            }

            var bookings = (await _datPhongs.GetListDatPhongAsync(cancellationToken: cancellationToken))
                .Where(b => b.DatPhongId.HasValue
                            && b.TrangThai is (int)TrangThaiDatPhongEnum.ChoNhan or (int)TrangThaiDatPhongEnum.DaNhan)
                .OrderBy(b => b.NgayNhanDuKien ?? DateTime.MaxValue)
                .ToDictionary(b => b.DatPhongId!.Value, b => b);

            var hotelNow = _businessDateProvider.GetLocalNow();
            var bookingDetails = await _datPhongs.GetListChiTietDatPhongAsync(cancellationToken: cancellationToken);
            foreach (var bd in bookingDetails.Where(d =>
                         d.PhongId.HasValue
                         && d.DatPhongId.HasValue
                         && d.ChiTietDatPhongId.HasValue
                         && d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong))
            {
                if (pendingBookingsByPhong.ContainsKey(bd.PhongId!.Value)) continue;
                if (!bookings.TryGetValue(bd.DatPhongId!.Value, out var dp)) continue;

                pendingBookingsByPhong[bd.PhongId!.Value] = new PendingBookingInfo(
                    dp.DatPhongId!.Value,
                    bd.ChiTietDatPhongId!.Value,
                    dp.MaDatPhong ?? "",
                    dp.KhachHangId ?? Guid.Empty,
                    dp.TenKhachHang ?? "",
                    dp.SoDienThoai,
                    bd.HinhThucThue ?? (int)HinhThucThueEnum.TheoNgay,
                    bd.DonGiaDuKien ?? 0m,
                    dp.NgayNhanDuKien ?? hotelNow,
                    dp.NgayTraDuKien ?? hotelNow.AddDays(1),
                    dp.TongTienCoc ?? 0m);
            }

            var khs = await _khachHangs.GetListKhachHangAsync(trangThai: 1, cancellationToken: cancellationToken);
            khOptions = khs
                .Where(k => k.KhachHangId.HasValue)
                .Select(k => new SelectOptionItem(
                    k.KhachHangId!.Value.ToString(),
                    string.IsNullOrWhiteSpace(k.SoDienThoai) ? (k.HoTen ?? string.Empty) : $"{k.HoTen} ({k.SoDienThoai})"))
                .ToList();
        }

        var allStatusLogs = await _lichSuTrangThaiPhongs.GetListLichSuTrangThaiPhongAsync(cancellationToken: cancellationToken);
        var latestStatusLogsByPhong = allStatusLogs
            .Where(l => l.PhongId.HasValue)
            .GroupBy(l => l.PhongId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CreateDate).First());
        var latestCleanDoneLogsByPhong = allStatusLogs
            .Where(l => l.PhongId.HasValue && l.DenTrangThai == (int)TrangThaiPhongEnum.SanSangDonKhach)
            .GroupBy(l => l.PhongId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CreateDate).First());

        var allRoomsForCounts = (trangThaiPhongFilter.HasValue || tangFilter.HasValue)
            ? await _phongs.GetListPhongAsync(tuKhoa?.Trim(), loaiPhongIdFilter, null, cancellationToken: cancellationToken)
            : rooms;
        var roomsOnSelectedFloor = tangFilter.HasValue
            ? allRoomsForCounts.Where(r => (r.Tang ?? 1) == tangFilter.Value).ToList()
            : allRoomsForCounts;
        var statusCounts = roomsOnSelectedFloor
            .GroupBy(r => r.TrangThaiPhong ?? (int)TrangThaiPhongEnum.PhongTrong)
            .ToDictionary(g => g.Key, g => g.Count());
        var floorCounts = allRoomsForCounts
            .GroupBy(r => r.Tang ?? 1)
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.Count());
        var tangOptions = floorCounts
            .Select(kv => new SelectOptionItem(kv.Key.ToString(), $"Tầng {kv.Key} ({kv.Value})"))
            .ToList();

        var vm = new PhongIndexViewModel
        {
            Items = items,
            ActiveStaysByPhong = activeStaysByPhong,
            PendingBookingsByPhong = pendingBookingsByPhong,
            LatestStatusLogsByPhong = latestStatusLogsByPhong,
            LatestCleanDoneLogsByPhong = latestCleanDoneLogsByPhong,
            TuKhoa = tuKhoa?.Trim(),
            LoaiPhongIdFilter = loaiPhongIdFilter,
            TrangThaiPhongFilter = trangThaiPhongFilter,
            TangFilter = tangFilter,
            CoQuyenQuanTri = isAdmin,
            CoQuyenXemGia = coQuyenXemGia,
            CoQuyenLeTan = coQuyenLeTan,
            ChiBuongPhong = chiBuongPhong,
            LoaiPhongOptions = loaiPhongOptions,
            TrangThaiOptions = trangThaiOptions,
            TangOptions = tangOptions,
            KhachHangOptions = khOptions,
            CreateForm = new PhongSaveViewModel
            {
                TrangThaiPhong = (int)TrangThaiPhongEnum.PhongTrong
            },
            TotalAllCount = roomsOnSelectedFloor.Count,
            StatusCounts = statusCounts,
            FloorCounts = floorCounts
        };

        return Result<PhongIndexViewModel>.Ok(vm);
    }

    public async Task<Result<Guid>> SaveAsync(
        string currentUser,
        PhongSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            return Result<Guid>.Fail(403, "Chỉ Quản trị viên (Admin) mới được phép thêm hoặc sửa thông tin phòng.");
        }

        var soPhong = model.SoPhong?.Trim();
        if (string.IsNullOrWhiteSpace(soPhong))
        {
            return Result<Guid>.Fail(400, "Vui lòng nhập số phòng.");
        }

        if (model.LoaiPhongId is null || model.LoaiPhongId == Guid.Empty)
        {
            return Result<Guid>.Fail(400, "Vui lòng chọn loại phòng.");
        }

        var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(model.LoaiPhongId.Value, cancellationToken: cancellationToken);
        if (loaiPhong is null)
        {
            return Result<Guid>.Fail(404, "Loại phòng được chọn không tồn tại.");
        }

        var trangThai = Enum.IsDefined(typeof(TrangThaiPhongEnum), model.TrangThaiPhong)
            ? model.TrangThaiPhong
            : (int)TrangThaiPhongEnum.PhongTrong;

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        if (model.PhongId is null || model.PhongId == Guid.Empty)
        {
            var newPhong = new Phong
            {
                SoPhong = soPhong,
                Tang = model.Tang,
                LoaiPhongId = model.LoaiPhongId,
                TrangThaiPhong = trangThai,
                GhiChu = model.GhiChu?.Trim(),
                CurrentUser = currentUser
            };

            var createRes = await _phongs.CreateItemPhongAsync(newPhong, tx.Transaction, tx.Connection, cancellationToken);
            if (!createRes.Success || createRes.Data == Guid.Empty)
            {
                await tx.RollbackAsync(cancellationToken);
                return createRes;
            }

            var historyRes = await _lichSuTrangThaiPhongs.CreateItemLichSuTrangThaiPhongAsync(
                new LichSuTrangThaiPhong
                {
                    PhongId = createRes.Data,
                    TuTrangThai = null,
                    DenTrangThai = trangThai,
                    HanhDongNguon = "KhoiTaoPhong",
                    GhiChu = string.IsNullOrWhiteSpace(model.GhiChu)
                        ? "Khởi tạo phòng mới"
                        : model.GhiChu.Trim(),
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!historyRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(historyRes.Code, historyRes.Message ?? "Không thể ghi lịch sử khởi tạo phòng.");
            }

            await _nhatKy.GhiAsync(
                currentUser,
                "Phong",
                createRes.Data,
                "ThemPhong",
                $"Thêm phòng {RoomDisplayHelper.FormatRoom(soPhong, model.Tang)}.",
                duLieuMoi: $"SoPhong={soPhong}; Tang={model.Tang}; LoaiPhongId={model.LoaiPhongId}; TrangThaiPhong={trangThai}; GhiChu={model.GhiChu}",
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);

            await tx.CommitAsync(cancellationToken);
            return Result<Guid>.Ok(createRes.Data, createRes.Message);
        }

        var existing = await _phongs.GetItemPhongAsync(
            model.PhongId.Value.ToString(),
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (existing is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy phòng cần cập nhật.");
        }

        var updatedPhong = new Phong
        {
            PhongId = model.PhongId,
            SoPhong = soPhong,
            Tang = model.Tang,
            LoaiPhongId = model.LoaiPhongId,
            TrangThaiPhong = trangThai,
            GhiChu = model.GhiChu?.Trim(),
            CurrentUser = currentUser
        };

        var updateRes = await _phongs.UpdateItemPhongAsync(updatedPhong, tx.Transaction, tx.Connection, cancellationToken);
        if (!updateRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(updateRes.Code, updateRes.Message ?? "Không thể cập nhật thông tin phòng.", updateRes.Errors);
        }

        if (existing.TrangThaiPhong != trangThai)
        {
            var historyRes = await _lichSuTrangThaiPhongs.CreateItemLichSuTrangThaiPhongAsync(
                new LichSuTrangThaiPhong
                {
                    PhongId = model.PhongId.Value,
                    TuTrangThai = existing.TrangThaiPhong,
                    DenTrangThai = trangThai,
                    HanhDongNguon = "AdminCapNhatPhong",
                    GhiChu = model.GhiChu?.Trim(),
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!historyRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(historyRes.Code, historyRes.Message ?? "Không thể ghi lịch sử thay đổi trạng thái phòng.");
            }
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "Phong",
            model.PhongId.Value,
            "SuaPhong",
            $"Cập nhật phòng {RoomDisplayHelper.FormatRoom(soPhong, model.Tang)}.",
            duLieuCu: $"SoPhong={existing.SoPhong}; Tang={existing.Tang}; LoaiPhongId={existing.LoaiPhongId}; TrangThaiPhong={existing.TrangThaiPhong}; GhiChu={existing.GhiChu}",
            duLieuMoi: $"SoPhong={soPhong}; Tang={model.Tang}; LoaiPhongId={model.LoaiPhongId}; TrangThaiPhong={trangThai}; GhiChu={model.GhiChu}",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result<Guid>.Ok(model.PhongId.Value, updateRes.Message);
    }

    public async Task<Result> ChangeTrangThaiAsync(
        string currentUser,
        PhongDoiTrangThaiViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope is not (DataScope.All or DataScope.HousekeepingOnly))
        {
            return Result.Fail(403, "Bạn không có quyền đổi trạng thái phòng.");
        }

        if (model.PhongId == Guid.Empty)
        {
            return Result.Fail(400, "Mã phòng không hợp lệ.");
        }

        if (!Enum.IsDefined(typeof(TrangThaiPhongEnum), model.TrangThaiMoi))
        {
            return Result.Fail(400, "Trạng thái phòng không hợp lệ.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);
        var isReceptionist = roles.Contains(Roles.Receptionist, StringComparer.OrdinalIgnoreCase);
        var chiBuongPhong = scope == DataScope.HousekeepingOnly;

        if (chiBuongPhong)
        {
            var targetStatus = (TrangThaiPhongEnum)model.TrangThaiMoi;
            if (targetStatus is not (TrangThaiPhongEnum.ChoDonPhong or TrangThaiPhongEnum.DangVeSinh or TrangThaiPhongEnum.SanSangDonKhach))
            {
                return Result.Fail(403, "Buồng phòng chỉ được phép chuyển sang Chờ dọn phòng, Đang vệ sinh hoặc Sẵn sàng đón khách.");
            }
        }
        else if (!isAdmin && isReceptionist)
        {
            if (model.TrangThaiMoi == (int)TrangThaiPhongEnum.NgungSuDung)
            {
                return Result.Fail(403, "Chỉ Quản trị viên (Admin) mới được phép chuyển phòng sang Ngưng sử dụng.");
            }
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var existing = await _phongs.GetItemPhongAsync(
            model.PhongId.ToString(),
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (existing is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phòng.");
        }

        if (chiBuongPhong && existing.TrangThaiPhong is (int)TrangThaiPhongEnum.DangCoKhach or (int)TrangThaiPhongEnum.DaDat or (int)TrangThaiPhongEnum.NgungSuDung)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(403, "Buồng phòng không được phép tự đổi trạng thái phòng đang có khách, đang giữ chỗ hoặc đã ngưng sử dụng.");
        }

        if (existing.TrangThaiPhong == (int)TrangThaiPhongEnum.DaDat
            && model.TrangThaiMoi != (int)TrangThaiPhongEnum.DaDat)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(409, $"Phòng {RoomDisplayHelper.FormatRoom(existing.SoPhong, existing.Tang)} đang được giữ cho đặt phòng. Vui lòng xử lý qua luồng Đặt phòng/Nhận phòng.");
        }

        if (model.TrangThaiMoi != (int)TrangThaiPhongEnum.DangCoKhach)
        {
            var activeStays = await _luuTrus.GetListLuuTruAsync(
                phongId: existing.PhongId,
                trangThai: (int)TrangThaiLuuTruEnum.DangO,
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);

            if (activeStays.Count > 0)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(409, $"Phòng {RoomDisplayHelper.FormatRoom(existing.SoPhong, existing.Tang)} đang có khách lưu trú ({activeStays[0].TenKhachHang}). Vui lòng dùng chức năng Trả phòng thay vì đổi trạng thái thủ công.");
            }
        }

        var oldStatus = existing.TrangThaiPhong;

        var updatedPhong = new Phong
        {
            PhongId = existing.PhongId,
            SoPhong = existing.SoPhong,
            Tang = existing.Tang,
            LoaiPhongId = existing.LoaiPhongId,
            TrangThaiPhong = model.TrangThaiMoi,
            GhiChu = existing.GhiChu,
            CurrentUser = currentUser
        };

        var updateRes = await _phongs.UpdateItemPhongAsync(updatedPhong, tx.Transaction, tx.Connection, cancellationToken);
        if (!updateRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return updateRes;
        }

        var historyRes = await _lichSuTrangThaiPhongs.CreateItemLichSuTrangThaiPhongAsync(
            new LichSuTrangThaiPhong
            {
                PhongId = existing.PhongId,
                TuTrangThai = oldStatus,
                DenTrangThai = model.TrangThaiMoi,
                HanhDongNguon = chiBuongPhong ? "BuongPhongCapNhat" : "CapNhatTrangThai",
                GhiChu = model.GhiChu?.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!historyRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(historyRes.Code, historyRes.Message ?? "Không thể ghi lịch sử đổi trạng thái phòng.");
        }

        await tx.CommitAsync(cancellationToken);
        return Result.Ok($"Đã cập nhật phòng {RoomDisplayHelper.FormatRoom(existing.SoPhong, existing.Tang)} sang trạng thái {EnumExtensions.GetTrangThaiPhongDescription(model.TrangThaiMoi)}.");
    }

    public async Task<Result> DeleteAsync(
        string currentUser,
        Guid phongId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsAdminAsync(currentUser, cancellationToken))
        {
            return Result.Fail(403, "Chỉ Quản trị viên (Admin) mới được phép xóa phòng.");
        }

        if (phongId == Guid.Empty)
        {
            return Result.Fail(400, "Mã phòng không hợp lệ.");
        }

        var existing = await _phongs.GetItemPhongAsync(phongId.ToString(), cancellationToken: cancellationToken);
        if (existing is null)
        {
            return Result.Fail(404, "Không tìm thấy phòng cần xóa.");
        }

        var deleteRes = await _phongs.DeleteItemPhongAsync(phongId, cancellationToken: cancellationToken);
        if (deleteRes.Success)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "Phong",
                phongId,
                "XoaPhong",
                $"Xóa phòng {RoomDisplayHelper.FormatRoom(existing.SoPhong, existing.Tang)}.",
                duLieuCu: $"SoPhong={existing.SoPhong}; Tang={existing.Tang}; LoaiPhongId={existing.LoaiPhongId}; TrangThaiPhong={existing.TrangThaiPhong}; GhiChu={existing.GhiChu}",
                cancellationToken: cancellationToken);
        }
        return deleteRes;
    }

    public async Task<Result<IReadOnlyList<LichSuTrangThaiPhong>>> GetLichSuAsync(
        string currentUser,
        Guid? phongId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope is not (DataScope.All or DataScope.HousekeepingOnly))
        {
            return Result<IReadOnlyList<LichSuTrangThaiPhong>>.Fail(403, "Bạn không có quyền xem lịch sử trạng thái phòng.");
        }

        if (phongId.HasValue && phongId.Value != Guid.Empty)
        {
            var existing = await _phongs.GetItemPhongAsync(phongId.Value.ToString(), cancellationToken: cancellationToken);
            if (existing is null)
            {
                return Result<IReadOnlyList<LichSuTrangThaiPhong>>.Fail(404, "Không tìm thấy phòng.");
            }
        }

        var history = await _lichSuTrangThaiPhongs.GetListLichSuTrangThaiPhongAsync(phongId, cancellationToken: cancellationToken);
        return Result<IReadOnlyList<LichSuTrangThaiPhong>>.Ok(history);
    }

    public async Task<Result<PhieuTinhTienDetailViewModel>> GetStayDetailAsync(
        string currentUser,
        Guid luuTruId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<PhieuTinhTienDetailViewModel>.Fail(403, "Bạn không có quyền xem thông tin khách lưu trú và dịch vụ.");
        }

        if (luuTruId == Guid.Empty)
        {
            return Result<PhieuTinhTienDetailViewModel>.Fail(400, "Mã lưu trú không hợp lệ.");
        }

        return await _phieuTinhTienService.GetDetailAsync(currentUser, luuTruId, cancellationToken);
    }

    private async Task<bool> IsAdminAsync(string currentUser, CancellationToken cancellationToken)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All) return false;

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        return Roles.IsSupervisorOrAdmin(roles);
    }
}
