using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.CanhBaos;

namespace Hotel.Services;

public sealed class CanhBaoDoiSoatService : ICanhBaoDoiSoatService
{
    private readonly ICanhBaoDoiSoatRepository _canhBaos;
    private readonly IPhongRepository _phongs;
    private readonly ILuuTruRepository _luuTrus;
    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
    private readonly IDichVuRepository _dichVus;
    private readonly ILichSuTrangThaiPhongRepository _lichSuTrangThaiPhongs;
    private readonly IUserAccountRepository _userAccounts;
    private readonly INhatKyService _nhatKy;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly TransactionHelper _transactionHelper;
    private readonly BusinessDateProvider _businessDateProvider;

    public CanhBaoDoiSoatService(
        ICanhBaoDoiSoatRepository canhBaos,
        IPhongRepository phongs,
        ILuuTruRepository luuTrus,
        IPhieuTinhTienRepository phieuTinhTiens,
        IDichVuRepository dichVus,
        ILichSuTrangThaiPhongRepository lichSuTrangThaiPhongs,
        IUserAccountRepository userAccounts,
        INhatKyService nhatKy,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        TransactionHelper transactionHelper,
        BusinessDateProvider businessDateProvider)
    {
        _canhBaos = canhBaos;
        _phongs = phongs;
        _luuTrus = luuTrus;
        _phieuTinhTiens = phieuTinhTiens;
        _dichVus = dichVus;
        _lichSuTrangThaiPhongs = lichSuTrangThaiPhongs;
        _userAccounts = userAccounts;
        _nhatKy = nhatKy;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _transactionHelper = transactionHelper;
        _businessDateProvider = businessDateProvider;
    }

    public async Task<Result<VeSinhIndexViewModel>> GetVeSinhIndexAsync(
        string currentUser,
        int? tangFilter = null,
        int? trangThaiFilter = null,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope == DataScope.None)
        {
            return Result<VeSinhIndexViewModel>.Fail(403, "Tài khoản chưa được cấp vai trò hợp lệ.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);
        var isHousekeeping = roles.Contains(Roles.Housekeeping, StringComparer.OrdinalIgnoreCase);
        if (!isAdmin && !isHousekeeping)
        {
            return Result<VeSinhIndexViewModel>.Fail(403, "Chức năng Vệ sinh & Đối soát chỉ dành cho Dọn buồng, Trưởng bộ phận hoặc Admin.");
        }

        var allRooms = await _phongs.GetListPhongAsync(cancellationToken: cancellationToken);
        var activeRooms = allRooms
            .Where(r => r.TrangThaiPhong != (int)TrangThaiPhongEnum.NgungSuDung)
            .OrderBy(r => r.Tang ?? 0)
            .ThenBy(r => r.SoPhong)
            .ToList();

        var filteredRooms = activeRooms
            .Where(r => (!tangFilter.HasValue || r.Tang == tangFilter.Value)
                        && (!trangThaiFilter.HasValue || r.TrangThaiPhong == trangThaiFilter.Value))
            .Select(r => new Phong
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
                GhiChu = (!isAdmin && r.TrangThaiPhong == (int)TrangThaiPhongEnum.DangCoKhach)
                    ? "Đang sử dụng (ẩn thông tin khách)"
                    : r.GhiChu
            })
            .OrderBy(r => (r.TrangThaiPhong ?? 0) switch
            {
                (int)TrangThaiPhongEnum.ChoDonPhong => 0,
                (int)TrangThaiPhongEnum.DangVeSinh => 1,
                (int)TrangThaiPhongEnum.DangBaoTri => 2,
                (int)TrangThaiPhongEnum.SanSangDonKhach => 3,
                (int)TrangThaiPhongEnum.PhongTrong => 4,
                (int)TrangThaiPhongEnum.DangCoKhach => 5,
                _ => 6
            })
            .ThenBy(r => r.Tang ?? 0)
            .ThenBy(r => r.SoPhong)
            .ToList();

        var alerts = await _canhBaos.GetListCanhBaoDoiSoatAsync(cancellationToken: cancellationToken);
        if (!isAdmin)
        {
            alerts = alerts
                .Where(a => string.Equals(a.NguoiBao, currentUser, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var allHistories = await _lichSuTrangThaiPhongs.GetListLichSuTrangThaiPhongAsync(cancellationToken: cancellationToken);
        var latestLogByPhong = allHistories
            .Where(h => h.PhongId.HasValue)
            .GroupBy(h => h.PhongId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CreateDate).First());

        var histories = !isAdmin
            ? allHistories
                .Where(h => string.Equals(h.CreateBy, currentUser, StringComparison.OrdinalIgnoreCase))
                .Take(20)
                .ToList()
            : allHistories.Take(30).ToList();

        var floors = activeRooms
            .Select(r => r.Tang ?? 0)
            .Distinct()
            .OrderBy(t => t)
            .ToList();

        var roomOptions = activeRooms
            .Where(r => r.PhongId.HasValue)
            .Select(r => new SelectOptionItem(
                r.PhongId!.Value.ToString(),
                $"P.{r.SoPhong} (Tầng {r.Tang ?? 0}) — {EnumExtensions.GetTrangThaiPhongDescription(r.TrangThaiPhong)}"))
            .ToList();

        var activeStays = await _luuTrus.GetListLuuTruAsync(
            trangThai: (int)TrangThaiLuuTruEnum.DangO,
            cancellationToken: cancellationToken);
        var phongCoLuuTru = activeStays
            .Where(s => s.PhongId.HasValue)
            .Select(s => s.PhongId!.Value)
            .Distinct()
            .ToList();

        var dichVuList = (await _dichVus.GetListDichVuAsync(trangThai: 1, cancellationToken: cancellationToken))
            .Where(d => d.DichVuId.HasValue)
            .ToList();

        var roomsByFloorScope = activeRooms
            .Where(r => !tangFilter.HasValue || r.Tang == tangFilter.Value)
            .ToList();
        var statusCounts = roomsByFloorScope
            .GroupBy(r => r.TrangThaiPhong ?? (int)TrangThaiPhongEnum.PhongTrong)
            .ToDictionary(g => g.Key, g => g.Count());

        return Result<VeSinhIndexViewModel>.Ok(new VeSinhIndexViewModel
        {
            Rooms = filteredRooms,
            Alerts = alerts,
            Histories = histories,
            LatestLogByPhong = latestLogByPhong,
            Floors = floors,
            RoomOptions = roomOptions,
            DichVuList = dichVuList,
            PhongCoLuuTru = phongCoLuuTru,
            TangFilter = tangFilter,
            TrangThaiFilter = trangThaiFilter,
            ChoDonCount = roomsByFloorScope.Count(r => r.TrangThaiPhong == (int)TrangThaiPhongEnum.ChoDonPhong),
            DangVeSinhCount = roomsByFloorScope.Count(r => r.TrangThaiPhong == (int)TrangThaiPhongEnum.DangVeSinh),
            SanSangCount = roomsByFloorScope.Count(r => r.TrangThaiPhong is (int)TrangThaiPhongEnum.SanSangDonKhach or (int)TrangThaiPhongEnum.PhongTrong),
            BaoTriCount = roomsByFloorScope.Count(r => r.TrangThaiPhong == (int)TrangThaiPhongEnum.DangBaoTri),
            OpenAlertCount = alerts.Count(a => a.TrangThai == (int)TrangThaiCanhBaoEnum.DangMo),
            AllRoomsCount = roomsByFloorScope.Count,
            StatusCounts = statusCounts,
            CoQuyenQuanTri = isAdmin
        });
    }

    public async Task<Result<Guid>> BaoBatThuongAsync(
        string currentUser,
        BaoBatThuongViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope == DataScope.None)
        {
            return Result<Guid>.Fail(403, "Tài khoản chưa được cấp vai trò hợp lệ.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);
        var isHousekeeping = roles.Contains(Roles.Housekeeping, StringComparer.OrdinalIgnoreCase);
        if (!isAdmin && !isHousekeeping)
        {
            return Result<Guid>.Fail(403, "Chỉ Dọn buồng, Trưởng bộ phận hoặc Admin mới được phép gửi báo cáo bất thường.");
        }

        if (model.PhongId == Guid.Empty || string.IsNullOrWhiteSpace(model.MoTa))
        {
            return Result<Guid>.Fail(400, "Vui lòng chọn phòng và nhập mô tả dấu hiệu bất thường.");
        }

        var loaiCanhBao = isAdmin && Enum.IsDefined(typeof(LoaiCanhBaoDoiSoatEnum), model.LoaiCanhBao)
            ? model.LoaiCanhBao
            : (int)LoaiCanhBaoDoiSoatEnum.UnexpectedOccupancy;

        var mucDo = Enum.IsDefined(typeof(MucDoCanhBaoEnum), model.MucDo)
            ? model.MucDo
            : (int)MucDoCanhBaoEnum.Cao;

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var phong = await _phongs.GetItemPhongAsync(model.PhongId.ToString(), tx.Transaction, tx.Connection, cancellationToken);
        if (phong is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy phòng cần báo cáo.");
        }

        var createRes = await _canhBaos.CreateItemCanhBaoDoiSoatAsync(
            new CanhBaoDoiSoat
            {
                PhongId = model.PhongId,
                LoaiCanhBao = loaiCanhBao,
                MucDo = mucDo,
                MoTa = model.MoTa.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!createRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return createRes;
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "CanhBaoDoiSoat",
            createRes.Data,
            "BaoCanhBaoDoiSoat",
            $"Báo bất thường {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} ({EnumExtensions.GetLoaiCanhBaoDescription(loaiCanhBao)}): {model.MoTa.Trim()}",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return createRes;
    }

    public async Task<Result<CanhBaoIndexViewModel>> GetCanhBaoIndexAsync(
        string currentUser,
        int? loaiFilter = null,
        int? trangThaiFilter = null,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<CanhBaoIndexViewModel>.Fail(403, "Bạn không có quyền truy cập trung tâm cảnh báo đối soát.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);

        var allAlerts = await _canhBaos.GetListCanhBaoDoiSoatAsync(cancellationToken: cancellationToken);
        var filtered = allAlerts
            .Where(a => (!loaiFilter.HasValue || a.LoaiCanhBao == loaiFilter.Value)
                        && (!trangThaiFilter.HasValue || a.TrangThai == trangThaiFilter.Value))
            .ToList();

        var rooms = await _phongs.GetListPhongAsync(cancellationToken: cancellationToken);
        var roomOptions = rooms
            .Where(r => r.PhongId.HasValue && r.TrangThaiPhong != (int)TrangThaiPhongEnum.NgungSuDung)
            .OrderBy(r => r.Tang ?? 0)
            .ThenBy(r => r.SoPhong)
            .Select(r => new SelectOptionItem(r.PhongId!.Value.ToString(), $"{RoomDisplayHelper.FormatRoom(r.SoPhong, r.Tang)} — {EnumExtensions.GetTrangThaiPhongDescription(r.TrangThaiPhong)}"))
            .ToList();

        return Result<CanhBaoIndexViewModel>.Ok(new CanhBaoIndexViewModel
        {
            Alerts = filtered,
            RoomOptions = roomOptions,
            LoaiFilter = loaiFilter,
            TrangThaiFilter = trangThaiFilter,
            DangMoCount = allAlerts.Count(a => a.TrangThai == (int)TrangThaiCanhBaoEnum.DangMo),
            DaXuLyCount = allAlerts.Count(a => a.TrangThai == (int)TrangThaiCanhBaoEnum.DaXuLy),
            BoQuaCount = allAlerts.Count(a => a.TrangThai == (int)TrangThaiCanhBaoEnum.BoQua),
            MucDoCaoCount = allAlerts.Count(a => a.TrangThai == (int)TrangThaiCanhBaoEnum.DangMo && a.MucDo == (int)MucDoCanhBaoEnum.Cao),
            TotalAllCount = allAlerts.Count,
            CoQuyenXuLy = isAdmin
        });
    }

    public async Task<Result<string>> QuetDoiSoatHeThongAsync(
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        if (!Roles.IsSupervisorOrAdmin(roles))
        {
            return Result<string>.Fail(403, "Chỉ Admin hoặc Trưởng bộ phận mới được phép chạy quét đối soát hệ thống.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var rooms = await _phongs.GetListPhongAsync(transaction: tx.Transaction, connection: tx.Connection, cancellationToken: cancellationToken);
        var activeStays = await _luuTrus.GetListLuuTruAsync(
            trangThai: (int)TrangThaiLuuTruEnum.DangO,
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);
        var phieuTinhTiens = await _phieuTinhTiens.GetListPhieuTinhTienAsync(transaction: tx.Transaction, connection: tx.Connection, cancellationToken: cancellationToken);
        var openAlerts = await _canhBaos.GetListCanhBaoDoiSoatAsync(
            trangThai: (int)TrangThaiCanhBaoEnum.DangMo,
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        var activeStayByPhong = activeStays
            .Where(s => s.PhongId.HasValue)
            .GroupBy(s => s.PhongId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var roomMap = rooms
            .Where(r => r.PhongId.HasValue)
            .ToDictionary(r => r.PhongId!.Value);

        var activeKeys = new HashSet<(Guid PhongId, int Loai)>();
        var createdOrUpdated = 0;
        var autoResolved = 0;

        async Task RaiseAsync(Guid phongId, int loai, int mucDo, string moTa)
        {
            activeKeys.Add((phongId, loai));
            var res = await _canhBaos.CreateItemCanhBaoDoiSoatAsync(
                new CanhBaoDoiSoat
                {
                    PhongId = phongId,
                    LoaiCanhBao = loai,
                    MucDo = mucDo,
                    MoTa = moTa,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);
            if (res.Success) createdOrUpdated++;
        }

        // 1. OccupiedWithoutActiveStay: Phong DangCoKhach nhung khong co LuuTru DangO
        foreach (var room in rooms.Where(r => r.PhongId.HasValue && r.TrangThaiPhong == (int)TrangThaiPhongEnum.DangCoKhach))
        {
            var pid = room.PhongId!.Value;
            if (!activeStayByPhong.ContainsKey(pid))
            {
                await RaiseAsync(
                    pid,
                    (int)LoaiCanhBaoDoiSoatEnum.OccupiedWithoutActiveStay,
                    (int)MucDoCanhBaoEnum.Cao,
                    $"{RoomDisplayHelper.FormatRoom(room.SoPhong, room.Tang)} đang ở trạng thái 'Đang có khách' nhưng không có lượt lưu trú đang hoạt động.");
            }
        }

        // 2 & 3. ActiveStayRoomNotOccupied + OverdueCheckout
        var nowLocal = _businessDateProvider.GetLocalNow();
        foreach (var stay in activeStays.Where(s => s.PhongId.HasValue))
        {
            var pid = stay.PhongId!.Value;
            if (roomMap.TryGetValue(pid, out var room) && room.TrangThaiPhong != (int)TrangThaiPhongEnum.DangCoKhach)
            {
                await RaiseAsync(
                    pid,
                    (int)LoaiCanhBaoDoiSoatEnum.ActiveStayRoomNotOccupied,
                    (int)MucDoCanhBaoEnum.Cao,
                    $"{RoomDisplayHelper.FormatRoom(room.SoPhong, room.Tang)} có lượt lưu trú đang ở (khách {stay.TenKhachHang}) nhưng trạng thái phòng đang là '{EnumExtensions.GetTrangThaiPhongDescription(room.TrangThaiPhong)}'.");
            }

            if (stay.GioTraDuKien.HasValue && stay.GioTraDuKien.Value < nowLocal)
            {
                await RaiseAsync(
                    pid,
                    (int)LoaiCanhBaoDoiSoatEnum.OverdueCheckout,
                    (int)MucDoCanhBaoEnum.TrungBinh,
                    $"{RoomDisplayHelper.FormatRoom(stay.SoPhong, stay.Tang)} (khách {stay.TenKhachHang}) đã quá giờ trả dự kiến ({stay.GioTraDuKien:HH:mm dd/MM/yyyy}).");
            }
        }

        // 4. PhieuTinhTienBalanceMismatch
        foreach (var f in phieuTinhTiens.Where(x => x.PhongId.HasValue))
        {
            var expectedConNo = f.TongChiPhi - f.TongDaThu;
            var lechSoDu = Math.Abs(expectedConNo - f.ConNo) > 1m;
            if (f.ConNo < 0m && !lechSoDu)
            {
                await RaiseAsync(
                    f.PhongId!.Value,
                    (int)LoaiCanhBaoDoiSoatEnum.PhieuTinhTienBalanceMismatch,
                    (int)MucDoCanhBaoEnum.Cao,
                    $"Phiếu tính tiền {RoomDisplayHelper.FormatRoom(f.SoPhong, f.Tang)} khách trả thừa {Math.Abs(f.ConNo):#,##0}đ, chưa hoàn tiền.");
            }
            else if (lechSoDu)
            {
                await RaiseAsync(
                    f.PhongId!.Value,
                    (int)LoaiCanhBaoDoiSoatEnum.PhieuTinhTienBalanceMismatch,
                    (int)MucDoCanhBaoEnum.Cao,
                    $"Phiếu tính tiền {RoomDisplayHelper.FormatRoom(f.SoPhong, f.Tang)} có sai lệch số dư: Chi phí {f.TongChiPhi:#,##0}đ - Đã thu {f.TongDaThu:#,##0}đ = {expectedConNo:#,##0}đ nhưng ConNo={f.ConNo:#,##0}đ.");
            }
        }

        // Auto-resolve system alerts (LoaiCanhBao 2..5) when issue no longer exists.
        // Never auto-resolve UnexpectedOccupancy (1) reported by Housekeeping.
        foreach (var alert in openAlerts)
        {
            if (alert.CanhBaoId is null || alert.PhongId is null || alert.LoaiCanhBao is null) continue;
            if (alert.LoaiCanhBao == (int)LoaiCanhBaoDoiSoatEnum.UnexpectedOccupancy) continue;

            if (!activeKeys.Contains((alert.PhongId.Value, alert.LoaiCanhBao.Value)))
            {
                var upd = await _canhBaos.UpdateItemCanhBaoDoiSoatAsync(
                    new CanhBaoDoiSoat
                    {
                        CanhBaoId = alert.CanhBaoId,
                        TrangThai = (int)TrangThaiCanhBaoEnum.DaXuLy,
                        GhiChuXuLy = "Hệ thống tự động đối soát: sai lệch đã được khắc phục.",
                        CurrentUser = currentUser
                    },
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);
                if (upd.Success) autoResolved++;
            }
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "CanhBaoDoiSoat",
            Guid.Empty,
            "QuetDoiSoatHeThong",
            $"Quét đối soát toàn hệ thống: phát hiện/cập nhật {createdOrUpdated} cảnh báo, tự đóng {autoResolved} cảnh báo đã hết sai lệch.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result<string>.Ok(
            $"Quét xong: {createdOrUpdated} cảnh báo đang tồn tại, tự đóng {autoResolved} cảnh báo hệ thống đã khắc phục.",
            $"Quét xong: ghi nhận/cập nhật {createdOrUpdated} cảnh báo, tự đóng {autoResolved} cảnh báo hệ thống.");
    }

    public async Task<Result> XuLyCanhBaoAsync(
        string currentUser,
        XuLyCanhBaoViewModel model,
        CancellationToken cancellationToken = default)
    {
        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        if (!Roles.IsSupervisorOrAdmin(roles))
        {
            return Result.Fail(403, "Chỉ Admin hoặc Trưởng bộ phận mới được phép đóng hoặc xác nhận xử lý cảnh báo đối soát.");
        }

        if (model.CanhBaoId == Guid.Empty || string.IsNullOrWhiteSpace(model.GhiChuXuLy))
        {
            return Result.Fail(400, "Vui lòng nhập ghi chú kết quả xử lý.");
        }

        var nextStatus = model.TrangThaiMoi is (int)TrangThaiCanhBaoEnum.DaXuLy or (int)TrangThaiCanhBaoEnum.BoQua
            ? model.TrangThaiMoi
            : (int)TrangThaiCanhBaoEnum.DaXuLy;

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var existing = await _canhBaos.GetItemCanhBaoDoiSoatAsync(model.CanhBaoId, tx.Transaction, tx.Connection, cancellationToken);
        if (existing is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy cảnh báo đối soát.");
        }

        var upd = await _canhBaos.UpdateItemCanhBaoDoiSoatAsync(
            new CanhBaoDoiSoat
            {
                CanhBaoId = model.CanhBaoId,
                TrangThai = nextStatus,
                GhiChuXuLy = model.GhiChuXuLy.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!upd.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return upd;
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "CanhBaoDoiSoat",
            model.CanhBaoId,
            "XuLyCanhBaoDoiSoat",
            $"Đóng cảnh báo {RoomDisplayHelper.FormatRoom(existing.SoPhong, existing.Tang)} ({EnumExtensions.GetTrangThaiCanhBaoDescription(nextStatus)}): {model.GhiChuXuLy.Trim()}",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return upd;
    }

    public async Task<Result<Guid>> ThemDichVuBuongPhongAsync(
        string currentUser,
        ThemDichVuBuongPhongViewModel model,
        CancellationToken cancellationToken = default)
    {
        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);
        var isHousekeeping = roles.Contains(Roles.Housekeeping, StringComparer.OrdinalIgnoreCase);
        if (!isAdmin && !isHousekeeping)
        {
            return Result<Guid>.Fail(403, "Chỉ Buồng phòng hoặc Quản trị viên được ghi dịch vụ.");
        }

        if (model.PhongId == Guid.Empty || model.DichVuId == Guid.Empty)
        {
            return Result<Guid>.Fail(400, "Vui lòng chọn phòng và dịch vụ.");
        }

        var luuTrus = await _luuTrus.GetListLuuTruAsync(
            phongId: model.PhongId,
            trangThai: (int)TrangThaiLuuTruEnum.DangO,
            cancellationToken: cancellationToken);
        var luuTru = luuTrus.FirstOrDefault();
        if (luuTru?.LuuTruId is null)
        {
            return Result<Guid>.Fail(400, "Phòng chưa có khách đang lưu trú, không thể ghi dịch vụ vào phiếu.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var phieuTinhTiens = await _phieuTinhTiens.GetListPhieuTinhTienAsync(transaction: tx.Transaction, connection: tx.Connection, cancellationToken: cancellationToken);
        var phieu = phieuTinhTiens.FirstOrDefault(f => f.LuuTruId == luuTru.LuuTruId && f.TrangThai == (int)TrangThaiPhieuTinhTienEnum.DangMo)
            ?? phieuTinhTiens.FirstOrDefault(f => f.LuuTruId == luuTru.LuuTruId);
        if (phieu?.PhieuTinhTienId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy phiếu tính tiền của phòng.");
        }

        var dichVu = await _dichVus.GetItemDichVuAsync(model.DichVuId, tx.Transaction, tx.Connection, cancellationToken);
        if (dichVu is null || dichVu.TrangThai != 1)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Dịch vụ không tồn tại hoặc đã ngừng sử dụng.");
        }

        var soLuong = Math.Round(model.SoLuong, 2, MidpointRounding.AwayFromZero);
        if (soLuong <= 0m)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Số lượng phải lớn hơn 0.");
        }

        var donGia = dichVu.DonGia ?? 0m;
        var dienGiai = dichVu.TenDichVu ?? "Dịch vụ";
        if (!string.IsNullOrWhiteSpace(model.GhiChu))
        {
            var note = model.GhiChu.Trim();
            var merged = $"{dienGiai} — {note}";
            dienGiai = merged.Length > 200 ? merged[..200] : merged;
        }

        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);
        var createLine = await _phieuTinhTiens.CreateItemChiTietPhieuTinhTienAsync(
            new ChiTietPhieuTinhTien
            {
                PhieuTinhTienId = phieu.PhieuTinhTienId.Value,
                LoaiDong = (int)LoaiDongPhieuTinhTienEnum.DichVu,
                DichVuId = dichVu.DichVuId,
                DienGiai = dienGiai,
                SoLuong = soLuong,
                DonGia = donGia,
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

        var refreshed = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(phieu.PhieuTinhTienId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (refreshed is not null && refreshed.TrangThai == (int)TrangThaiPhieuTinhTienEnum.DaQuyetToan && refreshed.ConNo > 0m)
        {
            await _phieuTinhTiens.UpdateItemPhieuTinhTienAsync(
                new PhieuTinhTien
                {
                    PhieuTinhTienId = phieu.PhieuTinhTienId.Value,
                    TrangThai = (int)TrangThaiPhieuTinhTienEnum.DangMo,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);
        }

        var thanhTien = Math.Round(soLuong * donGia, 0, MidpointRounding.AwayFromZero);
        await _nhatKy.GhiAsync(
            currentUser,
            "ChiTietPhieuTinhTien",
            createLine.Data,
            "ThemDichVuBuongPhong",
            $"Buồng phòng ghi dịch vụ P.{luuTru.SoPhong} ({luuTru.TenKhachHang}): {dienGiai} x{soLuong:0.##} = {thanhTien:#,##0}đ",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result<Guid>.Ok(createLine.Data, $"Đã ghi {dichVu.TenDichVu} vào phiếu P.{luuTru.SoPhong}.");
    }
}
