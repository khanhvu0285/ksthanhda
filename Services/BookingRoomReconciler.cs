using System.Data;
using System.Data.Common;
using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.DatPhongs;
using Microsoft.Data.SqlClient;

namespace Hotel.Services;

/// <summary>
/// Xử lý tính quỹ phòng trống theo ngày/giờ, cảnh báo trùng lịch, đối soát phòng khi nhận phòng
/// và khóa đồng bộ theo PhongId bằng sp_getapplock trong transaction.
/// </summary>
internal static class BookingRoomReconciler
{
    private const int DefaultCheckoutHour = 12;
    private const int MaxWindowDays = 60;

    public sealed record ReconcileResult(
        IReadOnlyDictionary<Guid, ChiTietDatPhong> SelectedHeldDetails,
        int CheckedInCount,
        IReadOnlyList<string> AddedRooms,
        IReadOnlyList<string> ReleasedRooms);

    private sealed record StayInterval(
        Guid PhongId,
        DateTime Start,
        DateTime End,
        LuuTru Stay,
        bool IsUnknownCheckout);

    private sealed record TimeSlice(
        DateTime Start,
        DateTime End,
        DateTime Date,
        string Label);

    /// <summary>
    /// Khóa từng PhongId theo thứ tự tăng dần bằng sp_getapplock trong phạm vi transaction
    /// để chống đặt/nhận trùng phòng đồng thời và tránh deadlock.
    /// </summary>
    public static async Task<Result> AcquireRoomLocksAsync(
        IEnumerable<Guid> phongIds,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken = default)
    {
        var orderedIds = phongIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .OrderBy(id => id)
            .ToList();

        if (orderedIds.Count == 0 || connection is not SqlConnection sqlConn || transaction is not SqlTransaction sqlTx)
        {
            return Result.Ok();
        }

        foreach (var pid in orderedIds)
        {
            var resource = $"hotel:phong:{pid:N}";
            var acquired = false;
            for (var attempt = 0; attempt < 2 && !acquired; attempt++)
            {
                await using var cmd = new SqlCommand(
                    "DECLARE @rc INT; EXEC @rc = sp_getapplock @Resource = @Res, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 3000; SELECT @rc;",
                    sqlConn,
                    sqlTx);
                cmd.Parameters.Add("@Res", SqlDbType.NVarChar, 255).Value = resource;
                var raw = await cmd.ExecuteScalarAsync(cancellationToken);
                var rc = raw is int i ? i : Convert.ToInt32(raw);
                if (rc >= 0)
                {
                    acquired = true;
                }
            }

            if (!acquired)
            {
                return Result.Fail(409, "Phòng đang được quầy lễ tân khác thao tác cùng lúc. Vui lòng thử lại sau vài giây.");
            }
        }

        return Result.Ok();
    }

    public static DateTime ComputeSuggestedCheckout(
        DateTime start,
        int hinhThucThue,
        int businessDayStartHour = 6)
    {
        return hinhThucThue switch
        {
            (int)HinhThucThueEnum.TheoGio => start.AddHours(2),
            (int)HinhThucThueEnum.QuaDem => start.Hour >= businessDayStartHour
                ? start.Date.AddDays(1).AddHours(DefaultCheckoutHour)
                : start.Date.AddHours(DefaultCheckoutHour),
            _ => start.AddDays(1)
        };
    }

    public static async Task<WindowQuotaSummaryViewModel> GetWindowQuotaAsync(
        DateTime windowStart,
        DateTime windowEnd,
        int hinhThucThue,
        Guid? excludeDatPhongId,
        DateTime hotelNow,
        IDatPhongRepository datPhongs,
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        ILuuTruRepository luuTrus,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (windowEnd <= windowStart)
        {
            windowEnd = windowStart.AddHours(hinhThucThue == (int)HinhThucThueEnum.TheoGio ? 2 : 24);
        }

        var rooms = await phongs.GetListPhongAsync(transaction: transaction, connection: connection, cancellationToken: cancellationToken);
        var operationalRooms = rooms
            .Where(p => p.PhongId.HasValue
                        && p.TrangThaiPhong is not ((int)TrangThaiPhongEnum.DangBaoTri or (int)TrangThaiPhongEnum.NgungSuDung))
            .ToList();
        var operationalIdSet = operationalRooms.Select(r => r.PhongId!.Value).ToHashSet();

        var loaiList = await loaiPhongs.GetListLoaiPhongAsync(transaction: transaction, connection: connection, cancellationToken: cancellationToken);
        var loaiMap = loaiList
            .Where(l => l.LoaiPhongId.HasValue)
            .ToDictionary(l => l.LoaiPhongId!.Value);

        var bookings = (await datPhongs.GetListDatPhongAsync(transaction: transaction, connection: connection, cancellationToken: cancellationToken))
            .Where(b => b.DatPhongId.HasValue
                        && b.TrangThai is (int)TrangThaiDatPhongEnum.ChoNhan or (int)TrangThaiDatPhongEnum.DaNhan)
            .ToList();

        var allDetails = await datPhongs.GetListChiTietDatPhongAsync(transaction: transaction, connection: connection, cancellationToken: cancellationToken);
        var activeDetailsByDp = allDetails
            .Where(d => d.DatPhongId.HasValue
                        && d.TrangThai is (int)TrangThaiChiTietDatPhongEnum.GiuPhong or (int)TrangThaiChiTietDatPhongEnum.DaCheckIn)
            .GroupBy(d => d.DatPhongId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var activeStays = await luuTrus.GetListLuuTruAsync(
            trangThai: (int)TrangThaiLuuTruEnum.DangO,
            transaction: transaction,
            connection: connection,
            cancellationToken: cancellationToken);

        var hasUnknownCheckoutStays = activeStays.Any(s => !s.GioTraDuKien.HasValue);
        var stayIntervals = BuildStayIntervals(activeStays, hotelNow);
        var (isHourly, slices) = BuildTimeSlices(windowStart, windowEnd, hinhThucThue);

        var heldByExcludedIds = GetHeldRoomIdsForBooking(excludeDatPhongId, activeDetailsByDp);
        var (dayBreakdowns, overallHoldingMap, specificUnavailableIds, specificConflictReasons) = EvaluateTimeSlices(
            slices,
            operationalRooms.Count,
            operationalIdSet,
            stayIntervals,
            bookings,
            activeDetailsByDp,
            excludeDatPhongId);

        // Lấy ngày có lượng phòng trống thấp nhất làm mốc khả dụng chung của khung giờ
        var worstSlice = dayBreakdowns
            .OrderBy(d => d.AvailableSlots)
            .ThenByDescending(d => d.EstimateHeldCount)
            .First();

        var orderedAvailable = BuildAvailableRooms(
            operationalRooms,
            loaiMap,
            specificUnavailableIds,
            specificConflictReasons,
            heldByExcludedIds,
            windowStart <= hotelNow.AddHours(2));

        return new WindowQuotaSummaryViewModel
        {
            TotalOperationalRooms = operationalRooms.Count,
            OccupiedOrSpecificBookedCount = worstSlice.OccupiedCount,
            UnassignedHeldSlots = worstSlice.EstimateHeldCount,
            RemainingAvailableSlots = worstSlice.AvailableSlots,
            IsHourlyWindow = isHourly,
            HasUnknownCheckoutStays = hasUnknownCheckoutStays,
            DayBreakdowns = dayBreakdowns,
            SpecificUnavailableRoomIds = specificUnavailableIds.ToList(),
            SpecificConflictReasons = specificConflictReasons,
            SpecificAvailableRooms = orderedAvailable,
            HoldingBookings = overallHoldingMap.Values
                .OrderBy(h => h.NgayNhanDuKien)
                .ThenByDescending(h => h.SoPhongGiu)
                .ToList()
        };
    }

    public static string FormatPhoneNote(string? phone)
        => string.IsNullOrWhiteSpace(phone) ? "chưa có SĐT - cập nhật trước khi gọi" : $"SĐT: {phone.Trim()}";

    public static string FormatHoldingBookingsSummary(WindowQuotaSummaryViewModel quota)
    {
        if (quota.HoldingBookings.Count == 0)
        {
            return "Hiện các phòng khác đã có khách đang ở hoặc đã có lịch đặt trong khung thời gian này";
        }

        var items = quota.HoldingBookings.Take(3).Select(h =>
            $"{h.MaDatPhong} - {h.TenKhachHang} ({FormatPhoneNote(h.SoDienThoai)}, {h.SoPhongGiu} phòng{(h.LaDatUocChung ? " giữ chỗ" : " đã xếp phòng")}, {h.NgayNhanDuKien:HH:mm dd/MM}–{h.NgayTraDuKien:HH:mm dd/MM})");
        var extra = quota.HoldingBookings.Count > 3 ? $" và {quota.HoldingBookings.Count - 3} phiếu khác" : string.Empty;
        return $"{string.Join("; ", items)}{extra}";
    }

    public static string FormatConflictReason(WindowQuotaSummaryViewModel quota)
    {
        if (quota.HoldingBookings.Count == 0)
        {
            return "Hiện các phòng khác đã có khách đang ở hoặc đã có lịch đặt trong khung thời gian này.";
        }

        return $"Đang trùng lịch với: {FormatHoldingBookingsSummary(quota)}.";
    }

    public static string BuildImpactWarning(WindowQuotaSummaryViewModel quota, int requestedRooms)
    {
        if (requestedRooms <= 0 || requestedRooms <= quota.RemainingAvailableSlots)
        {
            return string.Empty;
        }

        var deficitDays = quota.DayBreakdowns
            .Where(d => requestedRooms > d.AvailableSlots)
            .Select(d => $"{d.Label}: thiếu {requestedRooms - d.AvailableSlots} phòng (còn {d.AvailableSlots}/{quota.TotalOperationalRooms})")
            .ToList();

        var okDays = quota.DayBreakdowns
            .Where(d => requestedRooms <= d.AvailableSlots)
            .Select(d => $"{d.Label}: đủ")
            .ToList();

        var breakdown = string.Join("; ", deficitDays.Concat(okDays.Take(2)));
        return $"Nếu đặt thêm {requestedRooms} phòng này — {breakdown}. {FormatConflictReason(quota)}";
    }

    public static async Task<Result<ReconcileResult>> ReconcileForCheckInAsync(
        DatPhong dp,
        IReadOnlyList<Guid> targetPhongIds,
        int? soKhachThucTe,
        bool finalizeEstimate,
        bool lockNewRoomsWithin24h,
        DateTime hotelNow,
        string currentUser,
        IDatPhongRepository datPhongs,
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        ILuuTruRepository luuTrus,
        ILichSuTrangThaiPhongRepository lichSuPhongs,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken = default)
    {
        if (!dp.DatPhongId.HasValue || dp.DatPhongId.Value == Guid.Empty)
        {
            return Result<ReconcileResult>.Fail(400, "Phiếu đặt phòng không hợp lệ.");
        }

        var details = await datPhongs.GetListChiTietDatPhongAsync(
            dp.DatPhongId.Value,
            transaction: transaction,
            connection: connection,
            cancellationToken: cancellationToken);

        var checkedInRoomIds = details
            .Where(d => d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.DaCheckIn && d.PhongId.HasValue)
            .Select(d => d.PhongId!.Value)
            .ToHashSet();

        var selectedIds = targetPhongIds
            .Where(id => id != Guid.Empty && !checkedInRoomIds.Contains(id))
            .Distinct()
            .ToList();

        if (checkedInRoomIds.Count + selectedIds.Count == 0)
        {
            return Result<ReconcileResult>.Fail(400, "Vui lòng chọn ít nhất 1 phòng để thực hiện.");
        }

        var lockRes = await AcquireRoomLocksAsync(selectedIds, transaction, connection, cancellationToken);
        if (!lockRes.Success)
        {
            return Result<ReconcileResult>.Fail(lockRes.Code, lockRes.Message ?? "Không thể khóa phòng để xử lý đồng thời.");
        }

        var startWindow = dp.GioHenMoi ?? dp.NgayNhanDuKien ?? hotelNow;
        var endWindow = dp.NgayTraDuKien ?? startWindow.AddDays(1);

        var heldByRoomId = details
            .Where(d => d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong && d.PhongId.HasValue && d.ChiTietDatPhongId.HasValue)
            .GroupBy(d => d.PhongId!.Value)
            .ToDictionary(g => g.Key, g => g.First());

        var resultDetails = new Dictionary<Guid, ChiTietDatPhong>();
        var releasedRooms = new List<string>();
        var addedRooms = new List<string>();

        var allBookings = (await datPhongs.GetListDatPhongAsync(transaction: transaction, connection: connection, cancellationToken: cancellationToken))
            .Where(b => b.DatPhongId.HasValue && b.TrangThai is (int)TrangThaiDatPhongEnum.ChoNhan or (int)TrangThaiDatPhongEnum.DaNhan)
            .ToDictionary(b => b.DatPhongId!.Value);

        var allDetails = await datPhongs.GetListChiTietDatPhongAsync(transaction: transaction, connection: connection, cancellationToken: cancellationToken);
        var activeStays = await luuTrus.GetListLuuTruAsync(trangThai: (int)TrangThaiLuuTruEnum.DangO, transaction: transaction, connection: connection, cancellationToken: cancellationToken);

        var releaseRes = await ReleaseUnselectedHeldRoomsAsync(
            dp,
            heldByRoomId,
            selectedIds.ToHashSet(),
            allDetails,
            allBookings,
            hotelNow,
            currentUser,
            resultDetails,
            releasedRooms,
            datPhongs,
            phongs,
            lichSuPhongs,
            transaction,
            connection,
            cancellationToken);

        if (!releaseRes.Success)
        {
            return Result<ReconcileResult>.Fail(releaseRes.Code, releaseRes.Message ?? "Không thể giải phóng phòng bị bỏ chọn.");
        }

        var addRes = await AddSelectedRoomsAsync(
            dp,
            selectedIds,
            startWindow,
            endWindow,
            lockNewRoomsWithin24h,
            hotelNow,
            currentUser,
            allDetails,
            allBookings,
            activeStays,
            resultDetails,
            addedRooms,
            datPhongs,
            phongs,
            loaiPhongs,
            lichSuPhongs,
            transaction,
            connection,
            cancellationToken);

        if (!addRes.Success)
        {
            return Result<ReconcileResult>.Fail(addRes.Code, addRes.Message ?? "Không thể thêm phòng vào phiếu đặt.");
        }

        // Giữ nguyên SoPhongDuKien gốc; khi chốt nhận phòng chỉ ghi SoPhongThucTe và đánh dấu UocChungDaChot = true
        if (finalizeEstimate)
        {
            var updDp = await datPhongs.UpdateItemDatPhongAsync(
                new DatPhong
                {
                    DatPhongId = dp.DatPhongId.Value,
                    SoPhongThucTe = checkedInRoomIds.Count + selectedIds.Count,
                    SoKhachThucTe = soKhachThucTe,
                    UocChungDaChot = true,
                    CurrentUser = currentUser
                },
                transaction,
                connection,
                cancellationToken);

            if (!updDp.Success)
            {
                return Result<ReconcileResult>.Fail(updDp.Code, updDp.Message ?? "Không thể chốt số phòng thực tế cho phiếu.");
            }
        }

        return Result<ReconcileResult>.Ok(
            new ReconcileResult(resultDetails, checkedInRoomIds.Count, addedRooms, releasedRooms));
    }

    private static List<StayInterval> BuildStayIntervals(IReadOnlyList<LuuTru> activeStays, DateTime hotelNow)
    {
        var intervals = new List<StayInterval>(activeStays.Count);
        foreach (var stay in activeStays)
        {
            if (!stay.PhongId.HasValue) continue;
            var sStart = stay.GioNhanPhong ?? hotelNow;
            var sEnd = stay.GioTraDuKien ?? sStart.AddDays(1);
            // Phòng đã quá giờ trả dự kiến coi như còn bận tối thiểu thêm 2 giờ kể từ hiện tại
            if (sEnd < hotelNow) sEnd = hotelNow.AddHours(2);
            intervals.Add(new StayInterval(stay.PhongId.Value, sStart, sEnd, stay, !stay.GioTraDuKien.HasValue));
        }

        return intervals;
    }

    private static (bool IsHourly, List<TimeSlice> Slices) BuildTimeSlices(
        DateTime windowStart,
        DateTime windowEnd,
        int hinhThucThue)
    {
        // Thuê theo giờ: tính theo đúng khung giờ; Thuê theo ngày / qua đêm: tách theo từng ngày để không cộng dồn sai
        var isHourly = hinhThucThue == (int)HinhThucThueEnum.TheoGio
            || (windowStart.Date == windowEnd.Date && (windowEnd - windowStart).TotalHours < 20);

        var slices = new List<TimeSlice>();
        if (isHourly)
        {
            slices.Add(new TimeSlice(windowStart, windowEnd, windowStart.Date, $"{windowStart:HH:mm}–{windowEnd:HH:mm dd/MM}"));
            return (true, slices);
        }

        var curDate = windowStart.Date;
        var lastDate = windowEnd.TimeOfDay == TimeSpan.Zero ? windowEnd.Date.AddDays(-1) : windowEnd.Date;
        if (lastDate < curDate) lastDate = curDate;

        var maxDate = curDate.AddDays(MaxWindowDays - 1);
        if (lastDate > maxDate) lastDate = maxDate;

        for (var d = curDate; d <= lastDate; d = d.AddDays(1))
        {
            var sStart = d == curDate ? windowStart : d;
            var nextDay = d.AddDays(1);
            var sEnd = nextDay < windowEnd ? nextDay : windowEnd;
            if (sEnd <= sStart) continue;
            slices.Add(new TimeSlice(sStart, sEnd, d, d.ToString("dd/MM/yyyy")));
        }

        if (slices.Count == 0)
        {
            slices.Add(new TimeSlice(windowStart, windowEnd, windowStart.Date, windowStart.ToString("dd/MM/yyyy")));
        }

        return (false, slices);
    }

    private static HashSet<Guid> GetHeldRoomIdsForBooking(
        Guid? excludeDatPhongId,
        Dictionary<Guid, List<ChiTietDatPhong>> activeDetailsByDp)
    {
        var ids = new HashSet<Guid>();
        if (excludeDatPhongId.HasValue && activeDetailsByDp.TryGetValue(excludeDatPhongId.Value, out var exDetails))
        {
            foreach (var d in exDetails.Where(x => x.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong && x.PhongId.HasValue))
            {
                ids.Add(d.PhongId!.Value);
            }
        }

        return ids;
    }

    private static (
        List<WindowDayQuotaItem> DayBreakdowns,
        Dictionary<Guid, WindowBookingConflictItem> OverallHoldingMap,
        HashSet<Guid> SpecificUnavailableIds,
        Dictionary<Guid, string> SpecificConflictReasons) EvaluateTimeSlices(
        List<TimeSlice> slices,
        int totalOperationalRooms,
        HashSet<Guid> operationalIdSet,
        List<StayInterval> stayIntervals,
        List<DatPhong> bookings,
        Dictionary<Guid, List<ChiTietDatPhong>> activeDetailsByDp,
        Guid? excludeDatPhongId)
    {
        var dayBreakdowns = new List<WindowDayQuotaItem>(slices.Count);
        var overallHoldingMap = new Dictionary<Guid, WindowBookingConflictItem>();
        var specificUnavailableIds = new HashSet<Guid>();
        var specificConflictReasons = new Dictionary<Guid, string>();

        foreach (var slice in slices)
        {
            var sliceOccupiedIds = new HashSet<Guid>();
            var sliceEstimateHeld = 0;
            var sliceHoldings = new List<WindowBookingConflictItem>();

            foreach (var si in stayIntervals)
            {
                if (!operationalIdSet.Contains(si.PhongId)) continue;
                if (slice.Start < si.End && slice.End > si.Start)
                {
                    sliceOccupiedIds.Add(si.PhongId);
                    specificUnavailableIds.Add(si.PhongId);
                    if (!specificConflictReasons.ContainsKey(si.PhongId))
                    {
                        var endTxt = si.IsUnknownCheckout
                            ? "chưa rõ giờ trả"
                            : $"dự kiến trả {si.Stay.GioTraDuKien:HH:mm dd/MM}";
                        specificConflictReasons[si.PhongId] = $"Đang có khách ({si.Stay.TenKhachHang}, {endTxt})";
                    }
                }
            }

            foreach (var dp in bookings)
            {
                var dpId = dp.DatPhongId!.Value;
                if (excludeDatPhongId.HasValue && dpId == excludeDatPhongId.Value) continue;
                if (!dp.NgayNhanDuKien.HasValue || !dp.NgayTraDuKien.HasValue) continue;

                var dpStart = dp.GioHenMoi ?? dp.NgayNhanDuKien.Value;
                var dpEnd = dp.NgayTraDuKien.Value;
                if (slice.Start >= dpEnd || slice.End <= dpStart) continue;

                activeDetailsByDp.TryGetValue(dpId, out var dpDetails);
                dpDetails ??= [];

                var heldSpecificCount = 0;
                foreach (var d in dpDetails.Where(x => x.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong && x.PhongId.HasValue))
                {
                    var pid = d.PhongId!.Value;
                    if (operationalIdSet.Contains(pid))
                    {
                        sliceOccupiedIds.Add(pid);
                        specificUnavailableIds.Add(pid);
                        if (!specificConflictReasons.ContainsKey(pid))
                        {
                            var phoneTxt = FormatPhoneNote(dp.SoDienThoai);
                            specificConflictReasons[pid] = $"Đã có khách đặt ({dp.MaDatPhong} - {dp.TenKhachHang}, {phoneTxt}, {dpStart:HH:mm dd/MM}–{dpEnd:HH:mm dd/MM})";
                        }
                    }

                    heldSpecificCount++;
                }

                // Suất giữ chỗ chưa xếp phòng chỉ còn hiệu lực khi chưa chốt nhận phòng
                var isOpenHold = (dp.LaDatUocChung == true || dpDetails.Count == 0) && dp.UocChungDaChot != true;
                var unassignedSlots = isOpenHold
                    ? Math.Max(0, (dp.SoPhongDuKien ?? 0) - dpDetails.Count)
                    : 0;
                sliceEstimateHeld += unassignedSlots;

                var heldForDisplay = heldSpecificCount + unassignedSlots;
                if (heldForDisplay > 0)
                {
                    var item = new WindowBookingConflictItem
                    {
                        DatPhongId = dpId,
                        MaDatPhong = dp.MaDatPhong ?? string.Empty,
                        TenKhachHang = dp.TenKhachHang ?? "Khách đặt phòng",
                        SoDienThoai = dp.SoDienThoai,
                        NgayNhanDuKien = dpStart,
                        NgayTraDuKien = dpEnd,
                        SoPhongGiu = heldForDisplay,
                        LaDatUocChung = isOpenHold && unassignedSlots > 0
                    };
                    sliceHoldings.Add(item);
                    overallHoldingMap.TryAdd(dpId, item);
                }
            }

            var sliceAvail = Math.Max(0, totalOperationalRooms - sliceOccupiedIds.Count - sliceEstimateHeld);
            dayBreakdowns.Add(new WindowDayQuotaItem
            {
                Date = slice.Date,
                Label = slice.Label,
                OccupiedCount = sliceOccupiedIds.Count,
                EstimateHeldCount = sliceEstimateHeld,
                AvailableSlots = sliceAvail,
                HoldingBookings = sliceHoldings
                    .OrderBy(h => h.NgayNhanDuKien)
                    .ThenByDescending(h => h.SoPhongGiu)
                    .ToList()
            });
        }

        return (dayBreakdowns, overallHoldingMap, specificUnavailableIds, specificConflictReasons);
    }

    private static List<DatPhongRoomOption> BuildAvailableRooms(
        List<Phong> operationalRooms,
        Dictionary<Guid, LoaiPhong> loaiMap,
        HashSet<Guid> specificUnavailableIds,
        Dictionary<Guid, string> specificConflictReasons,
        HashSet<Guid> heldByExcludedIds,
        bool isNearCheckIn)
    {
        var specificAvailable = new List<DatPhongRoomOption>();

        foreach (var p in operationalRooms)
        {
            var pid = p.PhongId!.Value;
            if (specificUnavailableIds.Contains(pid)) continue;

            if (!heldByExcludedIds.Contains(pid) && isNearCheckIn)
            {
                if (p.TrangThaiPhong is not ((int)TrangThaiPhongEnum.PhongTrong or (int)TrangThaiPhongEnum.SanSangDonKhach))
                {
                    specificUnavailableIds.Add(pid);
                    specificConflictReasons[pid] = EnumExtensions.GetTrangThaiPhongDescription(p.TrangThaiPhong);
                    continue;
                }
            }

            loaiMap.TryGetValue(p.LoaiPhongId ?? Guid.Empty, out var lp);
            specificAvailable.Add(new DatPhongRoomOption
            {
                PhongId = pid,
                SoPhong = p.SoPhong ?? string.Empty,
                Tang = p.Tang ?? 0,
                TenLoaiPhong = lp?.TenLoaiPhong ?? p.TenLoaiPhong ?? "Phòng tiêu chuẩn",
                TrangThaiPhong = p.TrangThaiPhong ?? (int)TrangThaiPhongEnum.PhongTrong,
                TrangThaiText = EnumExtensions.GetTrangThaiPhongDescription(p.TrangThaiPhong),
                SoKhachToiDa = lp?.SoKhachToiDa is > 0 ? lp.SoKhachToiDa.Value : 2,
                GiaGio = lp?.GiaGio ?? 0m,
                GiaQuaDem = lp?.GiaQuaDem ?? 0m,
                GiaNgay = lp?.GiaNgay ?? 0m
            });
        }

        return specificAvailable
            .OrderBy(r => r.TrangThaiPhong switch
            {
                (int)TrangThaiPhongEnum.SanSangDonKhach => 0,
                (int)TrangThaiPhongEnum.PhongTrong => 1,
                _ => 2
            })
            .ThenBy(r => r.Tang)
            .ThenBy(r => r.SoPhong)
            .ToList();
    }

    private static async Task<Result> ReleaseUnselectedHeldRoomsAsync(
        DatPhong dp,
        Dictionary<Guid, ChiTietDatPhong> heldByRoomId,
        HashSet<Guid> selectedSet,
        IReadOnlyList<ChiTietDatPhong> allDetails,
        Dictionary<Guid, DatPhong> allBookings,
        DateTime hotelNow,
        string currentUser,
        Dictionary<Guid, ChiTietDatPhong> resultDetails,
        List<string> releasedRooms,
        IDatPhongRepository datPhongs,
        IPhongRepository phongs,
        ILichSuTrangThaiPhongRepository lichSuPhongs,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        foreach (var (phongId, detail) in heldByRoomId)
        {
            if (selectedSet.Contains(phongId))
            {
                resultDetails[phongId] = detail;
                continue;
            }

            var cancelRes = await datPhongs.UpdateItemChiTietDatPhongAsync(
                new ChiTietDatPhong
                {
                    ChiTietDatPhongId = detail.ChiTietDatPhongId!.Value,
                    TrangThai = (int)TrangThaiChiTietDatPhongEnum.DaHuy,
                    CurrentUser = currentUser
                },
                transaction,
                connection,
                cancellationToken);

            if (!cancelRes.Success)
            {
                return Result.Fail(cancelRes.Code, cancelRes.Message ?? "Không thể cập nhật chi tiết phòng bị bỏ chọn.");
            }

            var phong = await phongs.GetItemPhongAsync(phongId.ToString(), transaction, connection, cancellationToken);
            if (phong is null) continue;

            releasedRooms.Add(RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang));

            if (phong.TrangThaiPhong != (int)TrangThaiPhongEnum.DaDat) continue;

            var hasOtherNearHold = allDetails.Any(other =>
                other.PhongId == phongId
                && other.ChiTietDatPhongId != detail.ChiTietDatPhongId
                && other.DatPhongId.HasValue
                && other.DatPhongId != dp.DatPhongId
                && other.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong
                && allBookings.TryGetValue(other.DatPhongId.Value, out var otherDp)
                && (!otherDp.NgayNhanDuKien.HasValue || otherDp.NgayNhanDuKien.Value <= hotelNow.AddHours(24)));

            if (hasOtherNearHold) continue;

            var history = await lichSuPhongs.GetListLichSuTrangThaiPhongAsync(phongId, transaction, connection, cancellationToken);
            var lastHold = history.FirstOrDefault(h =>
                h.DatPhongId == dp.DatPhongId
                && h.DenTrangThai == (int)TrangThaiPhongEnum.DaDat);

            var restoreStatus = lastHold?.TuTrangThai == (int)TrangThaiPhongEnum.SanSangDonKhach
                ? (int)TrangThaiPhongEnum.SanSangDonKhach
                : (int)TrangThaiPhongEnum.PhongTrong;

            phong.TrangThaiPhong = restoreStatus;
            phong.CurrentUser = currentUser;
            await phongs.UpdateItemPhongAsync(phong, transaction, connection, cancellationToken);

            await lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
                new LichSuTrangThaiPhong
                {
                    PhongId = phongId,
                    TuTrangThai = (int)TrangThaiPhongEnum.DaDat,
                    DenTrangThai = restoreStatus,
                    HanhDongNguon = "DieuChinhDatPhong",
                    DatPhongId = dp.DatPhongId,
                    GhiChu = $"Trả phòng do chốt nhận phòng phiếu {dp.MaDatPhong}",
                    CurrentUser = currentUser
                },
                transaction,
                connection,
                cancellationToken);
        }

        return Result.Ok();
    }

    private static async Task<Result> AddSelectedRoomsAsync(
        DatPhong dp,
        List<Guid> selectedIds,
        DateTime startWindow,
        DateTime endWindow,
        bool lockNewRoomsWithin24h,
        DateTime hotelNow,
        string currentUser,
        IReadOnlyList<ChiTietDatPhong> allDetails,
        Dictionary<Guid, DatPhong> allBookings,
        IReadOnlyList<LuuTru> activeStays,
        Dictionary<Guid, ChiTietDatPhong> resultDetails,
        List<string> addedRooms,
        IDatPhongRepository datPhongs,
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        ILichSuTrangThaiPhongRepository lichSuPhongs,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        var hinhThuc = dp.HinhThucThueDuKien is 1 or 2 or 3
            ? dp.HinhThucThueDuKien.Value
            : (int)HinhThucThueEnum.TheoNgay;

        foreach (var phongId in selectedIds)
        {
            if (resultDetails.ContainsKey(phongId)) continue;

            var phong = await phongs.GetItemPhongAsync(phongId.ToString(), transaction, connection, cancellationToken);
            if (phong is null || phong.LoaiPhongId is null)
            {
                return Result.Fail(404, "Một trong các phòng được chọn không tồn tại.");
            }

            if (phong.TrangThaiPhong is (int)TrangThaiPhongEnum.DangBaoTri or (int)TrangThaiPhongEnum.NgungSuDung)
            {
                return Result.Fail(400, $"Phòng {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} đang bảo trì hoặc ngưng sử dụng.");
            }

            if (activeStays.Any(s => s.PhongId == phongId))
            {
                return Result.Fail(409, $"Phòng {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} hiện đang có khách lưu trú.");
            }

            if (phong.TrangThaiPhong is not ((int)TrangThaiPhongEnum.PhongTrong or (int)TrangThaiPhongEnum.SanSangDonKhach))
            {
                return Result.Fail(409, $"Phòng {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} đang ở trạng thái {EnumExtensions.GetTrangThaiPhongDescription(phong.TrangThaiPhong)}, chưa sẵn sàng để nhận.");
            }

            foreach (var other in allDetails.Where(d =>
                         d.PhongId == phongId
                         && d.DatPhongId.HasValue
                         && d.DatPhongId != dp.DatPhongId
                         && d.TrangThai is (int)TrangThaiChiTietDatPhongEnum.GiuPhong or (int)TrangThaiChiTietDatPhongEnum.DaCheckIn))
            {
                if (allBookings.TryGetValue(other.DatPhongId!.Value, out var otherDp)
                    && otherDp.NgayNhanDuKien.HasValue
                    && otherDp.NgayTraDuKien.HasValue
                    && startWindow < otherDp.NgayTraDuKien.Value
                    && endWindow > (otherDp.GioHenMoi ?? otherDp.NgayNhanDuKien.Value))
                {
                    return Result.Fail(409, $"Phòng {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} đã có khách đặt bởi phiếu {otherDp.MaDatPhong} ({otherDp.TenKhachHang}, {FormatPhoneNote(otherDp.SoDienThoai)}).");
                }
            }

            var loaiPhong = await loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, transaction, connection, cancellationToken);
            var donGia = hinhThuc switch
            {
                (int)HinhThucThueEnum.TheoGio => loaiPhong?.GiaGio ?? 0m,
                (int)HinhThucThueEnum.QuaDem => loaiPhong?.GiaQuaDem ?? 0m,
                _ => loaiPhong?.GiaNgay ?? 0m
            };

            var createRes = await datPhongs.CreateItemChiTietDatPhongAsync(
                new ChiTietDatPhong
                {
                    DatPhongId = dp.DatPhongId!.Value,
                    PhongId = phongId,
                    HinhThucThue = hinhThuc,
                    DonGiaDuKien = donGia,
                    TrangThai = (int)TrangThaiChiTietDatPhongEnum.GiuPhong,
                    CurrentUser = currentUser
                },
                transaction,
                connection,
                cancellationToken);

            if (!createRes.Success || createRes.Data == Guid.Empty)
            {
                return Result.Fail(createRes.Code, createRes.Message ?? "Không thể thêm phòng vào phiếu đặt.");
            }

            resultDetails[phongId] = new ChiTietDatPhong
            {
                ChiTietDatPhongId = createRes.Data,
                DatPhongId = dp.DatPhongId,
                PhongId = phongId,
                HinhThucThue = hinhThuc,
                DonGiaDuKien = donGia,
                TrangThai = (int)TrangThaiChiTietDatPhongEnum.GiuPhong
            };

            if (lockNewRoomsWithin24h && startWindow <= hotelNow.AddHours(24))
            {
                var oldStatus = phong.TrangThaiPhong;
                phong.TrangThaiPhong = (int)TrangThaiPhongEnum.DaDat;
                phong.CurrentUser = currentUser;
                var updPhong = await phongs.UpdateItemPhongAsync(phong, transaction, connection, cancellationToken);
                if (!updPhong.Success)
                {
                    return Result.Fail(updPhong.Code, updPhong.Message ?? "Không thể khóa trạng thái phòng.");
                }

                await lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
                    new LichSuTrangThaiPhong
                    {
                        PhongId = phongId,
                        TuTrangThai = oldStatus,
                        DenTrangThai = (int)TrangThaiPhongEnum.DaDat,
                        HanhDongNguon = "DieuChinhDatPhong",
                        DatPhongId = dp.DatPhongId,
                        GhiChu = $"Giữ phòng cho phiếu {dp.MaDatPhong}",
                        CurrentUser = currentUser
                    },
                    transaction,
                    connection,
                    cancellationToken);
            }

            addedRooms.Add(RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang));
        }

        return Result.Ok();
    }
}
