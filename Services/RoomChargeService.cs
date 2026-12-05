using System.Data.Common;
using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;

namespace Hotel.Services;

public sealed record StayDurationSummary(
    int HinhThucThue,
    string HinhThucThueText,
    string DonViText,
    DateTime? StartTime,
    DateTime EndTime,
    TimeSpan Elapsed,
    string ThoiGianDaO,
    decimal SoLuongTinhTien,
    bool IsOvertime,
    double SoGioQuaGio,
    string QuaGioText,
    decimal GiaPhuThuQuaGio,
    decimal GoiYPhuThuQuaGio,
    bool ApDungMienTangDonViViQuaGio);

/// <summary>
/// Tự động tính lại số lượng (giờ/đêm/ngày) cho các dòng "Tiền phòng" của phiếu tính tiền
/// và tách dòng khi đổi phòng sang mức giá khác.
/// </summary>
public interface IRoomChargeService
{
    /// <summary>
    /// Cập nhật SoLuong của từng dòng Tiền phòng theo thời gian lưu trú thực tế.
    /// Trả về số dòng đã cập nhật.
    /// </summary>
    Task<int> SyncAsync(
        PhieuTinhTien phieuTinhTien,
        LuuTru luuTru,
        IReadOnlyList<ChiTietPhieuTinhTien> chiTiet,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default,
        DateTime? endOverride = null,
        decimal giaPhuThuQuaGio = 0m);

    /// <summary>
    /// Đồng bộ tiền phòng cho tất cả lưu trú đang ở (DangO) trước khi hiển thị danh sách.
    /// </summary>
    Task<(bool AnyUpdated, Dictionary<Guid, decimal> GiaPhuThuByLuuTru)> SyncActiveStaysAsync(
        IReadOnlyList<LuuTru> stays,
        IReadOnlyDictionary<Guid, PhieuTinhTien> phieuByLuuTru,
        string currentUser,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy đơn giá phụ thu quá giờ mặc định theo PhongId.
    /// </summary>
    Task<decimal> ResolveOvertimeRateAsync(
        Guid? phongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tổng hợp thời gian đã ở, số lượng tính tiền và gợi ý phụ thu quá giờ.
    /// </summary>
    StayDurationSummary BuildStayDurationSummary(
        LuuTru luuTru,
        decimal giaPhuThuQuaGio,
        DateTime? nowOverride = null,
        IReadOnlyList<ChiTietPhieuTinhTien>? chiTiet = null);

    /// <summary>
    /// Chốt dòng tiền phòng cũ đến thời điểm hiện tại và tạo dòng mới cho phòng mới
    /// khi đơn giá thay đổi.
    /// </summary>
    Task<Result<Guid>> SplitOnRoomChangeAsync(
        PhieuTinhTien phieuTinhTien,
        LuuTru luuTru,
        IReadOnlyList<ChiTietPhieuTinhTien> chiTiet,
        string newRoomNumber,
        decimal newPrice,
        string currentUser,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken = default);
}

public sealed class RoomChargeService : IRoomChargeService
{
    private const decimal PriceEpsilon = 0.5m;
    private const double OvertimeCapHours = 6d;

    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
    private readonly IPhongRepository _phongs;
    private readonly ILoaiPhongRepository _loaiPhongs;
    private readonly BusinessDateProvider _businessDateProvider;
    private readonly TransactionHelper _transactionHelper;

    public RoomChargeService(
        IPhieuTinhTienRepository phieuTinhTiens,
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        BusinessDateProvider businessDateProvider,
        TransactionHelper transactionHelper)
    {
        _phieuTinhTiens = phieuTinhTiens;
        _phongs = phongs;
        _loaiPhongs = loaiPhongs;
        _businessDateProvider = businessDateProvider;
        _transactionHelper = transactionHelper;
    }

    public async Task<int> SyncAsync(
        PhieuTinhTien phieuTinhTien,
        LuuTru luuTru,
        IReadOnlyList<ChiTietPhieuTinhTien> chiTiet,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default,
        DateTime? endOverride = null,
        decimal giaPhuThuQuaGio = 0m)
    {
        if (phieuTinhTien.PhieuTinhTienId is null || phieuTinhTien.PhieuTinhTienId == Guid.Empty) return 0;
        if (luuTru.GioNhanPhong is null) return 0;
        if (luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO) return 0;

        var roomLines = chiTiet
            .Where(x => x.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.TienPhong && x.ChiTietPhieuTinhTienId.HasValue)
            .OrderBy(x => x.CreateDate)
            .ToList();

        if (roomLines.Count == 0) return 0;

        var now = endOverride ?? _businessDateProvider.GetLocalNow();
        var stayEnd = ResolveStayEnd(luuTru, now, giaPhuThuQuaGio);
        var updates = new List<(ChiTietPhieuTinhTien Line, decimal Quantity)>();

        for (var i = 0; i < roomLines.Count; i++)
        {
            var line = roomLines[i];
            var start = ResolveSegmentStart(line, luuTru, now);
            var end = i + 1 < roomLines.Count
                ? (roomLines[i + 1].CreateDate ?? now)
                : stayEnd;

            var quantity = ComputeQuantity(luuTru.HinhThucThue, start, end, _businessDateProvider.BusinessDayStartHour);
            if ((line.SoLuong ?? 1m) != quantity)
            {
                updates.Add((line, quantity));
            }
        }

        if (updates.Count == 0) return 0;

        if (transaction is not null)
        {
            return await ApplyUpdatesAsync(updates, currentUser, transaction, connection, cancellationToken);
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        var updated = await ApplyUpdatesAsync(updates, currentUser, tx.Transaction, tx.Connection, cancellationToken);
        if (updated == updates.Count)
        {
            await tx.CommitAsync(cancellationToken);
            return updated;
        }

        await tx.RollbackAsync(cancellationToken);
        return 0;
    }

    public async Task<Result<Guid>> SplitOnRoomChangeAsync(
        PhieuTinhTien phieuTinhTien,
        LuuTru luuTru,
        IReadOnlyList<ChiTietPhieuTinhTien> chiTiet,
        string newRoomNumber,
        decimal newPrice,
        string currentUser,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken = default)
    {
        if (phieuTinhTien.PhieuTinhTienId is null || phieuTinhTien.PhieuTinhTienId == Guid.Empty)
        {
            return Result<Guid>.Fail(404, "Không tìm thấy phiếu tính tiền để tách dòng tiền phòng.");
        }

        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);
        var hinhThucText = EnumExtensions.GetHinhThucThueDescription(luuTru.HinhThucThue);

        var roomLines = chiTiet
            .Where(x => x.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.TienPhong && x.ChiTietPhieuTinhTienId.HasValue)
            .OrderBy(x => x.CreateDate)
            .ToList();

        var last = roomLines.LastOrDefault();
        if (last is null)
        {
            return await _phieuTinhTiens.CreateItemChiTietPhieuTinhTienAsync(
                new ChiTietPhieuTinhTien
                {
                    PhieuTinhTienId = phieuTinhTien.PhieuTinhTienId.Value,
                    LoaiDong = (int)LoaiDongPhieuTinhTienEnum.TienPhong,
                    DienGiai = $"Tiền phòng P.{newRoomNumber} ({hinhThucText})",
                    SoLuong = 1m,
                    DonGia = newPrice,
                    NgayNghiepVu = businessDate,
                    CurrentUser = currentUser
                },
                transaction,
                connection,
                cancellationToken);
        }

        var oldPrice = last.DonGia ?? 0m;
        if (Math.Abs(oldPrice - newPrice) < PriceEpsilon)
        {
            return Result<Guid>.Ok(last.ChiTietPhieuTinhTienId!.Value, "Đơn giá không thay đổi, không cần tách dòng.");
        }

        var now = _businessDateProvider.GetLocalNow();
        var start = ResolveSegmentStart(last, luuTru, now);
        var oldQuantity = ComputeQuantity(luuTru.HinhThucThue, start, now, _businessDateProvider.BusinessDayStartHour);

        var closeRes = await _phieuTinhTiens.UpdateItemChiTietPhieuTinhTienAsync(
            new ChiTietPhieuTinhTien
            {
                ChiTietPhieuTinhTienId = last.ChiTietPhieuTinhTienId,
                DienGiai = last.DienGiai,
                SoLuong = oldQuantity,
                DonGia = oldPrice,
                LyDoDieuChinh = last.LyDoDieuChinh,
                CurrentUser = currentUser
            },
            transaction,
            connection,
            cancellationToken);

        if (!closeRes.Success)
        {
            return Result<Guid>.Fail(closeRes.Code, closeRes.Message ?? "Không thể chốt dòng tiền phòng cũ.");
        }

        var oldRoomNote = string.IsNullOrWhiteSpace(luuTru.SoPhong) ? string.Empty : $" — từ P.{luuTru.SoPhong}";
        return await _phieuTinhTiens.CreateItemChiTietPhieuTinhTienAsync(
            new ChiTietPhieuTinhTien
            {
                PhieuTinhTienId = phieuTinhTien.PhieuTinhTienId.Value,
                LoaiDong = (int)LoaiDongPhieuTinhTienEnum.TienPhong,
                DienGiai = $"Tiền phòng P.{newRoomNumber} ({hinhThucText}){oldRoomNote}",
                SoLuong = 1m,
                DonGia = newPrice,
                NgayNghiepVu = businessDate,
                CurrentUser = currentUser
            },
            transaction,
            connection,
            cancellationToken);
    }

    private async Task<int> ApplyUpdatesAsync(
        IReadOnlyList<(ChiTietPhieuTinhTien Line, decimal Quantity)> updates,
        string currentUser,
        DbTransaction transaction,
        DbConnection? connection,
        CancellationToken cancellationToken)
    {
        var updated = 0;
        foreach (var (line, quantity) in updates)
        {
            var res = await _phieuTinhTiens.UpdateItemChiTietPhieuTinhTienAsync(
                new ChiTietPhieuTinhTien
                {
                    ChiTietPhieuTinhTienId = line.ChiTietPhieuTinhTienId,
                    DienGiai = line.DienGiai,
                    SoLuong = quantity,
                    DonGia = line.DonGia ?? 0m,
                    LyDoDieuChinh = line.LyDoDieuChinh,
                    CurrentUser = currentUser
                },
                transaction,
                connection,
                cancellationToken);

            if (!res.Success) return updated;
            updated++;
        }

        return updated;
    }

    public async Task<(bool AnyUpdated, Dictionary<Guid, decimal> GiaPhuThuByLuuTru)> SyncActiveStaysAsync(
        IReadOnlyList<LuuTru> stays,
        IReadOnlyDictionary<Guid, PhieuTinhTien> phieuByLuuTru,
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        var activeStays = stays
            .Where(s => s.LuuTruId.HasValue
                && s.TrangThai == (int)TrangThaiLuuTruEnum.DangO
                && phieuByLuuTru.ContainsKey(s.LuuTruId.Value))
            .ToList();

        var rateByLuuTru = new Dictionary<Guid, decimal>();
        if (activeStays.Count == 0)
        {
            return (false, rateByLuuTru);
        }

        var phongs = await _phongs.GetListPhongAsync(cancellationToken: cancellationToken);
        var loaiPhongs = await _loaiPhongs.GetListLoaiPhongAsync(cancellationToken: cancellationToken);

        var rateByLoaiPhong = loaiPhongs
            .Where(lp => lp.LoaiPhongId.HasValue)
            .ToDictionary(lp => lp.LoaiPhongId!.Value, lp => lp.GiaPhuThuQuaGio ?? 0m);

        var rateByPhongId = phongs
            .Where(p => p.PhongId.HasValue && p.LoaiPhongId.HasValue)
            .ToDictionary(
                p => p.PhongId!.Value,
                p => rateByLoaiPhong.TryGetValue(p.LoaiPhongId!.Value, out var r) ? r : 0m);

        var anyUpdated = false;
        var now = _businessDateProvider.GetLocalNow();

        foreach (var stay in activeStays)
        {
            var id = stay.LuuTruId!.Value;
            var giaPhuThu = stay.PhongId.HasValue && rateByPhongId.TryGetValue(stay.PhongId.Value, out var r) ? r : 0m;
            rateByLuuTru[id] = giaPhuThu;

            var phieu = phieuByLuuTru[id];
            if (phieu.PhieuTinhTienId is null || phieu.PhieuTinhTienId == Guid.Empty) continue;

            var chiTiet = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(
                phieu.PhieuTinhTienId.Value,
                cancellationToken: cancellationToken);

            var changed = await SyncAsync(
                phieu,
                stay,
                chiTiet,
                currentUser,
                cancellationToken: cancellationToken,
                endOverride: now,
                giaPhuThuQuaGio: giaPhuThu);

            if (changed > 0)
            {
                anyUpdated = true;
            }
        }

        return (anyUpdated, rateByLuuTru);
    }

    public async Task<decimal> ResolveOvertimeRateAsync(
        Guid? phongId,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default)
    {
        if (!phongId.HasValue || phongId == Guid.Empty) return 0m;
        var phong = await _phongs.GetItemPhongAsync(phongId.Value.ToString(), transaction, connection, cancellationToken);
        if (phong?.LoaiPhongId is null) return 0m;
        var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, transaction, connection, cancellationToken);
        return loaiPhong?.GiaPhuThuQuaGio ?? 0m;
    }

    public StayDurationSummary BuildStayDurationSummary(
        LuuTru luuTru,
        decimal giaPhuThuQuaGio,
        DateTime? nowOverride = null,
        IReadOnlyList<ChiTietPhieuTinhTien>? chiTiet = null)
    {
        var now = nowOverride ?? _businessDateProvider.GetLocalNow();
        var start = luuTru.GioNhanPhong ?? now;
        var actualEnd = luuTru.GioTraThucTe ?? (now < start ? start : now);
        var elapsed = actualEnd > start ? actualEnd - start : TimeSpan.Zero;

        var billingEnd = ResolveStayEnd(luuTru, actualEnd, giaPhuThuQuaGio);
        var soLuong = chiTiet is { Count: > 0 }
            ? SumBilledRoomUnits(chiTiet, luuTru, billingEnd)
            : ComputeQuantity(luuTru.HinhThucThue, start, billingEnd, _businessDateProvider.BusinessDayStartHour);

        var isOvertime = luuTru.GioTraDuKien.HasValue && actualEnd > luuTru.GioTraDuKien.Value;
        var overtimeSpan = isOvertime ? actualEnd - luuTru.GioTraDuKien!.Value : TimeSpan.Zero;
        var overtimeHours = overtimeSpan.TotalHours;
        var applyCap = !luuTru.GioTraThucTe.HasValue && IsEligibleForOvertimeCap(luuTru, actualEnd, giaPhuThuQuaGio);
        var goiYPhuThu = applyCap
            ? (decimal)Math.Max(1, Math.Ceiling(overtimeHours)) * giaPhuThuQuaGio
            : 0m;

        var hinhThuc = luuTru.HinhThucThue ?? (int)HinhThucThueEnum.TheoNgay;
        return new StayDurationSummary(
            HinhThucThue: hinhThuc,
            HinhThucThueText: EnumExtensions.GetHinhThucThueDescription(hinhThuc),
            DonViText: ResolveUnitText(hinhThuc),
            StartTime: luuTru.GioNhanPhong,
            EndTime: actualEnd,
            Elapsed: elapsed,
            ThoiGianDaO: FormatDuration(elapsed),
            SoLuongTinhTien: soLuong,
            IsOvertime: isOvertime,
            SoGioQuaGio: Math.Round(overtimeHours, 2),
            QuaGioText: isOvertime ? FormatDuration(overtimeSpan) : string.Empty,
            GiaPhuThuQuaGio: giaPhuThuQuaGio,
            GoiYPhuThuQuaGio: goiYPhuThu,
            ApDungMienTangDonViViQuaGio: applyCap);
    }

    private decimal SumBilledRoomUnits(IReadOnlyList<ChiTietPhieuTinhTien> chiTiet, LuuTru luuTru, DateTime billingEnd)
    {
        var roomLines = chiTiet
            .Where(x => x.LoaiDong == (int)LoaiDongPhieuTinhTienEnum.TienPhong)
            .ToList();

        if (roomLines.Count == 0)
        {
            var start = luuTru.GioNhanPhong ?? billingEnd;
            return ComputeQuantity(luuTru.HinhThucThue, start, billingEnd, _businessDateProvider.BusinessDayStartHour);
        }

        return roomLines.Sum(x => x.SoLuong ?? 1m);
    }

    private static DateTime ResolveStayEnd(LuuTru luuTru, DateTime now, decimal giaPhuThuQuaGio)
    {
        if (luuTru.GioTraThucTe.HasValue) return luuTru.GioTraThucTe.Value;

        var effectiveNow = luuTru.GioNhanPhong.HasValue && now < luuTru.GioNhanPhong.Value
            ? luuTru.GioNhanPhong.Value
            : now;

        // Với thuê Qua đêm / Theo ngày: nếu trễ trong khung 0..6 giờ và có đơn giá phụ thu quá giờ,
        // giữ mốc tiền phòng tại Giờ trả dự kiến để tính phần trễ vào Phụ thu quá giờ (không tính trùng).
        if (IsEligibleForOvertimeCap(luuTru, effectiveNow, giaPhuThuQuaGio))
        {
            return luuTru.GioTraDuKien!.Value;
        }

        return effectiveNow;
    }

    private static bool IsEligibleForOvertimeCap(LuuTru luuTru, DateTime now, decimal giaPhuThuQuaGio)
    {
        if (luuTru.HinhThucThue == (int)HinhThucThueEnum.TheoGio) return false;
        if (!luuTru.GioTraDuKien.HasValue || giaPhuThuQuaGio <= 0m) return false;
        if (luuTru.GioNhanPhong.HasValue && luuTru.GioTraDuKien.Value < luuTru.GioNhanPhong.Value) return false;

        var overtimeHours = (now - luuTru.GioTraDuKien.Value).TotalHours;
        return overtimeHours > 0d && overtimeHours <= OvertimeCapHours;
    }

    private static DateTime ResolveSegmentStart(ChiTietPhieuTinhTien line, LuuTru luuTru, DateTime fallbackNow)
    {
        var start = line.CreateDate ?? luuTru.GioNhanPhong ?? fallbackNow;
        if (luuTru.GioNhanPhong.HasValue && start < luuTru.GioNhanPhong.Value)
        {
            start = luuTru.GioNhanPhong.Value;
        }
        return start;
    }

    public static decimal ComputeQuantity(int? hinhThucThue, DateTime start, DateTime end, int businessDayStartHour = 6)
    {
        var span = end - start;
        if (span <= TimeSpan.Zero) return 1m;

        if (hinhThucThue == (int)HinhThucThueEnum.TheoGio)
        {
            return Math.Max(1m, (decimal)Math.Ceiling(span.TotalHours));
        }

        if (hinhThucThue == (int)HinhThucThueEnum.QuaDem)
        {
            var cutoff = TimeSpan.FromHours(Math.Clamp(businessDayStartHour, 0, 23));
            var startBizDate = start.TimeOfDay < cutoff ? start.Date.AddDays(-1) : start.Date;
            var endBizDate = end.TimeOfDay < cutoff ? end.Date.AddDays(-1) : end.Date;
            var nights = (endBizDate - startBizDate).Days;
            return Math.Max(1m, (decimal)nights);
        }

        return Math.Max(1m, (decimal)Math.Ceiling(span.TotalDays));
    }

    public static string ResolveUnitText(int? hinhThucThue) => hinhThucThue switch
    {
        (int)HinhThucThueEnum.TheoGio => "giờ",
        (int)HinhThucThueEnum.QuaDem => "đêm",
        _ => "ngày"
    };

    public static string FormatDuration(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
        var totalMinutes = (int)Math.Floor(elapsed.TotalMinutes);
        if (totalMinutes < 1) return "Dưới 1 phút";
        if (totalMinutes < 60) return $"{totalMinutes} phút";

        var days = elapsed.Days;
        var hours = elapsed.Hours;
        var minutes = elapsed.Minutes;

        if (days > 0)
        {
            if (hours == 0 && minutes == 0) return $"{days} ngày";
            if (minutes == 0) return $"{days} ngày {hours} giờ";
            return $"{days} ngày {hours} giờ {minutes:00} phút";
        }

        return minutes == 0
            ? $"{hours} giờ"
            : $"{hours} giờ {minutes:00} phút";
    }
}
