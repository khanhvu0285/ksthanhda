using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.ViewModels.Dashboard;

namespace Hotel.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IUserAccountRepository _userAccounts;
    private readonly IPhongRepository _phongs;
    private readonly ILuuTruRepository _luuTrus;
    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
    private readonly ICanhBaoDoiSoatRepository _canhBaos;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly BusinessDateProvider _businessDateProvider;

    public DashboardService(
        IUserAccountRepository userAccounts,
        IPhongRepository phongs,
        ILuuTruRepository luuTrus,
        IPhieuTinhTienRepository phieuTinhTiens,
        ICanhBaoDoiSoatRepository canhBaos,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        BusinessDateProvider businessDateProvider)
    {
        _userAccounts = userAccounts;
        _phongs = phongs;
        _luuTrus = luuTrus;
        _phieuTinhTiens = phieuTinhTiens;
        _canhBaos = canhBaos;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _businessDateProvider = businessDateProvider;
    }

    public async Task<Result<DashboardIndexViewModel>> GetStaticDashboardAsync(
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope == DataScope.None)
        {
            return Result<DashboardIndexViewModel>.Fail(403, "Tài khoản chưa được cấp vai trò hợp lệ.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase)
            || roles.Contains(Roles.IT, StringComparer.OrdinalIgnoreCase);
        var isDepartmentHead = roles.Contains(Roles.DepartmentHead, StringComparer.OrdinalIgnoreCase);
        var isReceptionist = roles.Contains(Roles.Receptionist, StringComparer.OrdinalIgnoreCase);
        var isHousekeeping = roles.Contains(Roles.Housekeeping, StringComparer.OrdinalIgnoreCase);
        var isUserCreator = roles.Contains(Roles.UserCreator, StringComparer.OrdinalIgnoreCase);

        var canViewAdminWidgets = isAdmin || isDepartmentHead;
        var canViewFrontDeskWidgets = isAdmin || isDepartmentHead || isReceptionist;
        var canViewHousekeepingWidgets = isAdmin || isDepartmentHead || isHousekeeping;
        var canManageUsers = isAdmin || isUserCreator;
        var canViewRoomPreview = scope is DataScope.All or DataScope.HousekeepingOnly;

        var utcNow = DateTime.UtcNow;
        var rooms = canViewRoomPreview
            ? await _phongs.GetListPhongAsync(cancellationToken: cancellationToken)
            : [];

        var activeRooms = rooms
            .Where(r => r.TrangThaiPhong != (int)TrangThaiPhongEnum.NgungSuDung)
            .ToList();

        var totalRooms = activeRooms.Count;
        var vacantOrReadyRooms = activeRooms.Count(r => r.TrangThaiPhong is (int)TrangThaiPhongEnum.PhongTrong or (int)TrangThaiPhongEnum.SanSangDonKhach);
        var occupiedRooms = activeRooms.Count(r => r.TrangThaiPhong == (int)TrangThaiPhongEnum.DangCoKhach);
        var waitingCleanOrCleaningRooms = activeRooms.Count(r => r.TrangThaiPhong is (int)TrangThaiPhongEnum.ChoDonPhong or (int)TrangThaiPhongEnum.DangVeSinh);
        var maintenanceRooms = activeRooms.Count(r => r.TrangThaiPhong == (int)TrangThaiPhongEnum.DangBaoTri);

        var previewRooms = rooms
            .OrderBy(r => r.Tang ?? 0)
            .ThenBy(r => r.SoPhong)
            .Take(12)
            .Select(r =>
            {
                var statusInt = r.TrangThaiPhong ?? (int)TrangThaiPhongEnum.PhongTrong;
                var displayStatus = EnumExtensions.GetTrangThaiPhongDescription(statusInt);
                var (badgeCss, borderCss) = GetStatusStyle(statusInt);
                var subNote = (!canViewFrontDeskWidgets && statusInt == (int)TrangThaiPhongEnum.DangCoKhach)
                    ? "Đang sử dụng (ẩn thông tin khách)"
                    : (string.IsNullOrWhiteSpace(r.GhiChu) ? "Không có ghi chú" : r.GhiChu!);

                return new StaticRoomPreviewItem(
                    r.SoPhong ?? "---",
                    r.Tang ?? 0,
                    r.TenLoaiPhong ?? "Chưa phân loại",
                    displayStatus,
                    badgeCss,
                    borderCss,
                    subNote);
            })
            .ToList();

        var businessDate = _businessDateProvider.GetBusinessDate(utcNow);
        var businessDateDt = businessDate.ToDateTime(TimeOnly.MinValue);

        int todayCheckIns = 0;
        int todayCheckOuts = 0;
        decimal todayRevenue = 0m;
        decimal todayCollected = 0m;
        int unrequestedInvoiceStays = 0;

        if (canViewFrontDeskWidgets)
        {
            var stays = await _luuTrus.GetListLuuTruAsync(cancellationToken: cancellationToken);
            todayCheckIns = stays.Count(s => s.GioNhanPhong.HasValue && s.GioNhanPhong.Value.Date == businessDateDt.Date);
            todayCheckOuts = stays.Count(s => s.GioTraThucTe.HasValue && s.GioTraThucTe.Value.Date == businessDateDt.Date);

            if (canViewAdminWidgets)
            {
                unrequestedInvoiceStays = stays.Count(s =>
                    s.TrangThai != (int)TrangThaiLuuTruEnum.DaHuy
                    && !s.CoXuatHoaDon
                    && (s.TrangThai == (int)TrangThaiLuuTruEnum.DangO
                        || (s.GioNhanPhong.HasValue && s.GioNhanPhong.Value.Date == businessDateDt.Date)));

                var phieuTinhTiens = await _phieuTinhTiens.GetListPhieuTinhTienAsync(ngayNghiepVu: businessDateDt, cancellationToken: cancellationToken);
                todayRevenue = phieuTinhTiens.Sum(f => f.TongChiPhi);
                todayCollected = phieuTinhTiens.Sum(f => f.TongDaThu);
            }
        }

        var openAlerts = canViewAdminWidgets
            ? await _canhBaos.GetListCanhBaoDoiSoatAsync(trangThai: (int)TrangThaiCanhBaoEnum.DangMo, cancellationToken: cancellationToken)
            : [];

        var previewAlerts = openAlerts
            .Take(8)
            .Select(a => new StaticAlertPreviewItem(
                a.SoPhong ?? "---",
                a.Tang,
                EnumExtensions.GetLoaiCanhBaoDescription(a.LoaiCanhBao),
                EnumExtensions.GetMucDoCanhBaoDescription(a.MucDo),
                a.MoTa ?? string.Empty,
                a.NguoiBao ?? "Hệ thống",
                a.ThoiGianPhatHien?.ToString("HH:mm dd/MM") ?? "---"))
            .ToList();

        var vm = new DashboardIndexViewModel
        {
            UserName = currentUser,
            UserRoles = roles,
            Scope = scope,
            BusinessDate = businessDate,
            GeneratedAtUtc = utcNow,
            CanViewAdminWidgets = canViewAdminWidgets,
            CanViewFrontDeskWidgets = canViewFrontDeskWidgets,
            CanViewHousekeepingWidgets = canViewHousekeepingWidgets,
            CanManageUsers = canManageUsers,
            CanViewRoomPreview = canViewRoomPreview,

            TotalRooms = totalRooms,
            VacantOrReadyRooms = vacantOrReadyRooms,
            OccupiedRooms = occupiedRooms,
            WaitingCleanOrCleaningRooms = waitingCleanOrCleaningRooms,
            MaintenanceRooms = maintenanceRooms,
            TodayCheckIns = todayCheckIns,
            TodayCheckOuts = todayCheckOuts,
            TodayRevenueVnd = todayRevenue,
            TodayCollectedVnd = todayCollected,
            UnrequestedInvoiceStayCount = unrequestedInvoiceStays,
            OpenAlertCount = openAlerts.Count,

            PreviewRooms = previewRooms,
            PreviewAlerts = previewAlerts
        };

        return Result<DashboardIndexViewModel>.Ok(vm);
    }

    private static (string BadgeCss, string BorderCss) GetStatusStyle(int status) => status switch
    {
        (int)TrangThaiPhongEnum.PhongTrong => ("bg-secondary-subtle text-secondary-emphasis", "border-secondary-subtle"),
        (int)TrangThaiPhongEnum.DaDat => ("bg-warning-subtle text-warning-emphasis", "border-warning-subtle"),
        (int)TrangThaiPhongEnum.DangCoKhach => ("bg-primary-subtle text-primary-emphasis", "border-primary-subtle"),
        (int)TrangThaiPhongEnum.ChoDonPhong => ("bg-danger-subtle text-danger-emphasis", "border-danger-subtle"),
        (int)TrangThaiPhongEnum.DangVeSinh => ("bg-info-subtle text-info-emphasis", "border-info-subtle"),
        (int)TrangThaiPhongEnum.SanSangDonKhach => ("bg-success-subtle text-success-emphasis", "border-success-subtle"),
        (int)TrangThaiPhongEnum.DangBaoTri => ("bg-dark-subtle text-dark-emphasis", "border-dark-subtle"),
        _ => ("bg-light text-muted", "border-light-subtle")
    };
}
