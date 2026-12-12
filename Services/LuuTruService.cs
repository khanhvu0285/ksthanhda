using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.DatPhongs;
using Hotel.Models.ViewModels.LuuTrus;

namespace Hotel.Services;

public sealed class LuuTruService : ILuuTruService
{
    private readonly ILuuTruRepository _luuTrus;
    private readonly IPhongRepository _phongs;
    private readonly ILoaiPhongRepository _loaiPhongs;
    private readonly IKhachHangRepository _khachHangs;
    private readonly IDatPhongRepository _datPhongs;
    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
    private readonly ICaThuNganRepository _caThuNgans;
    private readonly ILichSuTrangThaiPhongRepository _lichSuPhongs;
    private readonly INhatKyService _nhatKy;
    private readonly BusinessDateProvider _businessDateProvider;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly TransactionHelper _transactionHelper;
    private readonly IRoomChargeService _roomCharges;
    private readonly IHoaDonTaiChinhRepository _hoaDons;
    private readonly IHoaDonTaiChinhService _hoaDonService;

    public LuuTruService(
        ILuuTruRepository luuTrus,
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        IKhachHangRepository khachHangs,
        IDatPhongRepository datPhongs,
        IPhieuTinhTienRepository phieuTinhTiens,
        ICaThuNganRepository caThuNgans,
        ILichSuTrangThaiPhongRepository lichSuPhongs,
        INhatKyService nhatKy,
        BusinessDateProvider businessDateProvider,
        RoleScopeResolver roleScopeResolver,
        TransactionHelper transactionHelper,
        IRoomChargeService roomCharges,
        IHoaDonTaiChinhRepository hoaDons,
        IHoaDonTaiChinhService hoaDonService)
    {
        _luuTrus = luuTrus;
        _phongs = phongs;
        _loaiPhongs = loaiPhongs;
        _khachHangs = khachHangs;
        _datPhongs = datPhongs;
        _phieuTinhTiens = phieuTinhTiens;
        _caThuNgans = caThuNgans;
        _lichSuPhongs = lichSuPhongs;
        _nhatKy = nhatKy;
        _businessDateProvider = businessDateProvider;
        _roleScopeResolver = roleScopeResolver;
        _transactionHelper = transactionHelper;
        _roomCharges = roomCharges;
        _hoaDons = hoaDons;
        _hoaDonService = hoaDonService;
    }

    public async Task<Result<LuuTruIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? trangThaiFilter,
        bool? coXuatHoaDonFilter,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<LuuTruIndexViewModel>.Fail(403, "Bạn không có quyền truy cập hồ sơ lưu trú.");
        }

        var items = await _luuTrus.GetListLuuTruAsync(
            tuKhoa?.Trim(),
            null,
            trangThaiFilter,
            coXuatHoaDonFilter,
            cancellationToken: cancellationToken);

        var phieuTinhTiens = await _phieuTinhTiens.GetListPhieuTinhTienAsync(cancellationToken: cancellationToken);
        var phieuMap = phieuTinhTiens
            .Where(f => f.LuuTruId.HasValue)
            .ToDictionary(f => f.LuuTruId!.Value, f => f);

        var (anyUpdated, rateByLuuTru) = await _roomCharges.SyncActiveStaysAsync(
            items,
            phieuMap,
            currentUser,
            cancellationToken);

        if (anyUpdated)
        {
            phieuTinhTiens = await _phieuTinhTiens.GetListPhieuTinhTienAsync(cancellationToken: cancellationToken);
            phieuMap = phieuTinhTiens
                .Where(f => f.LuuTruId.HasValue)
                .ToDictionary(f => f.LuuTruId!.Value, f => f);
        }

        var now = _businessDateProvider.GetLocalNow();
        var durationByLuuTru = new Dictionary<Guid, StayDurationSummary>();
        foreach (var item in items)
        {
            if (!item.LuuTruId.HasValue) continue;
            var rate = rateByLuuTru.TryGetValue(item.LuuTruId.Value, out var r) ? r : 0m;
            durationByLuuTru[item.LuuTruId.Value] = _roomCharges.BuildStayDurationSummary(item, rate, now);
        }

        var allStaysGuests = await _luuTrus.GetListLuuTruKhachAsync(cancellationToken: cancellationToken);
        var khachByLuuTru = allStaysGuests
            .Where(x => x.LuuTruId.HasValue)
            .GroupBy(x => x.LuuTruId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var rooms = await _phongs.GetListPhongAsync(cancellationToken: cancellationToken);
        var freeRooms = rooms
            .Where(p => p.PhongId.HasValue
                        && p.TrangThaiPhong is (int)TrangThaiPhongEnum.PhongTrong
                        or (int)TrangThaiPhongEnum.SanSangDonKhach)
            .OrderBy(p => p.Tang ?? 0)
            .ThenBy(p => p.SoPhong)
            .Select(p => new SelectOptionItem(
                p.PhongId!.Value.ToString(),
                $"P.{p.SoPhong} — {p.TenLoaiPhong} ({EnumExtensions.GetTrangThaiPhongDescription(p.TrangThaiPhong)})"))
            .ToList();

        var khs = await _khachHangs.GetListKhachHangAsync(trangThai: 1, cancellationToken: cancellationToken);
        var khOptions = khs
            .Where(k => k.KhachHangId.HasValue)
            .Select(k => new SelectOptionItem(
                k.KhachHangId!.Value.ToString(),
                string.IsNullOrWhiteSpace(k.SoDienThoai) ? (k.HoTen ?? string.Empty) : $"{k.HoTen} ({k.SoDienThoai})"))
            .ToList();

        var allForCounts = trangThaiFilter.HasValue
            ? await _luuTrus.GetListLuuTruAsync(tuKhoa?.Trim(), null, null, coXuatHoaDonFilter, cancellationToken: cancellationToken)
            : items;
        var statusCounts = allForCounts
            .GroupBy(x => x.TrangThai ?? (int)TrangThaiLuuTruEnum.DangO)
            .ToDictionary(g => g.Key, g => g.Count());
        decimal tongConNoAll = 0m;
        foreach (var st in allForCounts)
        {
            if (st.LuuTruId.HasValue && phieuMap.TryGetValue(st.LuuTruId.Value, out var f0) && f0.ConNo > 0)
            {
                tongConNoAll += f0.ConNo;
            }
        }

        return Result<LuuTruIndexViewModel>.Ok(new LuuTruIndexViewModel
        {
            Items = items,
            PhieuTinhTienByLuuTru = phieuMap,
            KhachByLuuTru = khachByLuuTru,
            DurationByLuuTru = durationByLuuTru,
            TuKhoa = tuKhoa?.Trim(),
            TrangThaiFilter = trangThaiFilter,
            CoXuatHoaDonFilter = coXuatHoaDonFilter,
            PhongTrongOptions = freeRooms,
            KhachHangOptions = khOptions,
            TotalAllCount = allForCounts.Count,
            StatusCounts = statusCounts,
            TongConNoAll = tongConNoAll
        });
    }

    public async Task<Result<LuuTruNhanPhongViewModel>> GetNhanPhongAsync(
        string currentUser,
        Guid phongId,
        Guid? datPhongId,
        Guid? chiTietDatPhongId,
        string? returnUrl,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<LuuTruNhanPhongViewModel>.Fail(403, "Chỉ Admin hoặc Lễ tân mới được phép thực hiện nhận phòng.");
        }

        if (phongId == Guid.Empty)
        {
            return Result<LuuTruNhanPhongViewModel>.Fail(400, "Vui lòng chọn phòng cần nhận.");
        }

        var phong = await _phongs.GetItemPhongAsync(phongId.ToString(), cancellationToken: cancellationToken);
        if (phong is null || phong.PhongId is null || phong.LoaiPhongId is null)
        {
            return Result<LuuTruNhanPhongViewModel>.Fail(404, "Không tìm thấy phòng được chọn.");
        }

        var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, cancellationToken: cancellationToken);

        DatPhong? booking = null;
        ChiTietDatPhong? chiTietBooking = null;
        if (datPhongId.HasValue && datPhongId.Value != Guid.Empty)
        {
            booking = await _datPhongs.GetItemDatPhongAsync(datPhongId.Value.ToString(), cancellationToken: cancellationToken);
            if (chiTietDatPhongId.HasValue && chiTietDatPhongId.Value != Guid.Empty)
            {
                chiTietBooking = await _datPhongs.GetItemChiTietDatPhongAsync(chiTietDatPhongId.Value, cancellationToken: cancellationToken);
            }
            else if (booking?.DatPhongId is not null)
            {
                var details = await _datPhongs.GetListChiTietDatPhongAsync(booking.DatPhongId.Value, phongId, cancellationToken: cancellationToken);
                chiTietBooking = details.FirstOrDefault(d => d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong) ?? details.FirstOrDefault();
            }
        }

        var hinhThuc = chiTietBooking?.HinhThucThue is 1 or 2 or 3
            ? chiTietBooking.HinhThucThue.Value
            : (booking?.HinhThucThueDuKien is 1 or 2 or 3
                ? booking.HinhThucThueDuKien.Value
                : (int)HinhThucThueEnum.TheoNgay);

        var defaultPrice = hinhThuc switch
        {
            (int)HinhThucThueEnum.TheoGio => loaiPhong?.GiaGio ?? 0m,
            (int)HinhThucThueEnum.QuaDem => loaiPhong?.GiaQuaDem ?? 0m,
            _ => loaiPhong?.GiaNgay ?? 0m
        };

        var donGia = chiTietBooking?.DonGiaDuKien is > 0m
            ? chiTietBooking.DonGiaDuKien.Value
            : defaultPrice;

        var khs = await _khachHangs.GetListKhachHangAsync(trangThai: 1, cancellationToken: cancellationToken);
        var khOptions = khs
            .Where(k => k.KhachHangId.HasValue)
            .Select(k => new SelectOptionItem(
                k.KhachHangId!.Value.ToString(),
                string.IsNullOrWhiteSpace(k.SoDienThoai) ? (k.HoTen ?? string.Empty) : $"{k.HoTen} ({k.SoDienThoai})"))
            .ToList();

        var khMeta = khs
            .Where(k => k.KhachHangId.HasValue)
            .ToDictionary(
                k => k.KhachHangId!.Value.ToString(),
                k => new KhachHangOptionMeta(
                    k.GioiTinh.HasValue ? EnumExtensions.GetGioiTinhDescription(k.GioiTinh) : string.Empty,
                    k.NgaySinh.HasValue ? k.NgaySinh.Value.Year.ToString() : string.Empty,
                    k.SoDienThoai ?? string.Empty,
                    k.SoGiayTo ?? string.Empty),
                StringComparer.OrdinalIgnoreCase);

        var hotelNow = _businessDateProvider.GetLocalNow();
        var suggestedGioTra = booking?.NgayTraDuKien
            ?? BookingRoomReconciler.ComputeSuggestedCheckout(
                hotelNow,
                hinhThuc,
                _businessDateProvider.BusinessDayStartHour);

        var scheduleWarning = await BuildCheckInScheduleWarningCoreAsync(
            phongId,
            datPhongId,
            hotelNow,
            suggestedGioTra,
            hinhThuc,
            transaction: null,
            connection: null,
            cancellationToken);

        return Result<LuuTruNhanPhongViewModel>.Ok(new LuuTruNhanPhongViewModel
        {
            Phong = phong,
            LoaiPhong = loaiPhong,
            Booking = booking,
            ChiTietBooking = chiTietBooking,
            HinhThucThueMacDinh = hinhThuc,
            DonGiaMacDinh = donGia,
            GioTraDuKienMacDinh = suggestedGioTra,
            KhachHangOptions = khOptions,
            KhachHangMeta = khMeta,
            ScheduleWarning = scheduleWarning,
            BusinessDayStartHour = _businessDateProvider.BusinessDayStartHour,
            ReturnUrl = string.IsNullOrWhiteSpace(returnUrl) ? "/Phong" : returnUrl
        });
    }

    public async Task<Result<LuuTruCheckInScheduleWarningViewModel>> GetCheckInScheduleWarningAsync(
        string currentUser,
        Guid phongId,
        DateTime? gioTraDuKien,
        Guid? datPhongId = null,
        int? hinhThucThue = null,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<LuuTruCheckInScheduleWarningViewModel>.Fail(403, "Không có quyền kiểm tra lịch phòng.");
        }

        var warning = await BuildCheckInScheduleWarningCoreAsync(
            phongId,
            datPhongId,
            _businessDateProvider.GetLocalNow(),
            gioTraDuKien,
            hinhThucThue ?? (int)HinhThucThueEnum.TheoNgay,
            transaction: null,
            connection: null,
            cancellationToken);

        return Result<LuuTruCheckInScheduleWarningViewModel>.Ok(warning);
    }

    private async Task<LuuTruCheckInScheduleWarningViewModel> BuildCheckInScheduleWarningCoreAsync(
        Guid phongId,
        Guid? datPhongId,
        DateTime checkInStart,
        DateTime? gioTraDuKien,
        int hinhThucThue,
        System.Data.Common.DbTransaction? transaction,
        System.Data.Common.DbConnection? connection,
        CancellationToken cancellationToken)
    {
        var effectiveCheckout = gioTraDuKien ?? BookingRoomReconciler.ComputeSuggestedCheckout(
            checkInStart,
            hinhThucThue,
            _businessDateProvider.BusinessDayStartHour);

        if (effectiveCheckout <= checkInStart)
        {
            effectiveCheckout = checkInStart.AddHours(2);
        }

        var allBookings = (await _datPhongs.GetListDatPhongAsync(transaction: transaction, connection: connection, cancellationToken: cancellationToken))
            .Where(b => b.DatPhongId.HasValue
                        && b.DatPhongId != datPhongId
                        && b.TrangThai is (int)TrangThaiDatPhongEnum.ChoNhan or (int)TrangThaiDatPhongEnum.DaNhan
                        && b.NgayNhanDuKien.HasValue
                        && b.NgayTraDuKien.HasValue
                        && b.NgayTraDuKien.Value > checkInStart)
            .OrderBy(b => b.GioHenMoi ?? b.NgayNhanDuKien)
            .ToList();

        if (allBookings.Count == 0)
        {
            return new LuuTruCheckInScheduleWarningViewModel();
        }

        var allDetails = await _datPhongs.GetListChiTietDatPhongAsync(transaction: transaction, connection: connection, cancellationToken: cancellationToken);
        var heldThisRoomBookingIds = allDetails
            .Where(d => d.PhongId == phongId
                        && d.DatPhongId.HasValue
                        && d.DatPhongId != datPhongId
                        && d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong)
            .Select(d => d.DatPhongId!.Value)
            .ToHashSet();

        var checkedPoints = new HashSet<DateTime>();
        var upcomingList = new List<Hotel.Models.ViewModels.DatPhongs.WindowBookingConflictItem>();
        LuuTruCheckInScheduleWarningViewModel? firstTightNotice = null;

        static Hotel.Models.ViewModels.DatPhongs.WindowBookingConflictItem ToConflictItem(DatPhong b, DateTime start, DateTime end) => new()
        {
            DatPhongId = b.DatPhongId!.Value,
            MaDatPhong = b.MaDatPhong ?? string.Empty,
            TenKhachHang = b.TenKhachHang ?? string.Empty,
            SoDienThoai = b.SoDienThoai,
            NgayNhanDuKien = start,
            NgayTraDuKien = end,
            SoPhongGiu = b.SoPhongDuKien ?? 1,
            LaDatUocChung = b.LaDatUocChung == true && b.UocChungDaChot != true
        };

        // 1. Ưu tiên kiểm tra trùng lịch trực tiếp trên chính phòng đang chọn
        foreach (var b in allBookings)
        {
            var start = b.GioHenMoi ?? b.NgayNhanDuKien!.Value;
            var end = b.NgayTraDuKien!.Value;
            var overlaps = start < effectiveCheckout && end > checkInStart;

            if (heldThisRoomBookingIds.Contains(b.DatPhongId!.Value) && overlaps)
            {
                var phoneNote = BookingRoomReconciler.FormatPhoneNote(b.SoDienThoai);
                var message = start > checkInStart
                    ? $"Cảnh báo phòng đã có lịch đặt: {b.MaDatPhong} — {b.TenKhachHang} ({phoneNote}) nhận phòng lúc {start:HH:mm dd/MM/yyyy}. Nếu khách trả lúc {effectiveCheckout:HH:mm dd/MM} sẽ trùng lịch giao phòng. Nên thông báo khách trả trước {start:HH:mm dd/MM/yyyy} hoặc chọn phòng khác."
                    : $"Cảnh báo phòng đã có lịch đặt: {b.MaDatPhong} — {b.TenKhachHang} ({phoneNote}) có lịch nhận phòng từ {start:HH:mm dd/MM/yyyy} đến {end:HH:mm dd/MM/yyyy}. Nếu nhận phòng lúc này sẽ trùng lịch giữ phòng. Nên kiểm tra lại phiếu đặt hoặc chọn phòng khác.";

                return new LuuTruCheckInScheduleWarningViewModel
                {
                    HasConflict = true,
                    HasHardRoomConflict = true,
                    RecommendedCheckoutBefore = start > checkInStart ? start : null,
                    RemainingSlotsAtNextCheckIn = 0,
                    Message = message,
                    UpcomingBookings = [ToConflictItem(b, start, end)]
                };
            }
        }

        // 2. Kiểm tra thiếu phòng / lịch sắp kín trong 48h tới
        foreach (var b in allBookings)
        {
            var start = b.GioHenMoi ?? b.NgayNhanDuKien!.Value;
            var end = b.NgayTraDuKien!.Value;
            var overlaps = start < effectiveCheckout && end > checkInStart;
            var isUpcoming = start > checkInStart;
            var within48h = isUpcoming && start <= checkInStart.AddHours(48);

            if (!overlaps && !within48h)
            {
                continue;
            }

            if (within48h && heldThisRoomBookingIds.Contains(b.DatPhongId!.Value) && firstTightNotice is null)
            {
                var phoneNote = BookingRoomReconciler.FormatPhoneNote(b.SoDienThoai);
                firstTightNotice = new LuuTruCheckInScheduleWarningViewModel
                {
                    HasConflict = false,
                    HasTightScheduleNotice = true,
                    RecommendedCheckoutBefore = start,
                    RemainingSlotsAtNextCheckIn = 0,
                    Message = $"Nhắc lịch trả phòng: Phòng này có lịch đặt {b.MaDatPhong} — {b.TenKhachHang} ({phoneNote}) nhận lúc {start:HH:mm dd/MM/yyyy}. Cần thông báo khách trả đúng hạn trước {start:HH:mm dd/MM/yyyy}.",
                    UpcomingBookings = [ToConflictItem(b, start, end)]
                };
            }

            var quotaWindowStart = isUpcoming ? start : checkInStart;
            if (checkedPoints.Add(quotaWindowStart))
            {
                var quotaAtStart = await BookingRoomReconciler.GetWindowQuotaAsync(
                    quotaWindowStart,
                    end,
                    b.HinhThucThueDuKien ?? (int)HinhThucThueEnum.TheoNgay,
                    datPhongId,
                    checkInStart,
                    _datPhongs,
                    _phongs,
                    _loaiPhongs,
                    _luuTrus,
                    transaction,
                    connection,
                    cancellationToken);

                foreach (var hb in quotaAtStart.HoldingBookings)
                {
                    if (!upcomingList.Any(x => x.DatPhongId == hb.DatPhongId))
                    {
                        upcomingList.Add(hb);
                    }
                }

                if (overlaps && quotaAtStart.RemainingAvailableSlots <= 0)
                {
                    var conflictMsg = isUpcoming
                        ? $"Cảnh báo thiếu phòng ngày {start:dd/MM/yyyy}: Nếu khách trả lúc {effectiveCheckout:HH:mm dd/MM}, tại mốc {start:HH:mm dd/MM} sẽ thiếu 1 phòng (còn 0/{quotaAtStart.TotalOperationalRooms} phòng trống). {BookingRoomReconciler.FormatConflictReason(quotaAtStart)} Nên thông báo khách trả trước {start:HH:mm dd/MM/yyyy} hoặc gọi xác nhận lại đoàn!"
                        : $"Cảnh báo thiếu phòng: Hiện tại toàn khách sạn đã kín quỹ phòng (còn 0/{quotaAtStart.TotalOperationalRooms} phòng trống). {BookingRoomReconciler.FormatConflictReason(quotaAtStart)} Nên kiểm tra lại các phiếu đặt trước khi nhận thêm phòng.";

                    return new LuuTruCheckInScheduleWarningViewModel
                    {
                        HasConflict = true,
                        RecommendedCheckoutBefore = isUpcoming ? start : null,
                        RemainingSlotsAtNextCheckIn = quotaAtStart.RemainingAvailableSlots,
                        Message = conflictMsg,
                        UpcomingBookings = quotaAtStart.HoldingBookings
                    };
                }

                if (within48h && quotaAtStart.HoldingBookings.Count > 0 && firstTightNotice is null)
                {
                    var isZeroLeft = quotaAtStart.RemainingAvailableSlots <= 0;
                    var isLowSlotsWithHold = quotaAtStart.UnassignedHeldSlots > 0 && quotaAtStart.RemainingAvailableSlots <= 2;
                    if (isZeroLeft || isLowSlotsWithHold)
                    {
                        var holdingSummary = BookingRoomReconciler.FormatHoldingBookingsSummary(quotaAtStart);
                        firstTightNotice = new LuuTruCheckInScheduleWarningViewModel
                        {
                            HasConflict = false,
                            HasTightScheduleNotice = true,
                            RecommendedCheckoutBefore = start,
                            RemainingSlotsAtNextCheckIn = quotaAtStart.RemainingAvailableSlots,
                            Message = isZeroLeft
                                ? $"Nhắc lịch trả phòng: Lúc {start:HH:mm dd/MM/yyyy} toàn khách sạn đã kín lịch giữ phòng ({holdingSummary}). Cần thông báo khách trả trước {start:HH:mm dd/MM/yyyy}."
                                : $"Lưu ý lịch sắp tới ({start:HH:mm dd/MM}): Toàn khách sạn chỉ còn {quotaAtStart.RemainingAvailableSlots}/{quotaAtStart.TotalOperationalRooms} phòng trống ({holdingSummary}). Nhắc khách trả đúng hạn trước {start:HH:mm dd/MM}.",
                            UpcomingBookings = quotaAtStart.HoldingBookings
                        };
                    }
                }
            }
        }

        if (firstTightNotice is not null)
        {
            return firstTightNotice;
        }

        return new LuuTruCheckInScheduleWarningViewModel
        {
            UpcomingBookings = upcomingList
        };
    }

    public async Task<Result<Guid>> CheckInAsync(
        string currentUser,
        CheckInViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Chỉ Admin hoặc Lễ tân mới được phép thực hiện nhận phòng.");
        }

        if (model.PhongId == Guid.Empty)
        {
            return Result<Guid>.Fail(400, "Vui lòng chọn phòng nhận.");
        }

        if ((model.KhachHangId is null || model.KhachHangId == Guid.Empty)
            && string.IsNullOrWhiteSpace(model.TenKhachMoi))
        {
            return Result<Guid>.Fail(400, "Vui lòng chọn khách hàng hoặc nhập tên khách hàng mới.");
        }

        var frontBytesRes = await SharedFunctions.ReadImageBytesAsync(model.FileCccdMatTruoc, "CCCD mặt trước", cancellationToken);
        if (!frontBytesRes.Success)
        {
            return Result<Guid>.Fail(frontBytesRes.Code, frontBytesRes.Message ?? "Ảnh CCCD mặt trước không hợp lệ.");
        }

        var backBytesRes = await SharedFunctions.ReadImageBytesAsync(model.FileCccdMatSau, "CCCD mặt sau", cancellationToken);
        if (!backBytesRes.Success)
        {
            return Result<Guid>.Fail(backBytesRes.Code, backBytesRes.Message ?? "Ảnh CCCD mặt sau không hợp lệ.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var lockRes = await BookingRoomReconciler.AcquireRoomLocksAsync(
            [model.PhongId],
            tx.Transaction,
            tx.Connection,
            cancellationToken);
        if (!lockRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(lockRes.Code, lockRes.Message ?? "Phòng đang được xử lý đồng thời.");
        }

        var phong = await _phongs.GetItemPhongAsync(model.PhongId.ToString(), tx.Transaction, tx.Connection, cancellationToken);
        if (phong is null || phong.LoaiPhongId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy phòng được chọn.");
        }

        if (phong.TrangThaiPhong is not ((int)TrangThaiPhongEnum.PhongTrong
            or (int)TrangThaiPhongEnum.SanSangDonKhach
            or (int)TrangThaiPhongEnum.DaDat))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, $"Phòng P.{phong.SoPhong} đang ở trạng thái {EnumExtensions.GetTrangThaiPhongDescription(phong.TrangThaiPhong)}, chưa sẵn sàng để nhận phòng.");
        }

        if (phong.TrangThaiPhong == (int)TrangThaiPhongEnum.DaDat)
        {
            if (!model.DatPhongId.HasValue || model.DatPhongId.Value == Guid.Empty)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, $"Phòng P.{phong.SoPhong} đang ở trạng thái Đã đặt, vui lòng nhận phòng từ mục Đặt phòng hoặc hủy phiếu đặt trước.");
            }

            var bookingDetailsForRoom = await _datPhongs.GetListChiTietDatPhongAsync(
                model.DatPhongId.Value,
                phong.PhongId,
                tx.Transaction,
                tx.Connection,
                cancellationToken);
            if (!bookingDetailsForRoom.Any(d => d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong))
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, $"Phòng P.{phong.SoPhong} đang ở trạng thái Đã đặt cho phiếu khác, vui lòng chọn phòng trống.");
            }
        }

        var hotelNow = _businessDateProvider.GetLocalNow();
        var scheduleConflict = await BuildCheckInScheduleWarningCoreAsync(
            model.PhongId,
            model.DatPhongId,
            hotelNow,
            model.GioTraDuKien,
            model.HinhThucThue,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (scheduleConflict.HasHardRoomConflict && !model.XacNhanBoQuaCanhBao)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(
                409,
                scheduleConflict.Message
                    ?? $"Phòng P.{phong.SoPhong} đã có lịch đặt cho phiếu khác trong khung giờ này. Chọn phòng khác hoặc xác nhận bỏ qua cảnh báo.");
        }

        var khachHangId = model.KhachHangId ?? Guid.Empty;
        string khachTen = model.TenKhachMoi?.Trim() ?? string.Empty;

        if (khachHangId == Guid.Empty)
        {
            var newKh = await _khachHangs.CreateItemKhachHangAsync(
                new KhachHang
                {
                    HoTen = khachTen,
                    NgaySinh = ResolveNgaySinh(model.NgaySinhMoi, model.NamSinhMoi),
                    SoDienThoai = model.SoDienThoaiMoi?.Trim(),
                    SoGiayTo = model.SoGiayToMoi?.Trim(),
                    GioiTinh = ResolveGioiTinh(model.GioiTinhMoi),
                    CccdMatTruoc = frontBytesRes.Data,
                    CccdMatSau = backBytesRes.Data,
                    TrangThai = 1,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!newKh.Success || newKh.Data == Guid.Empty)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(newKh.Code, newKh.Message ?? "Không thể tạo nhanh hồ sơ khách hàng.");
            }
            khachHangId = newKh.Data;
        }
        else
        {
            var existingKh = await _khachHangs.GetItemKhachHangAsync(khachHangId, tx.Transaction, tx.Connection, cancellationToken);
            if (existingKh is null)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(404, "Không tìm thấy khách hàng được chọn.");
            }
            khachTen = existingKh.HoTen ?? string.Empty;
        }

        var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken);
        var hinhThuc = Enum.IsDefined(typeof(HinhThucThueEnum), model.HinhThucThue)
            ? model.HinhThucThue
            : (int)HinhThucThueEnum.TheoNgay;

        var defaultPrice = hinhThuc switch
        {
            (int)HinhThucThueEnum.TheoGio => loaiPhong?.GiaGio ?? 0m,
            (int)HinhThucThueEnum.QuaDem => loaiPhong?.GiaQuaDem ?? 0m,
            _ => loaiPhong?.GiaNgay ?? 0m
        };

        var donGiaApDung = model.DonGiaTuyChinh.HasValue && model.DonGiaTuyChinh.Value >= 0
            ? model.DonGiaTuyChinh.Value
            : defaultPrice;

        var coGuestIds = new List<Guid>();
        var seenGuestIds = new HashSet<Guid> { khachHangId };

        foreach (var id in (model.KhachCungPhongIds ?? []).Where(id => id != Guid.Empty))
        {
            if (seenGuestIds.Add(id))
            {
                coGuestIds.Add(id);
            }
        }

        var coGuestEntries = model.KhachDiCung ?? [];
        for (var idx = 0; idx < coGuestEntries.Count; idx++)
        {
            var entry = coGuestEntries[idx];
            if (entry.KhachHangId.HasValue && entry.KhachHangId.Value != Guid.Empty)
            {
                if (entry.KhachHangId.Value == khachHangId)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result<Guid>.Fail(400, $"Khách đi cùng #{idx + 2} trùng với người đại diện.");
                }

                var existingCo = await _khachHangs.GetItemKhachHangAsync(entry.KhachHangId.Value, tx.Transaction, tx.Connection, cancellationToken);
                if (existingCo is null)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result<Guid>.Fail(404, $"Không tìm thấy khách đi cùng #{idx + 2} trong danh sách.");
                }

                if (seenGuestIds.Add(entry.KhachHangId.Value))
                {
                    coGuestIds.Add(entry.KhachHangId.Value);
                }
                continue;
            }

            if (string.IsNullOrWhiteSpace(entry.HoTen))
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, $"Vui lòng nhập họ tên đầy đủ cho khách đi cùng #{idx + 2} (hoặc xóa dòng trống).");
            }

            var coFrontRes = await SharedFunctions.ReadImageBytesAsync(entry.FileCccdMatTruoc, $"CCCD mặt trước (khách #{idx + 2})", cancellationToken);
            if (!coFrontRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(coFrontRes.Code, coFrontRes.Message ?? "Ảnh CCCD mặt trước của khách đi cùng không hợp lệ.");
            }

            var coBackRes = await SharedFunctions.ReadImageBytesAsync(entry.FileCccdMatSau, $"CCCD mặt sau (khách #{idx + 2})", cancellationToken);
            if (!coBackRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(coBackRes.Code, coBackRes.Message ?? "Ảnh CCCD mặt sau của khách đi cùng không hợp lệ.");
            }

            var newCoKh = await _khachHangs.CreateItemKhachHangAsync(
                new KhachHang
                {
                    HoTen = entry.HoTen.Trim(),
                    NgaySinh = ResolveNgaySinh(entry.NgaySinh, entry.NamSinh),
                    SoDienThoai = entry.SoDienThoai?.Trim(),
                    SoGiayTo = entry.SoGiayTo?.Trim(),
                    GioiTinh = ResolveGioiTinh(entry.GioiTinh),
                    CccdMatTruoc = coFrontRes.Data,
                    CccdMatSau = coBackRes.Data,
                    TrangThai = 1,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!newCoKh.Success || newCoKh.Data == Guid.Empty)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(newCoKh.Code, newCoKh.Message ?? $"Không thể lưu thông tin khách đi cùng #{idx + 2}.");
            }

            if (seenGuestIds.Add(newCoKh.Data))
            {
                coGuestIds.Add(newCoKh.Data);
            }
        }

        var totalGuests = Math.Max(model.SoNguoiO, 1 + coGuestIds.Count);
        var maxGuests = loaiPhong?.SoKhachToiDa is > 0 ? loaiPhong.SoKhachToiDa.Value : 2;
        if (totalGuests > maxGuests && !model.XacNhanVuotSucChua)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(
                400,
                $"Loại phòng '{loaiPhong?.TenLoaiPhong ?? "tiêu chuẩn"}' chỉ cho phép tối đa {maxGuests} khách/phòng (đang nhập {totalGuests} khách).",
                ["OVER_CAPACITY"]);
        }

        var nowLocal = hotelNow;
        var resolvedGioTra = model.GioTraDuKien
            ?? BookingRoomReconciler.ComputeSuggestedCheckout(
                nowLocal,
                hinhThuc,
                _businessDateProvider.BusinessDayStartHour);
        if (resolvedGioTra <= nowLocal)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Giờ trả dự kiến phải sau thời điểm nhận phòng.");
        }

        var createLt = await _luuTrus.CreateItemLuuTruAsync(
            new LuuTru
            {
                DatPhongId = model.DatPhongId,
                PhongId = phong.PhongId,
                KhachHangId = khachHangId,
                HinhThucThue = hinhThuc,
                DonGiaApDung = donGiaApDung,
                GioNhanPhong = nowLocal,
                GioTraDuKien = resolvedGioTra,
                SoNguoiO = totalGuests,
                CoXuatHoaDon = model.CoXuatHoaDon,
                TrangThai = (int)TrangThaiLuuTruEnum.DangO,
                GhiChu = model.GhiChu?.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!createLt.Success || createLt.Data == Guid.Empty)
        {
            await tx.RollbackAsync(cancellationToken);
            return createLt;
        }

        // Luu khach chinh + khach o cung phong vao LuuTruKhach
        var mainGuestRes = await _luuTrus.CreateItemLuuTruKhachAsync(
            new LuuTruKhach
            {
                LuuTruId = createLt.Data,
                KhachHangId = khachHangId,
                LaKhachChinh = true,
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!mainGuestRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(mainGuestRes.Code, mainGuestRes.Message ?? "Không thể lưu khách đại diện vào phòng.");
        }

        foreach (var coId in coGuestIds)
        {
            var coRes = await _luuTrus.CreateItemLuuTruKhachAsync(
                new LuuTruKhach
                {
                    LuuTruId = createLt.Data,
                    KhachHangId = coId,
                    LaKhachChinh = false,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!coRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(coRes.Code, coRes.Message ?? "Không thể xếp khách ở cùng vào phòng.");
            }
        }

        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);

        var phieuRes = await _phieuTinhTiens.CreateItemPhieuTinhTienAsync(
            new PhieuTinhTien
            {
                LuuTruId = createLt.Data,
                NgayNghiepVu = businessDate,
                GhiChu = model.CoXuatHoaDon ? "Khách yêu cầu xuất hóa đơn" : "Lưu trú không xuất hóa đơn",
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!phieuRes.Success || phieuRes.Data == Guid.Empty)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(phieuRes.Code, phieuRes.Message ?? "Không thể tạo phiếu tính tiền.");
        }

        var hinhThucText = EnumExtensions.GetHinhThucThueDescription(hinhThuc);
        const decimal soLuongBanDau = 1m;
        var lineRes = await _phieuTinhTiens.CreateItemChiTietPhieuTinhTienAsync(
            new ChiTietPhieuTinhTien
            {
                PhieuTinhTienId = phieuRes.Data,
                LoaiDong = (int)LoaiDongPhieuTinhTienEnum.TienPhong,
                DienGiai = $"Tiền phòng P.{phong.SoPhong} ({hinhThucText})",
                SoLuong = soLuongBanDau,
                DonGia = donGiaApDung,
                NgayNghiepVu = businessDate,
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!lineRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return lineRes;
        }

        if (model.CoXuatHoaDon
            && (!string.IsNullOrWhiteSpace(model.TenDonVi)
                || !string.IsNullOrWhiteSpace(model.MaSoThue)
                || !string.IsNullOrWhiteSpace(model.DiaChi)
                || !string.IsNullOrWhiteSpace(model.EmailNhan)))
        {
            var invRes = await _hoaDonService.UpsertInTransactionAsync(
                phieuRes.Data,
                model.TenDonVi,
                model.MaSoThue,
                model.DiaChi,
                model.EmailNhan,
                donGiaApDung,
                "TM/CK",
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
                return invRes;
            }
        }

        // Neu Check-in tu DatPhong -> phan bo tien coc vao Folio & danh dau ChiTietDatPhong / DatPhong
        if (model.DatPhongId.HasValue && model.DatPhongId.Value != Guid.Empty)
        {
            var dp = await _datPhongs.GetItemDatPhongAsync(
                model.DatPhongId.Value.ToString(),
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            var dpDetails = await _datPhongs.GetListChiTietDatPhongAsync(
                model.DatPhongId.Value,
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);

            var targetDetailId = model.ChiTietDatPhongId;
            if ((!targetDetailId.HasValue || targetDetailId.Value == Guid.Empty) && dpDetails.Count > 0)
            {
                targetDetailId = dpDetails
                    .FirstOrDefault(d => d.PhongId == model.PhongId && d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong)
                    ?.ChiTietDatPhongId;
            }

            var createdNewDetail = false;
            if (targetDetailId.HasValue && targetDetailId.Value != Guid.Empty)
            {
                await _datPhongs.UpdateItemChiTietDatPhongAsync(
                    new ChiTietDatPhong
                    {
                        ChiTietDatPhongId = targetDetailId.Value,
                        TrangThai = (int)TrangThaiChiTietDatPhongEnum.DaCheckIn,
                        CurrentUser = currentUser
                    },
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);
            }
            else
            {
                var createDetailRes = await _datPhongs.CreateItemChiTietDatPhongAsync(
                    new ChiTietDatPhong
                    {
                        DatPhongId = model.DatPhongId.Value,
                        PhongId = phong.PhongId,
                        HinhThucThue = hinhThuc,
                        DonGiaDuKien = donGiaApDung,
                        TrangThai = (int)TrangThaiChiTietDatPhongEnum.DaCheckIn,
                        CurrentUser = currentUser
                    },
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!createDetailRes.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return createDetailRes;
                }

                targetDetailId = createDetailRes.Data;
                createdNewDetail = true;
            }

            if (dp is not null && (dp.TongTienCoc ?? 0m) > 0m)
            {
                var existingAllocs = await _phieuTinhTiens.GetListPhanBoCocAsync(
                    datPhongId: dp.DatPhongId,
                    transaction: tx.Transaction,
                    connection: tx.Connection,
                    cancellationToken: cancellationToken);

                var allocated = existingAllocs.Sum(a => a.SoTien ?? 0m);
                var remainingDeposit = (dp.TongTienCoc ?? 0m) - allocated;

                if (remainingDeposit > 0m)
                {
                    var detailRemaining = dpDetails.Count(d =>
                        d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong
                        && d.ChiTietDatPhongId != targetDetailId);
                    var checkedInCount = dpDetails.Count(d =>
                        d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.DaCheckIn
                        || d.ChiTietDatPhongId == targetDetailId)
                        + (createdNewDetail ? 1 : 0);
                    var plannedRemaining = (dp.SoPhongDuKien ?? 0) > checkedInCount
                        ? dp.SoPhongDuKien!.Value - checkedInCount
                        : 0;
                    var remainingRooms = Math.Max(detailRemaining, plannedRemaining);

                    var allocAmount = remainingRooms <= 0
                        ? remainingDeposit
                        : Math.Min(remainingDeposit, donGiaApDung > 0m ? donGiaApDung : remainingDeposit);

                    if (allocAmount > 0m)
                    {
                        var allocRes = await _phieuTinhTiens.CreateItemPhanBoCocAsync(
                            new PhanBoCoc
                            {
                                DatPhongId = dp.DatPhongId,
                                PhieuTinhTienId = phieuRes.Data,
                                SoTien = allocAmount,
                                CurrentUser = currentUser
                            },
                            tx.Transaction,
                            tx.Connection,
                            cancellationToken);

                        if (!allocRes.Success)
                        {
                            await tx.RollbackAsync(cancellationToken);
                            return allocRes;
                        }
                    }
                }
            }

            var isEstimateBooking = dp is not null && dp.LaDatUocChung == true;
            var finalizeSingleEstimate = dp is not null && dp.LaDatUocChung == true && dp.UocChungDaChot != true;
            var actualCheckedCount = dpDetails.Count(d =>
                d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.DaCheckIn
                || d.ChiTietDatPhongId == targetDetailId)
                + (createdNewDetail ? 1 : 0);

            await _datPhongs.UpdateItemDatPhongAsync(
                new DatPhong
                {
                    DatPhongId = model.DatPhongId.Value,
                    TrangThai = (int)TrangThaiDatPhongEnum.DaNhan,
                    SoPhongThucTe = isEstimateBooking ? actualCheckedCount : null,
                    SoKhachThucTe = isEstimateBooking ? totalGuests : null,
                    UocChungDaChot = finalizeSingleEstimate ? true : null,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);
        }

        var oldStatus = phong.TrangThaiPhong;
        phong.TrangThaiPhong = (int)TrangThaiPhongEnum.DangCoKhach;
        phong.CurrentUser = currentUser;

        var updPhong = await _phongs.UpdateItemPhongAsync(phong, tx.Transaction, tx.Connection, cancellationToken);
        if (!updPhong.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(updPhong.Code, updPhong.Message ?? "Không thể cập nhật trạng thái phòng.");
        }

        var lichSuRes = await _lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
            new LichSuTrangThaiPhong
            {
                PhongId = phong.PhongId,
                TuTrangThai = oldStatus,
                DenTrangThai = (int)TrangThaiPhongEnum.DangCoKhach,
                HanhDongNguon = "NhanPhong",
                LuuTruId = createLt.Data,
                DatPhongId = model.DatPhongId,
                GhiChu = $"Nhận phòng: {khachTen} ({hinhThucText})",
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!lichSuRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return lichSuRes;
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "LuuTru",
            createLt.Data,
            "NhanPhong",
            $"Nhận phòng P.{phong.SoPhong} cho khách {khachTen}, gói {hinhThucText}, giá {donGiaApDung:#,##0}đ, xuất HĐ: {(model.CoXuatHoaDon ? "Có" : "Không")}.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        if (scheduleConflict.HasConflict && !string.IsNullOrWhiteSpace(scheduleConflict.Message))
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "LuuTru",
                createLt.Data,
                model.XacNhanBoQuaCanhBao ? "XacNhanBoQuaCanhBao" : "CanhBaoTrungLichPhong",
                $"[LuuTruId={createLt.Data}][Phong=P.{phong.SoPhong}] {scheduleConflict.Message}",
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
        var checkInMsg = scheduleConflict.HasConflict && !string.IsNullOrWhiteSpace(scheduleConflict.Message)
            ? $"Nhận phòng P.{phong.SoPhong} thành công. ({scheduleConflict.Message})"
            : $"Nhận phòng P.{phong.SoPhong} thành công.";
        return Result<Guid>.Ok(createLt.Data, checkInMsg);
    }

    public async Task<Result> BatchCheckInFromBookingAsync(
        string currentUser,
        DatPhongBatchCheckInViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Chỉ Admin hoặc Lễ tân mới được phép thực hiện nhận phòng.");
        }

        if (model.DatPhongId == Guid.Empty)
        {
            return Result.Fail(400, "Phiếu đặt phòng không hợp lệ.");
        }

        var selectedIds = (model.PhongIds ?? []).Where(id => id != Guid.Empty).Distinct().ToList();
        if (selectedIds.Count == 0)
        {
            return Result.Fail(400, "Vui lòng chọn ít nhất 1 phòng để nhận.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var dp = await _datPhongs.GetItemDatPhongAsync(model.DatPhongId.ToString(), tx.Transaction, tx.Connection, cancellationToken);
        if (dp is null || !dp.DatPhongId.HasValue || !dp.KhachHangId.HasValue)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phiếu đặt phòng.");
        }

        if (dp.TrangThai is not ((int)TrangThaiDatPhongEnum.ChoNhan or (int)TrangThaiDatPhongEnum.DaNhan))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Phiếu đặt phòng không còn ở trạng thái Chờ nhận hoặc Đã nhận.");
        }

        var kh = await _khachHangs.GetItemKhachHangAsync(dp.KhachHangId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (kh is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy khách hàng của phiếu đặt phòng.");
        }

        var hotelNow = _businessDateProvider.GetLocalNow();
        var hinhThuc = Enum.IsDefined(typeof(HinhThucThueEnum), model.HinhThucThue)
            ? model.HinhThucThue
            : (dp.HinhThucThueDuKien is 1 or 2 or 3 ? dp.HinhThucThueDuKien.Value : (int)HinhThucThueEnum.TheoNgay);
        var gioTraDuKien = model.GioTraDuKien ?? dp.NgayTraDuKien;
        var nowLocal = hotelNow;

        if (!gioTraDuKien.HasValue || gioTraDuKien.Value <= nowLocal)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Giờ trả dự kiến phải sau thời điểm nhận phòng.");
        }

        var batchScheduleNotices = new List<string>();
        var batchHardConflicts = new List<string>();
        foreach (var pid in selectedIds)
        {
            var warning = await BuildCheckInScheduleWarningCoreAsync(
                pid,
                dp.DatPhongId,
                nowLocal,
                gioTraDuKien,
                hinhThuc,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (warning.HasHardRoomConflict)
            {
                var warnPhong = await _phongs.GetItemPhongAsync(pid.ToString(), tx.Transaction, tx.Connection, cancellationToken);
                var roomLabel = RoomDisplayHelper.FormatRoom(warnPhong?.SoPhong, warnPhong?.Tang);
                if (!model.XacNhanBoQuaCanhBao)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result.Fail(409, $"Phòng {roomLabel}: {warning.Message}");
                }
                batchHardConflicts.Add(roomLabel);
            }
            else if ((warning.HasConflict || warning.HasTightScheduleNotice) && !string.IsNullOrWhiteSpace(warning.Message))
            {
                batchScheduleNotices.Add(warning.Message);
            }
        }

        var recRes = await BookingRoomReconciler.ReconcileForCheckInAsync(
            dp,
            selectedIds,
            model.SoKhachThucTe ?? dp.SoNguoiDuKien,
            finalizeEstimate: true,
            lockNewRoomsWithin24h: false,
            hotelNow,
            currentUser,
            _datPhongs,
            _phongs,
            _loaiPhongs,
            _luuTrus,
            _lichSuPhongs,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!recRes.Success || recRes.Data is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(recRes.Code, recRes.Message ?? "Không thể đồng bộ danh sách phòng trước khi nhận.");
        }

        var heldMap = recRes.Data.SelectedHeldDetails;
        var roomsToCheckIn = selectedIds.Where(heldMap.ContainsKey).ToList();
        if (roomsToCheckIn.Count == 0)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Các phòng đã chọn đều đã nhận trước đó.");
        }

        var existingAllocs = await _phieuTinhTiens.GetListPhanBoCocAsync(
            datPhongId: dp.DatPhongId,
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);
        var remainingDeposit = Math.Max(0m, (dp.TongTienCoc ?? 0m) - existingAllocs.Sum(a => a.SoTien ?? 0m));

        var hinhThucText = EnumExtensions.GetHinhThucThueDescription(hinhThuc);
        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);
        var khachTen = kh.HoTen ?? dp.TenKhachHang ?? string.Empty;
        var checkedInLabels = new List<string>(roomsToCheckIn.Count);

        for (var idx = 0; idx < roomsToCheckIn.Count; idx++)
        {
            var phongId = roomsToCheckIn[idx];
            var detail = heldMap[phongId];

            var phong = await _phongs.GetItemPhongAsync(phongId.ToString(), tx.Transaction, tx.Connection, cancellationToken);
            if (phong is null || phong.LoaiPhongId is null)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(404, "Không tìm thấy phòng được chọn.");
            }

            if (phong.TrangThaiPhong is not ((int)TrangThaiPhongEnum.PhongTrong
                or (int)TrangThaiPhongEnum.SanSangDonKhach
                or (int)TrangThaiPhongEnum.DaDat))
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(400, $"Phòng P.{phong.SoPhong} đang ở trạng thái {EnumExtensions.GetTrangThaiPhongDescription(phong.TrangThaiPhong)}, chưa sẵn sàng để nhận phòng.");
            }

            var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken);
            var donGiaApDung = hinhThuc switch
            {
                (int)HinhThucThueEnum.TheoGio => loaiPhong?.GiaGio ?? 0m,
                (int)HinhThucThueEnum.QuaDem => loaiPhong?.GiaQuaDem ?? 0m,
                _ => loaiPhong?.GiaNgay ?? 0m
            };

            var createLt = await _luuTrus.CreateItemLuuTruAsync(
                new LuuTru
                {
                    DatPhongId = dp.DatPhongId,
                    PhongId = phong.PhongId,
                    KhachHangId = dp.KhachHangId,
                    HinhThucThue = hinhThuc,
                    DonGiaApDung = donGiaApDung,
                    GioNhanPhong = nowLocal,
                    GioTraDuKien = gioTraDuKien,
                    SoNguoiO = 1,
                    CoXuatHoaDon = model.CoXuatHoaDon,
                    TrangThai = (int)TrangThaiLuuTruEnum.DangO,
                    GhiChu = model.GhiChu?.Trim(),
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!createLt.Success || createLt.Data == Guid.Empty)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(createLt.Code, createLt.Message ?? $"Không thể tạo lưu trú cho phòng P.{phong.SoPhong}.");
            }

            var mainGuestRes = await _luuTrus.CreateItemLuuTruKhachAsync(
                new LuuTruKhach
                {
                    LuuTruId = createLt.Data,
                    KhachHangId = dp.KhachHangId,
                    LaKhachChinh = true,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!mainGuestRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(mainGuestRes.Code, mainGuestRes.Message ?? "Không thể lưu khách đại diện vào phòng.");
            }

            var phieuRes = await _phieuTinhTiens.CreateItemPhieuTinhTienAsync(
                new PhieuTinhTien
                {
                    LuuTruId = createLt.Data,
                    NgayNghiepVu = businessDate,
                    GhiChu = model.CoXuatHoaDon ? "Khách yêu cầu xuất hóa đơn" : "Lưu trú không xuất hóa đơn",
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!phieuRes.Success || phieuRes.Data == Guid.Empty)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(phieuRes.Code, phieuRes.Message ?? "Không thể tạo phiếu tính tiền.");
            }

            var lineRes = await _phieuTinhTiens.CreateItemChiTietPhieuTinhTienAsync(
                new ChiTietPhieuTinhTien
                {
                    PhieuTinhTienId = phieuRes.Data,
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.TienPhong,
                    DienGiai = $"Tiền phòng P.{phong.SoPhong} ({hinhThucText})",
                    SoLuong = 1m,
                    DonGia = donGiaApDung,
                    NgayNghiepVu = businessDate,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!lineRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(lineRes.Code, lineRes.Message ?? "Không thể ghi tiền phòng ban đầu.");
            }

            if (detail.ChiTietDatPhongId.HasValue)
            {
                await _datPhongs.UpdateItemChiTietDatPhongAsync(
                    new ChiTietDatPhong
                    {
                        ChiTietDatPhongId = detail.ChiTietDatPhongId.Value,
                        HinhThucThue = hinhThuc,
                        DonGiaDuKien = donGiaApDung,
                        TrangThai = (int)TrangThaiChiTietDatPhongEnum.DaCheckIn,
                        CurrentUser = currentUser
                    },
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);
            }

            if (remainingDeposit > 0m)
            {
                var allocAmount = idx == roomsToCheckIn.Count - 1
                    ? remainingDeposit
                    : Math.Min(remainingDeposit, donGiaApDung > 0m ? donGiaApDung : remainingDeposit);

                if (allocAmount > 0m)
                {
                    var allocRes = await _phieuTinhTiens.CreateItemPhanBoCocAsync(
                        new PhanBoCoc
                        {
                            DatPhongId = dp.DatPhongId,
                            PhieuTinhTienId = phieuRes.Data,
                            SoTien = allocAmount,
                            CurrentUser = currentUser
                        },
                        tx.Transaction,
                        tx.Connection,
                        cancellationToken);

                    if (!allocRes.Success)
                    {
                        await tx.RollbackAsync(cancellationToken);
                        return Result.Fail(allocRes.Code, allocRes.Message ?? "Không thể phân bổ tiền cọc.");
                    }

                    remainingDeposit -= allocAmount;
                }
            }

            var oldStatus = phong.TrangThaiPhong;
            phong.TrangThaiPhong = (int)TrangThaiPhongEnum.DangCoKhach;
            phong.CurrentUser = currentUser;

            var updPhong = await _phongs.UpdateItemPhongAsync(phong, tx.Transaction, tx.Connection, cancellationToken);
            if (!updPhong.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(updPhong.Code, updPhong.Message ?? "Không thể cập nhật trạng thái phòng.");
            }

            var lichSuRes = await _lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
                new LichSuTrangThaiPhong
                {
                    PhongId = phong.PhongId,
                    TuTrangThai = oldStatus,
                    DenTrangThai = (int)TrangThaiPhongEnum.DangCoKhach,
                    HanhDongNguon = "NhanPhong",
                    LuuTruId = createLt.Data,
                    DatPhongId = dp.DatPhongId,
                    GhiChu = $"Nhận phòng hàng loạt ({dp.MaDatPhong}): {khachTen} ({hinhThucText})",
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!lichSuRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(lichSuRes.Code, lichSuRes.Message ?? "Không thể ghi lịch sử trạng thái phòng.");
            }

            checkedInLabels.Add(RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang));
        }

        await _datPhongs.UpdateItemDatPhongAsync(
            new DatPhong
            {
                DatPhongId = dp.DatPhongId.Value,
                TrangThai = (int)TrangThaiDatPhongEnum.DaNhan,
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        await _nhatKy.GhiAsync(
            currentUser,
            "LuuTru",
            dp.DatPhongId,
            dp.LaDatUocChung == true ? "ChotGiuChoNhanPhong" : "NhanPhongHangLoat",
            $"[DatPhongId={dp.DatPhongId}] Chốt nhận {checkedInLabels.Count} phòng (giữ chỗ ban đầu: {dp.SoPhongDuKien ?? checkedInLabels.Count}) từ phiếu {dp.MaDatPhong} cho khách {khachTen}: {string.Join(", ", checkedInLabels)} ({hinhThucText}).",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        if (batchScheduleNotices.Count > 0)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "LuuTru",
                dp.DatPhongId,
                "CanhBaoTrungLichPhong",
                $"[DatPhongId={dp.DatPhongId}] Cảnh báo lịch khi nhận {checkedInLabels.Count} phòng phiếu {dp.MaDatPhong}: {string.Join(" | ", batchScheduleNotices)}",
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);
        }

        if (model.XacNhanBoQuaCanhBao)
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "DatPhong",
                dp.DatPhongId,
                "XacNhanBoQuaCanhBao",
                $"[DatPhongId={dp.DatPhongId}] Lễ tân xác nhận bỏ qua cảnh báo khi nhận {checkedInLabels.Count} phòng phiếu {dp.MaDatPhong}."
                    + (batchHardConflicts.Count > 0 ? $" Trùng lịch đặt phòng: {string.Join(", ", batchHardConflicts)}." : string.Empty),
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
        var noticeText = batchScheduleNotices.Count > 0
            ? $" Lưu ý: {string.Join(" | ", batchScheduleNotices)}"
            : string.Empty;
        return Result.Ok($"Đã nhận {checkedInLabels.Count} phòng ({string.Join(", ", checkedInLabels)}) thành công.{noticeText}");
    }

    public async Task<Result> DoiPhongAsync(
        string currentUser,
        DoiPhongViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền đổi phòng.");
        }

        if (string.IsNullOrWhiteSpace(model.LyDo))
        {
            return Result.Fail(400, "Vui lòng nhập lý do đổi phòng.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var luuTru = await _luuTrus.GetItemLuuTruAsync(model.LuuTruId, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null || luuTru.LuuTruId is null || luuTru.PhongId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy hồ sơ lưu trú.");
        }
        var luuTruId = luuTru.LuuTruId.Value;

        if (luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Chỉ có thể đổi phòng khi khách đang lưu trú.");
        }

        if (luuTru.PhongId.Value == model.DenPhongId)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Phòng đích phải khác phòng hiện tại.");
        }

        var tuPhong = await _phongs.GetItemPhongAsync(luuTru.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
        var denPhong = await _phongs.GetItemPhongAsync(model.DenPhongId.ToString(), tx.Transaction, tx.Connection, cancellationToken);
        if (tuPhong is null || denPhong is null || denPhong.LoaiPhongId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phòng cũ hoặc phòng đích.");
        }

        if (denPhong.TrangThaiPhong is not ((int)TrangThaiPhongEnum.PhongTrong or (int)TrangThaiPhongEnum.SanSangDonKhach))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, $"Phòng P.{denPhong.SoPhong} chưa sẵn sàng để chuyển khách sang.");
        }

        var loaiMoi = await _loaiPhongs.GetItemLoaiPhongAsync(denPhong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken);
        var maxGuestsDest = loaiMoi?.SoKhachToiDa is > 0 ? loaiMoi.SoKhachToiDa.Value : 2;
        var currentStayGuests = await _luuTrus.GetListLuuTruKhachAsync(luuTru.LuuTruId, tx.Transaction, tx.Connection, cancellationToken);
        var guestCount = Math.Max(luuTru.SoNguoiO ?? 1, currentStayGuests.Count);
        if (guestCount > maxGuestsDest && !model.XacNhanVuotSucChua)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(
                400,
                $"Phòng đích P.{denPhong.SoPhong} ({loaiMoi?.TenLoaiPhong}) chỉ cho phép tối đa {maxGuestsDest} khách (lượt lưu trú hiện có {guestCount} khách).",
                ["OVER_CAPACITY"]);
        }

        var newPrice = luuTru.DonGiaApDung ?? 0m;
        if (!model.GiuNguyenGiaCu)
        {
            newPrice = luuTru.HinhThucThue switch
            {
                (int)HinhThucThueEnum.TheoGio => loaiMoi?.GiaGio ?? newPrice,
                (int)HinhThucThueEnum.QuaDem => loaiMoi?.GiaQuaDem ?? newPrice,
                _ => loaiMoi?.GiaNgay ?? newPrice
            };
        }

        // Đổi phòng sang đơn giá khác: chốt dòng tiền phòng cũ và tạo dòng mới.
        if (Math.Abs((luuTru.DonGiaApDung ?? 0m) - newPrice) >= 0.5m)
        {
            var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(luuTruId, tx.Transaction, tx.Connection, cancellationToken);
            if (phieu?.PhieuTinhTienId is Guid phieuTinhTienId)
            {
                var chiTiet = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(phieuTinhTienId, tx.Transaction, tx.Connection, cancellationToken);
                var splitRes = await _roomCharges.SplitOnRoomChangeAsync(
                    phieu,
                    luuTru,
                    chiTiet,
                    denPhong.SoPhong ?? string.Empty,
                    newPrice,
                    currentUser,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!splitRes.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result.Fail(splitRes.Code, splitRes.Message ?? "Không thể tách dòng tiền phòng khi đổi phòng.");
                }
            }
        }

        var updLt = await _luuTrus.UpdateItemLuuTruAsync(
            new LuuTru
            {
                LuuTruId = luuTru.LuuTruId,
                PhongId = denPhong.PhongId,
                DonGiaApDung = newPrice,
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!updLt.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return updLt;
        }

        // Phong cu -> Cho don phong (3)
        tuPhong.TrangThaiPhong = (int)TrangThaiPhongEnum.ChoDonPhong;
        tuPhong.CurrentUser = currentUser;
        await _phongs.UpdateItemPhongAsync(tuPhong, tx.Transaction, tx.Connection, cancellationToken);
        await _lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
            new LichSuTrangThaiPhong
            {
                PhongId = tuPhong.PhongId,
                TuTrangThai = (int)TrangThaiPhongEnum.DangCoKhach,
                DenTrangThai = (int)TrangThaiPhongEnum.ChoDonPhong,
                HanhDongNguon = "DoiPhong",
                LuuTruId = luuTru.LuuTruId,
                GhiChu = $"Khách chuyển sang P.{denPhong.SoPhong}: {model.LyDo.Trim()}",
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        // Phong moi -> Dang co khach (2)
        var oldDestStatus = denPhong.TrangThaiPhong;
        denPhong.TrangThaiPhong = (int)TrangThaiPhongEnum.DangCoKhach;
        denPhong.CurrentUser = currentUser;
        await _phongs.UpdateItemPhongAsync(denPhong, tx.Transaction, tx.Connection, cancellationToken);
        await _lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
            new LichSuTrangThaiPhong
            {
                PhongId = denPhong.PhongId,
                TuTrangThai = oldDestStatus,
                DenTrangThai = (int)TrangThaiPhongEnum.DangCoKhach,
                HanhDongNguon = "DoiPhong",
                LuuTruId = luuTru.LuuTruId,
                GhiChu = $"Khách chuyển từ P.{tuPhong.SoPhong} sang: {model.LyDo.Trim()}",
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        await _luuTrus.CreateItemLichSuDoiPhongAsync(
            new LichSuDoiPhong
            {
                LuuTruId = luuTru.LuuTruId,
                TuPhongId = tuPhong.PhongId,
                DenPhongId = denPhong.PhongId,
                LyDo = model.LyDo.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        await _nhatKy.GhiAsync(
            currentUser,
            "LuuTru",
            luuTru.LuuTruId,
            "DoiPhong",
            $"Đổi phòng khách {luuTru.TenKhachHang} từ P.{tuPhong.SoPhong} sang P.{denPhong.SoPhong}. Lý do: {model.LyDo.Trim()}",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result.Ok($"Đã chuyển khách từ P.{tuPhong.SoPhong} sang P.{denPhong.SoPhong}.");
    }

    public async Task<Result<CheckOutPreviewViewModel>> GetCheckOutPreviewAsync(
        string currentUser,
        Guid luuTruId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<CheckOutPreviewViewModel>.Fail(403, "Bạn không có quyền xem thông tin trả phòng.");
        }

        if (luuTruId == Guid.Empty)
        {
            return Result<CheckOutPreviewViewModel>.Fail(400, "Thiếu mã lưu trú.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(luuTruId, cancellationToken: cancellationToken);
        if (luuTru is null || !luuTru.LuuTruId.HasValue)
        {
            return Result<CheckOutPreviewViewModel>.Fail(404, "Không tìm thấy hồ sơ lưu trú.");
        }

        var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(luuTru.LuuTruId.Value, cancellationToken: cancellationToken);
        if (phieu is null || !phieu.PhieuTinhTienId.HasValue)
        {
            return Result<CheckOutPreviewViewModel>.Fail(404, "Không tìm thấy phiếu tính tiền của lượt lưu trú này.");
        }

        var phieuId = phieu.PhieuTinhTienId.Value;
        var giaPhuThuQuaGio = await _roomCharges.ResolveOvertimeRateAsync(luuTru.PhongId, cancellationToken: cancellationToken);
        var chiTiet = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(phieuId, cancellationToken: cancellationToken);
        var now = _businessDateProvider.GetLocalNow();

        if (luuTru.TrangThai == (int)TrangThaiLuuTruEnum.DangO)
        {
            var changed = await _roomCharges.SyncAsync(
                phieu,
                luuTru,
                chiTiet,
                currentUser,
                cancellationToken: cancellationToken,
                endOverride: now,
                giaPhuThuQuaGio: giaPhuThuQuaGio);

            if (changed > 0)
            {
                phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(phieuId, cancellationToken: cancellationToken) ?? phieu;
                chiTiet = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(phieuId, cancellationToken: cancellationToken);
            }
        }

        var duration = _roomCharges.BuildStayDurationSummary(luuTru, giaPhuThuQuaGio, now, chiTiet);
        var roomLines = chiTiet.Where(x => x.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.TienPhong).ToList();
        var tienPhong = roomLines.Sum(x => x.ThanhTien ?? ((x.SoLuong ?? 1m) * (x.DonGia ?? 0m)));
        var donGiaPhong = roomLines.LastOrDefault()?.DonGia ?? luuTru.DonGiaApDung ?? 0m;
        var tienDichVuKhac = phieu.TongChiPhi - tienPhong;
        var hoaDon = await _hoaDons.GetItemHoaDonTaiChinhAsync(phieuId, cancellationToken: cancellationToken);

        return Result<CheckOutPreviewViewModel>.Ok(new CheckOutPreviewViewModel(
            LuuTruId: luuTru.LuuTruId.Value,
            PhieuTinhTienId: phieuId,
            RoomLabel: RoomDisplayHelper.FormatRoom(luuTru.SoPhong, luuTru.Tang),
            TenKhachHang: luuTru.TenKhachHang ?? "---",
            HinhThucThueText: duration.HinhThucThueText,
            DonViText: duration.DonViText,
            GioNhanPhongText: luuTru.GioNhanPhong?.ToString("HH:mm dd/MM/yyyy") ?? "---",
            GioTraDuKienText: luuTru.GioTraDuKien?.ToString("HH:mm dd/MM/yyyy"),
            ThoiGianDaO: duration.ThoiGianDaO,
            SoLuongTinhTien: duration.SoLuongTinhTien,
            DonGiaPhong: donGiaPhong,
            TienPhongTamTinh: tienPhong,
            TienDichVuKhac: tienDichVuKhac,
            TongChiPhi: phieu.TongChiPhi,
            TongDaThu: phieu.TongDaThu,
            ConNo: phieu.ConNo,
            IsOvertime: duration.IsOvertime,
            QuaGioText: duration.QuaGioText,
            GiaPhuThuQuaGio: duration.GiaPhuThuQuaGio,
            GoiYPhuThuQuaGio: duration.GoiYPhuThuQuaGio,
            ApDungMienTangDonViViQuaGio: duration.ApDungMienTangDonViViQuaGio,
            CoXuatHoaDon: luuTru.CoXuatHoaDon || hoaDon is not null,
            TenDonVi: hoaDon?.TenDonVi,
            MaSoThue: hoaDon?.MaSoThue,
            DiaChi: hoaDon?.DiaChi,
            EmailNhan: hoaDon?.EmailNhan));
    }

    public async Task<Result> CheckOutAsync(
        string currentUser,
        CheckOutViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền trả phòng.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var luuTru = await _luuTrus.GetItemLuuTruAsync(model.LuuTruId, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null || luuTru.LuuTruId is null || luuTru.PhongId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy hồ sơ lưu trú.");
        }
        var luuTruId = luuTru.LuuTruId.Value;

        if (luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Hồ sơ lưu trú này đã trả phòng hoặc đã hủy.");
        }

        // Dùng thống nhất giờ khách sạn (tránh lệch timezone server) và không cho giờ trả < giờ nhận.
        var nowLocal = _businessDateProvider.GetLocalNow();
        if (luuTru.GioNhanPhong.HasValue && nowLocal < luuTru.GioNhanPhong.Value)
        {
            nowLocal = luuTru.GioNhanPhong.Value;
        }

        var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(luuTruId, tx.Transaction, tx.Connection, cancellationToken);
        if (phieu is null || phieu.PhieuTinhTienId is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phiếu tính tiền của lượt lưu trú này.");
        }
        var phieuId = phieu.PhieuTinhTienId.Value;

        // Chốt lại SL tiền phòng theo thời gian lưu trú thực tế tại thời điểm trả phòng.
        var giaPhuThuQuaGio = await _roomCharges.ResolveOvertimeRateAsync(luuTru.PhongId, tx.Transaction, tx.Connection, cancellationToken);
        var chiTietTruoc = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(phieuId, tx.Transaction, tx.Connection, cancellationToken);
        await _roomCharges.SyncAsync(
            phieu,
            luuTru,
            chiTietTruoc,
            currentUser,
            tx.Transaction,
            tx.Connection,
            cancellationToken,
            endOverride: nowLocal,
            giaPhuThuQuaGio: giaPhuThuQuaGio);

        phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(phieuId, tx.Transaction, tx.Connection, cancellationToken) ?? phieu;

        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);

        if (model.PhuThuQuaGio > 0)
        {
            var surchargeRes = await _phieuTinhTiens.CreateItemChiTietPhieuTinhTienAsync(
                new ChiTietPhieuTinhTien
                {
                    PhieuTinhTienId = phieuId,
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.PhuThuQuaGio,
                    DienGiai = "Phụ thu quá giờ trả phòng",
                    SoLuong = 1m,
                    DonGia = model.PhuThuQuaGio,
                    NgayNghiepVu = businessDate,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!surchargeRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(surchargeRes.Code, surchargeRes.Message ?? "Không thể ghi nhận phụ thu quá giờ.");
            }
        }

        if (model.ThuThemTien > 0)
        {
            var phieuTruocThu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(phieuId, tx.Transaction, tx.Connection, cancellationToken);
            var conNoTruocThu = Math.Max(0m, phieuTruocThu?.ConNo ?? 0m);
            if (model.ThuThemTien > conNoTruocThu)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(400, $"Số tiền thu thêm ({model.ThuThemTien:#,##0}đ) vượt quá công nợ hiện tại ({conNoTruocThu:#,##0}đ). Vui lòng hoàn tiền phần dư trên phiếu tính tiền trước.");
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
            else if (model.PhuongThucThanhToan == (int)PhuongThucThanhToanEnum.TienMat)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(400, "Thu tiền mặt khi trả phòng yêu cầu bạn phải mở Ca thu ngân trước.");
            }

            var payRes = await _phieuTinhTiens.CreateItemThanhToanAsync(
                new ThanhToan
                {
                    PhieuTinhTienId = phieuId,
                    CaThuNganId = openCaId,
                    LoaiGiaoDich = (int)LoaiGiaoDichEnum.ThuTien,
                    PhuongThuc = Enum.IsDefined(typeof(PhuongThucThanhToanEnum), model.PhuongThucThanhToan) ? model.PhuongThucThanhToan : 1,
                    SoTien = model.ThuThemTien,
                    GhiChu = "Thanh toán khi trả phòng",
                    NgayNghiepVu = businessDate,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!payRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(payRes.Code, payRes.Message ?? "Không thể ghi nhận thanh toán.");
            }
        }

        var refreshedPhieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(phieuId, tx.Transaction, tx.Connection, cancellationToken);
        if (refreshedPhieu is not null && refreshedPhieu.ConNo < 0m)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, $"Phiếu đang thu thừa {-refreshedPhieu.ConNo:#,##0}đ. Vui lòng thực hiện Hoàn tiền phần dư trước khi trả phòng.");
        }

        if (refreshedPhieu is not null && refreshedPhieu.ConNo > 0m)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, $"Phòng vẫn còn công nợ {refreshedPhieu.ConNo:#,##0}đ chưa thanh toán đủ. Vui lòng thu đủ tiền trước khi trả phòng.");
        }

        var isSettled = refreshedPhieu is not null && refreshedPhieu.ConNo <= 0m;

        await _phieuTinhTiens.UpdateItemPhieuTinhTienAsync(
            new PhieuTinhTien
            {
                PhieuTinhTienId = phieuId,
                TrangThai = isSettled ? (int)TrangThaiPhieuTinhTienEnum.DaQuyetToan : (int)TrangThaiPhieuTinhTienEnum.DangMo,
                GhiChu = model.GhiChu?.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (model.CoXuatHoaDon)
        {
            var payMethodText = model.ThuThemTien > 0
                ? EnumExtensions.GetPhuongThucDescription(Enum.IsDefined(typeof(PhuongThucThanhToanEnum), model.PhuongThucThanhToan) ? model.PhuongThucThanhToan : 1)
                : "TM/CK";
            var invRes = await _hoaDonService.UpsertInTransactionAsync(
                phieuId,
                model.TenDonVi,
                model.MaSoThue,
                model.DiaChi,
                model.EmailNhan,
                refreshedPhieu?.TongChiPhi ?? phieu.TongChiPhi,
                payMethodText,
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
                return Result.Fail(invRes.Code, invRes.Message ?? "Vui lòng nhập đầy đủ thông tin công ty để xuất hóa đơn.");
            }
        }

        var updLt = await _luuTrus.UpdateItemLuuTruAsync(
            new LuuTru
            {
                LuuTruId = luuTru.LuuTruId.Value,
                GioTraThucTe = nowLocal,
                CoXuatHoaDon = model.CoXuatHoaDon,
                TrangThai = (int)TrangThaiLuuTruEnum.DaTraPhong,
                GhiChu = model.GhiChu?.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!updLt.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return updLt;
        }

        var phong = await _phongs.GetItemPhongAsync(luuTru.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
        if (phong is not null)
        {
            var oldStatus = phong.TrangThaiPhong;
            phong.TrangThaiPhong = (int)TrangThaiPhongEnum.ChoDonPhong;
            phong.CurrentUser = currentUser;

            await _phongs.UpdateItemPhongAsync(phong, tx.Transaction, tx.Connection, cancellationToken);
            await _lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
                new LichSuTrangThaiPhong
                {
                    PhongId = phong.PhongId,
                    TuTrangThai = oldStatus,
                    DenTrangThai = (int)TrangThaiPhongEnum.ChoDonPhong,
                    HanhDongNguon = "TraPhong",
                    LuuTruId = luuTru.LuuTruId,
                    DatPhongId = luuTru.DatPhongId,
                    GhiChu = $"Trả phòng: {luuTru.TenKhachHang}",
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);
        }

        if (luuTru.DatPhongId.HasValue && luuTru.DatPhongId.Value != Guid.Empty)
        {
            var datPhongId = luuTru.DatPhongId.Value;
            var bookingDetails = await _datPhongs.GetListChiTietDatPhongAsync(
                datPhongId,
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);
            var activeStays = await _luuTrus.GetListLuuTruAsync(
                trangThai: (int)TrangThaiLuuTruEnum.DangO,
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);

            var conPhongDangO = activeStays.Any(s => s.DatPhongId == datPhongId && s.LuuTruId != luuTru.LuuTruId);
            var conPhongGiuCho = bookingDetails.Any(d => d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong);
            var conPhongChuaTra = conPhongDangO || conPhongGiuCho;

            await _datPhongs.UpdateItemDatPhongAsync(
                new DatPhong
                {
                    DatPhongId = datPhongId,
                    TrangThai = conPhongChuaTra
                        ? (int)TrangThaiDatPhongEnum.DaNhan
                        : (int)TrangThaiDatPhongEnum.HoanTat,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "LuuTru",
            luuTru.LuuTruId,
            "TraPhong",
            $"Trả phòng P.{luuTru.SoPhong} ({luuTru.TenKhachHang}). Phụ thu quá giờ: {model.PhuThuQuaGio:#,##0}đ, thu thêm: {model.ThuThemTien:#,##0}đ, xuất HĐ: {(model.CoXuatHoaDon ? "Có" : "Không")}.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result.Ok($"Đã trả phòng P.{luuTru.SoPhong} và chuyển sang Chờ dọn phòng.");
    }

    public async Task<Result<Guid>> ThemKhachOGhepAsync(
        string currentUser,
        ThemKhachOGhepViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Chỉ Admin hoặc Lễ tân mới được phép xếp thêm khách vào phòng.");
        }

        if ((model.KhachHangId is null || model.KhachHangId == Guid.Empty)
            && string.IsNullOrWhiteSpace(model.TenKhachMoi))
        {
            return Result<Guid>.Fail(400, "Vui lòng chọn khách hàng hoặc nhập tên khách mới.");
        }

        var frontBytesRes = await SharedFunctions.ReadImageBytesAsync(model.FileCccdMatTruoc, "CCCD mặt trước", cancellationToken);
        if (!frontBytesRes.Success)
        {
            return Result<Guid>.Fail(frontBytesRes.Code, frontBytesRes.Message ?? "Ảnh CCCD mặt trước không hợp lệ.");
        }

        var backBytesRes = await SharedFunctions.ReadImageBytesAsync(model.FileCccdMatSau, "CCCD mặt sau", cancellationToken);
        if (!backBytesRes.Success)
        {
            return Result<Guid>.Fail(backBytesRes.Code, backBytesRes.Message ?? "Ảnh CCCD mặt sau không hợp lệ.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var luuTru = await _luuTrus.GetItemLuuTruAsync(model.LuuTruId, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy hồ sơ lưu trú.");
        }

        if (luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(400, "Phòng đã trả, không thể thêm khách vào phòng.");
        }

        if (luuTru.PhongId.HasValue)
        {
            var phong = await _phongs.GetItemPhongAsync(luuTru.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
            var loaiPhong = phong?.LoaiPhongId is not null
                ? await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken)
                : null;
            var maxGuests = loaiPhong?.SoKhachToiDa is > 0 ? loaiPhong.SoKhachToiDa.Value : 2;
            var existingGuests = await _luuTrus.GetListLuuTruKhachAsync(model.LuuTruId, tx.Transaction, tx.Connection, cancellationToken);
            if (existingGuests.Count >= maxGuests && !model.XacNhanVuotSucChua)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(
                    400,
                    $"Phòng P.{phong?.SoPhong} ({loaiPhong?.TenLoaiPhong}) chỉ cho phép tối đa {maxGuests} khách (hiện đã có {existingGuests.Count} khách).",
                    ["OVER_CAPACITY"]);
            }
        }

        var khachHangId = model.KhachHangId ?? Guid.Empty;
        var khachTen = model.TenKhachMoi?.Trim() ?? string.Empty;

        if (khachHangId == Guid.Empty)
        {
            var newKh = await _khachHangs.CreateItemKhachHangAsync(
                new KhachHang
                {
                    HoTen = khachTen,
                    NgaySinh = ResolveNgaySinh(model.NgaySinhMoi, model.NamSinhMoi),
                    SoDienThoai = model.SoDienThoaiMoi?.Trim(),
                    SoGiayTo = model.SoGiayToMoi?.Trim(),
                    GioiTinh = ResolveGioiTinh(model.GioiTinhMoi),
                    CccdMatTruoc = frontBytesRes.Data,
                    CccdMatSau = backBytesRes.Data,
                    TrangThai = 1,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!newKh.Success || newKh.Data == Guid.Empty)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(newKh.Code, newKh.Message ?? "Không thể tạo nhanh khách hàng.");
            }
            khachHangId = newKh.Data;
        }
        else
        {
            var existingKh = await _khachHangs.GetItemKhachHangAsync(khachHangId, tx.Transaction, tx.Connection, cancellationToken);
            if (existingKh is null)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(404, "Không tìm thấy khách hàng được chọn.");
            }
            khachTen = existingKh.HoTen ?? string.Empty;
        }

        var addRes = await _luuTrus.CreateItemLuuTruKhachAsync(
            new LuuTruKhach
            {
                LuuTruId = model.LuuTruId,
                KhachHangId = khachHangId,
                LaKhachChinh = false,
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!addRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return addRes;
        }

        var currentGuests = await _luuTrus.GetListLuuTruKhachAsync(model.LuuTruId, tx.Transaction, tx.Connection, cancellationToken);
        await _luuTrus.UpdateItemLuuTruAsync(
            new LuuTru
            {
                LuuTruId = model.LuuTruId,
                SoNguoiO = Math.Max(luuTru.SoNguoiO ?? 1, currentGuests.Count),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        await _nhatKy.GhiAsync(
            currentUser,
            "LuuTruKhach",
            addRes.Data,
            "ThemKhachLuuTru",
            $"Xếp thêm khách {khachTen} vào phòng P.{luuTru.SoPhong}.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result<Guid>.Ok(addRes.Data, $"Đã xếp khách {khachTen} vào phòng P.{luuTru.SoPhong}.");
    }

    public async Task<Result> XoaKhachOGhepAsync(
        string currentUser,
        Guid luuTruKhachId,
        Guid luuTruId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền gỡ khách khỏi phòng.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var luuTru = await _luuTrus.GetItemLuuTruAsync(luuTruId, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy hồ sơ lưu trú.");
        }

        var delRes = await _luuTrus.DeleteItemLuuTruKhachAsync(luuTruKhachId, tx.Transaction, tx.Connection, cancellationToken);
        if (!delRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return delRes;
        }

        var currentGuests = await _luuTrus.GetListLuuTruKhachAsync(luuTruId, tx.Transaction, tx.Connection, cancellationToken);
        await _luuTrus.UpdateItemLuuTruAsync(
            new LuuTru
            {
                LuuTruId = luuTruId,
                SoNguoiO = Math.Max(1, currentGuests.Count),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        await _nhatKy.GhiAsync(
            currentUser,
            "LuuTruKhach",
            luuTruKhachId,
            "XoaKhachLuuTru",
            $"Gỡ 1 khách ở cùng khỏi phòng P.{luuTru.SoPhong}.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return delRes;
    }

    public async Task<Result> DoiNguoiDaiDienAsync(
        string currentUser,
        DoiNguoiDaiDienViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model is null)
        {
            return Result.Fail(400, "Dữ liệu đổi người đại diện không hợp lệ.");
        }

        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Chỉ Admin hoặc Lễ tân mới được đổi người đại diện phòng.");
        }

        if ((model.KhachHangId is null || model.KhachHangId == Guid.Empty)
            && string.IsNullOrWhiteSpace(model.TenKhachMoi))
        {
            return Result.Fail(400, "Vui lòng chọn khách hàng hoặc nhập tên khách mới.");
        }

        var frontBytesRes = await SharedFunctions.ReadImageBytesAsync(model.FileCccdMatTruoc, "CCCD mặt trước", cancellationToken);
        if (!frontBytesRes.Success)
        {
            return Result.Fail(frontBytesRes.Code, frontBytesRes.Message ?? "Ảnh CCCD mặt trước không hợp lệ.");
        }

        var backBytesRes = await SharedFunctions.ReadImageBytesAsync(model.FileCccdMatSau, "CCCD mặt sau", cancellationToken);
        if (!backBytesRes.Success)
        {
            return Result.Fail(backBytesRes.Code, backBytesRes.Message ?? "Ảnh CCCD mặt sau không hợp lệ.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var luuTru = await _luuTrus.GetItemLuuTruAsync(model.LuuTruId, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy hồ sơ lưu trú.");
        }

        if (luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Phòng đã trả, không thể đổi người đại diện.");
        }

        var guests = await _luuTrus.GetListLuuTruKhachAsync(model.LuuTruId, tx.Transaction, tx.Connection, cancellationToken);
        if (guests.Count == 0)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Phòng chưa có khách nào để đổi người đại diện.");
        }

        var khachHangId = model.KhachHangId ?? Guid.Empty;
        string khachTen;

        if (khachHangId == Guid.Empty)
        {
            var newKh = await _khachHangs.CreateItemKhachHangAsync(
                new KhachHang
                {
                    HoTen = model.TenKhachMoi?.Trim(),
                    NgaySinh = ResolveNgaySinh(model.NgaySinhMoi, model.NamSinhMoi),
                    SoDienThoai = model.SoDienThoaiMoi?.Trim(),
                    SoGiayTo = model.SoGiayToMoi?.Trim(),
                    GioiTinh = ResolveGioiTinh(model.GioiTinhMoi),
                    CccdMatTruoc = frontBytesRes.Data,
                    CccdMatSau = backBytesRes.Data,
                    TrangThai = 1,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!newKh.Success || newKh.Data == Guid.Empty)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(newKh.Code, newKh.Message ?? "Không thể tạo khách hàng mới.");
            }

            khachHangId = newKh.Data;
            khachTen = model.TenKhachMoi?.Trim() ?? string.Empty;
        }
        else
        {
            var existingKh = await _khachHangs.GetItemKhachHangAsync(khachHangId, tx.Transaction, tx.Connection, cancellationToken);
            if (existingKh is null)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(404, "Không tìm thấy khách hàng được chọn.");
            }

            khachTen = existingKh.HoTen ?? string.Empty;
        }

        var daCoTrongPhong = guests.Any(g => g.KhachHangId == khachHangId);
        if (!daCoTrongPhong)
        {
            if (luuTru.PhongId.HasValue)
            {
                var phong = await _phongs.GetItemPhongAsync(luuTru.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
                var loaiPhong = phong?.LoaiPhongId is not null
                    ? await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken)
                    : null;
                var maxGuests = loaiPhong?.SoKhachToiDa is > 0 ? loaiPhong.SoKhachToiDa.Value : 2;
                if (guests.Count >= maxGuests && !model.XacNhanVuotSucChua)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result.Fail(
                        400,
                        $"Phòng P.{phong?.SoPhong} ({loaiPhong?.TenLoaiPhong}) chỉ cho phép tối đa {maxGuests} khách (hiện đã có {guests.Count} khách).",
                        ["OVER_CAPACITY"]);
                }
            }

            var addRes = await _luuTrus.CreateItemLuuTruKhachAsync(
                new LuuTruKhach
                {
                    LuuTruId = model.LuuTruId,
                    KhachHangId = khachHangId,
                    LaKhachChinh = false,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!addRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result.Fail(addRes.Code, addRes.Message ?? "Không thể thêm khách vào phòng.");
            }
        }

        var doiDaiDienRes = await _luuTrus.UpdateItemLuuTruDaiDienAsync(
            new LuuTru
            {
                LuuTruId = model.LuuTruId,
                KhachHangId = khachHangId,
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!doiDaiDienRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return doiDaiDienRes;
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "LuuTruKhach",
            model.LuuTruId,
            "DoiNguoiDaiDien",
            $"Đổi người đại diện phòng P.{luuTru.SoPhong} sang {khachTen}.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result.Ok($"Đã đổi người đại diện phòng P.{luuTru.SoPhong} sang {khachTen}.");
    }

    private static DateTime? ResolveNgaySinh(DateTime? ngaySinh, int? namSinh)
    {
        if (ngaySinh.HasValue)
        {
            return ngaySinh.Value.Date;
        }

        if (namSinh is >= 1900 and <= 2100)
        {
            return new DateTime(namSinh.Value, 1, 1);
        }

        return null;
    }

    private static int? ResolveGioiTinh(int? gioiTinh)
        => gioiTinh is 0 or 1 or 2 ? gioiTinh : null;
}
