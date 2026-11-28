using System.Data.Common;
using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;

namespace Hotel.Services;

/// <summary>
/// Tự động tính lại số lượng (giờ/đêm/ngày) cho các dòng "Tiền phòng" của Folio
/// và tách dòng khi đổi phòng sang mức giá khác.
/// </summary>
public interface IRoomChargeService
{
    /// <summary>
    /// Cập nhật SoLuong của từng dòng Tiền phòng theo thời gian lưu trú thực tế.
    /// Trả về số dòng đã cập nhật.
    /// </summary>
    Task<int> SyncAsync(
        Folio folio,
        LuuTru luuTru,
        IReadOnlyList<ChiTietFolio> chiTiet,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default,
        DateTime? endOverride = null);

    /// <summary>
    /// Chốt dòng tiền phòng cũ đến thời điểm hiện tại và tạo dòng mới cho phòng mới
    /// khi đơn giá thay đổi.
    /// </summary>
    Task<Result<Guid>> SplitOnRoomChangeAsync(
        Folio folio,
        LuuTru luuTru,
        IReadOnlyList<ChiTietFolio> chiTiet,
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

    private readonly IFolioRepository _folios;
    private readonly BusinessDateProvider _businessDateProvider;
    private readonly TransactionHelper _transactionHelper;

    public RoomChargeService(
        IFolioRepository folios,
        BusinessDateProvider businessDateProvider,
        TransactionHelper transactionHelper)
    {
        _folios = folios;
        _businessDateProvider = businessDateProvider;
        _transactionHelper = transactionHelper;
    }

    public async Task<int> SyncAsync(
        Folio folio,
        LuuTru luuTru,
        IReadOnlyList<ChiTietFolio> chiTiet,
        string currentUser,
        DbTransaction? transaction = null,
        DbConnection? connection = null,
        CancellationToken cancellationToken = default,
        DateTime? endOverride = null)
    {
        if (folio.FolioId is null || folio.FolioId == Guid.Empty) return 0;
        if (luuTru.GioNhanPhong is null) return 0;
        if (luuTru.TrangThai != (int)TrangThaiLuuTruEnum.DangO) return 0;

        var roomLines = chiTiet
            .Where(x => x.LoaiDong == (int)LoaiDongFolioEnum.TienPhong && x.ChiTietFolioId.HasValue)
            .OrderBy(x => x.CreateDate)
            .ToList();

        if (roomLines.Count == 0) return 0;

        var now = DateTime.Now;
        var stayEnd = endOverride ?? ResolveStayEnd(luuTru, now);
        var updates = new List<(ChiTietFolio Line, decimal Quantity)>();

        for (var i = 0; i < roomLines.Count; i++)
        {
            var line = roomLines[i];
            var start = ResolveSegmentStart(line, luuTru);
            var end = i + 1 < roomLines.Count
                ? (roomLines[i + 1].CreateDate ?? now)
                : stayEnd;

            var quantity = ComputeQuantity(luuTru.HinhThucThue, start, end);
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
        Folio folio,
        LuuTru luuTru,
        IReadOnlyList<ChiTietFolio> chiTiet,
        string newRoomNumber,
        decimal newPrice,
        string currentUser,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken = default)
    {
        if (folio.FolioId is null || folio.FolioId == Guid.Empty)
        {
            return Result<Guid>.Fail(404, "Không tìm thấy Folio để tách dòng tiền phòng.");
        }

        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);
        var hinhThucText = EnumExtensions.GetHinhThucThueDescription(luuTru.HinhThucThue);

        var roomLines = chiTiet
            .Where(x => x.LoaiDong == (int)LoaiDongFolioEnum.TienPhong && x.ChiTietFolioId.HasValue)
            .OrderBy(x => x.CreateDate)
            .ToList();

        var last = roomLines.LastOrDefault();
        if (last is null)
        {
            return await _folios.CreateItemChiTietFolioAsync(
                new ChiTietFolio
                {
                    FolioId = folio.FolioId.Value,
                    LoaiDong = (int)LoaiDongFolioEnum.TienPhong,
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
            return Result<Guid>.Ok(last.ChiTietFolioId!.Value, "Đơn giá không thay đổi, không cần tách dòng.");
        }

        var now = DateTime.Now;
        var start = ResolveSegmentStart(last, luuTru);
        var oldQuantity = ComputeQuantity(luuTru.HinhThucThue, start, now);

        var closeRes = await _folios.UpdateItemChiTietFolioAsync(
            new ChiTietFolio
            {
                ChiTietFolioId = last.ChiTietFolioId,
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
        return await _folios.CreateItemChiTietFolioAsync(
            new ChiTietFolio
            {
                FolioId = folio.FolioId.Value,
                LoaiDong = (int)LoaiDongFolioEnum.TienPhong,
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
        IReadOnlyList<(ChiTietFolio Line, decimal Quantity)> updates,
        string currentUser,
        DbTransaction transaction,
        DbConnection? connection,
        CancellationToken cancellationToken)
    {
        var updated = 0;
        foreach (var (line, quantity) in updates)
        {
            var res = await _folios.UpdateItemChiTietFolioAsync(
                new ChiTietFolio
                {
                    ChiTietFolioId = line.ChiTietFolioId,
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

    private static DateTime ResolveStayEnd(LuuTru luuTru, DateTime now)
    {
        if (luuTru.GioTraThucTe.HasValue) return luuTru.GioTraThucTe.Value;

        // Đang ở: tính tới giờ trả dự kiến; nếu đã vượt thì tính tới hiện tại.
        if (luuTru.TrangThai == (int)TrangThaiLuuTruEnum.DangO
            && luuTru.GioTraDuKien.HasValue
            && luuTru.GioTraDuKien.Value > now)
        {
            return luuTru.GioTraDuKien.Value;
        }

        return now;
    }

    private static DateTime ResolveSegmentStart(ChiTietFolio line, LuuTru luuTru)
    {
        var start = line.CreateDate ?? luuTru.GioNhanPhong ?? DateTime.Now;
        if (luuTru.GioNhanPhong.HasValue && start < luuTru.GioNhanPhong.Value)
        {
            start = luuTru.GioNhanPhong.Value;
        }
        return start;
    }

    public static decimal ComputeQuantity(int? hinhThucThue, DateTime start, DateTime end)
    {
        var span = end - start;
        if (span <= TimeSpan.Zero) return 1m;

        var units = hinhThucThue == (int)HinhThucThueEnum.TheoGio
            ? span.TotalHours
            : span.TotalDays;

        return Math.Max(1m, (decimal)Math.Ceiling(units));
    }
}
