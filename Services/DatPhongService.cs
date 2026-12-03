using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.DatPhongs;

namespace Hotel.Services;

public sealed class DatPhongService : IDatPhongService
{
    private readonly IDatPhongRepository _datPhongs;
    private readonly IKhachHangRepository _khachHangs;
    private readonly IPhongRepository _phongs;
    private readonly ILoaiPhongRepository _loaiPhongs;
    private readonly ILuuTruRepository _luuTrus;
    private readonly ILichSuTrangThaiPhongRepository _lichSuPhongs;
    private readonly ICaThuNganRepository _caThuNgans;
    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
    private readonly INhatKyService _nhatKy;
    private readonly BusinessDateProvider _businessDateProvider;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly TransactionHelper _transactionHelper;

    public DatPhongService(
        IDatPhongRepository datPhongs,
        IKhachHangRepository khachHangs,
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        ILuuTruRepository luuTrus,
        ILichSuTrangThaiPhongRepository lichSuPhongs,
        ICaThuNganRepository caThuNgans,
        IPhieuTinhTienRepository phieuTinhTiens,
        INhatKyService nhatKy,
        BusinessDateProvider businessDateProvider,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        TransactionHelper transactionHelper)
    {
        _datPhongs = datPhongs;
        _khachHangs = khachHangs;
        _phongs = phongs;
        _loaiPhongs = loaiPhongs;
        _luuTrus = luuTrus;
        _lichSuPhongs = lichSuPhongs;
        _caThuNgans = caThuNgans;
        _phieuTinhTiens = phieuTinhTiens;
        _nhatKy = nhatKy;
        _businessDateProvider = businessDateProvider;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _transactionHelper = transactionHelper;
    }

    public async Task<Result<DatPhongIndexViewModel>> GetIndexAsync(
        string currentUser,
        string? tuKhoa,
        int? trangThaiFilter,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<DatPhongIndexViewModel>.Fail(403, "Bạn không có quyền truy cập đặt phòng.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = Roles.IsSupervisorOrAdmin(roles);

        var list = await _datPhongs.GetListDatPhongAsync(tuKhoa?.Trim(), trangThaiFilter, cancellationToken: cancellationToken);
        var allDetails = await _datPhongs.GetListChiTietDatPhongAsync(cancellationToken: cancellationToken);
        var detailMap = allDetails
            .Where(d => d.DatPhongId.HasValue)
            .GroupBy(d => d.DatPhongId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var khachHangs = await _khachHangs.GetListKhachHangAsync(trangThai: 1, cancellationToken: cancellationToken);
        var khOptions = khachHangs
            .Where(k => k.KhachHangId.HasValue)
            .Select(k => new SelectOptionItem(
                k.KhachHangId!.Value.ToString(),
                string.IsNullOrWhiteSpace(k.SoDienThoai) ? (k.HoTen ?? string.Empty) : $"{k.HoTen} ({k.SoDienThoai})"))
            .ToList();

        var loaiPhongs = await _loaiPhongs.GetListLoaiPhongAsync(cancellationToken: cancellationToken);
        var loaiMap = loaiPhongs
            .Where(l => l.LoaiPhongId.HasValue)
            .ToDictionary(l => l.LoaiPhongId!.Value);

        var rooms = await _phongs.GetListPhongAsync(cancellationToken: cancellationToken);
        var filteredRooms = rooms
            .Where(p => p.PhongId.HasValue
                        && p.TrangThaiPhong is not (int)TrangThaiPhongEnum.DangBaoTri
                        and not (int)TrangThaiPhongEnum.NgungSuDung)
            .OrderBy(p => p.TrangThaiPhong is (int)TrangThaiPhongEnum.PhongTrong or (int)TrangThaiPhongEnum.SanSangDonKhach ? 0 : 1)
            .ThenBy(p => p.Tang ?? 0)
            .ThenBy(p => p.SoPhong)
            .ToList();

        var roomDetails = filteredRooms.Select(p =>
        {
            loaiMap.TryGetValue(p.LoaiPhongId ?? Guid.Empty, out var lp);
            return new DatPhongRoomOption
            {
                PhongId = p.PhongId!.Value,
                SoPhong = p.SoPhong ?? string.Empty,
                Tang = p.Tang ?? 0,
                TenLoaiPhong = lp?.TenLoaiPhong ?? p.TenLoaiPhong ?? "Phòng tiêu chuẩn",
                TrangThaiPhong = p.TrangThaiPhong ?? (int)TrangThaiPhongEnum.PhongTrong,
                TrangThaiText = EnumExtensions.GetTrangThaiPhongDescription(p.TrangThaiPhong),
                SoKhachToiDa = lp?.SoKhachToiDa is > 0 ? lp.SoKhachToiDa.Value : 2,
                GiaGio = lp?.GiaGio ?? 0m,
                GiaQuaDem = lp?.GiaQuaDem ?? 0m,
                GiaNgay = lp?.GiaNgay ?? 0m
            };
        }).ToList();

        var roomOptions = roomDetails
            .Select(r => new SelectOptionItem(
                r.PhongId.ToString(),
                $"{RoomDisplayHelper.FormatRoom(r.SoPhong, r.Tang)} — {r.TenLoaiPhong} (Tối đa {r.SoKhachToiDa} khách • {r.GiaNgay:#,##0}đ) — {r.TrangThaiText}"))
            .ToList();

        var openShifts = await _caThuNgans.GetListCaThuNganAsync(
            currentUser,
            (int)TrangThaiCaThuNganEnum.DangMo,
            cancellationToken: cancellationToken);

        var allForCounts = trangThaiFilter.HasValue
            ? await _datPhongs.GetListDatPhongAsync(tuKhoa?.Trim(), null, cancellationToken: cancellationToken)
            : list;
        var statusCounts = allForCounts
            .GroupBy(x => x.TrangThai ?? (int)TrangThaiDatPhongEnum.ChoNhan)
            .ToDictionary(g => g.Key, g => g.Count());

        return Result<DatPhongIndexViewModel>.Ok(new DatPhongIndexViewModel
        {
            Items = list,
            ChiTietByDatPhong = detailMap,
            TuKhoa = tuKhoa?.Trim(),
            TrangThaiFilter = trangThaiFilter,
            CoQuyenQuanTri = isAdmin,
            CoCaDangMo = openShifts.Count > 0,
            KhachHangOptions = khOptions,
            PhongOptions = roomOptions,
            RoomOptions = roomDetails,
            CreateForm = new DatPhongCreateViewModel(),
            TotalAllCount = allForCounts.Count,
            StatusCounts = statusCounts,
            TongCocAll = allForCounts.Sum(x => x.TongTienCoc ?? 0m)
        });
    }

    public async Task<Result<Guid>> CreateAsync(
        string currentUser,
        DatPhongCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Bạn không có quyền tạo phiếu đặt phòng.");
        }

        var phongIds = (model.PhongIds ?? []).Where(id => id != Guid.Empty).Distinct().ToList();
        if (!model.DatChuaXepPhong && phongIds.Count == 0)
        {
            return Result<Guid>.Fail(400, "Vui lòng chọn ít nhất một phòng cần đặt.");
        }

        if (model.DatChuaXepPhong
            && (!model.SoPhongDuKien.HasValue || model.SoPhongDuKien.Value < 1)
            && (!model.SoNguoiDuKien.HasValue || model.SoNguoiDuKien.Value < 1))
        {
            return Result<Guid>.Fail(400, "Vui lòng nhập số phòng dự kiến hoặc số khách dự kiến.");
        }

        if (model.NgayTraDuKien < model.NgayNhanDuKien)
        {
            return Result<Guid>.Fail(400, "Ngày trả dự kiến không được nhỏ hơn ngày nhận dự kiến.");
        }

        if ((model.KhachHangId is null || model.KhachHangId == Guid.Empty)
            && string.IsNullOrWhiteSpace(model.TenKhachMoi))
        {
            return Result<Guid>.Fail(400, "Vui lòng chọn khách hàng hoặc nhập tên khách đặt mới.");
        }

        if ((model.KhachHangId is null || model.KhachHangId == Guid.Empty)
            && model.NgaySinhMoi.HasValue
            && model.NgaySinhMoi.Value.Date > DateTime.Today)
        {
            return Result<Guid>.Fail(400, "Ngày sinh không được lớn hơn ngày hiện tại.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var khachHangId = model.KhachHangId ?? Guid.Empty;
        string khachTen = model.TenKhachMoi?.Trim() ?? string.Empty;

        if (khachHangId == Guid.Empty)
        {
            var newKh = await _khachHangs.CreateItemKhachHangAsync(
                new KhachHang
                {
                    HoTen = khachTen,
                    NgaySinh = model.NgaySinhMoi?.Date,
                    SoDienThoai = model.SoDienThoaiMoi?.Trim(),
                    SoGiayTo = model.SoGiayToMoi?.Trim(),
                    GioiTinh = model.GioiTinhMoi is 0 or 1 or 2 ? model.GioiTinhMoi : null,
                    DiaChi = string.IsNullOrWhiteSpace(model.DiaChiMoi) ? null : model.DiaChiMoi.Trim(),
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

        Guid? openCaId = null;
        if (model.TienCoc > 0)
        {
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
            else if (model.PhuongThucCoc == (int)PhuongThucThanhToanEnum.TienMat)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(400, "Thu tiền cọc bằng Tiền mặt yêu cầu phải mở Ca thu ngân trước.");
            }
        }

        var hinhThuc = Enum.IsDefined(typeof(HinhThucThueEnum), model.HinhThucThue)
            ? model.HinhThucThue
            : (int)HinhThucThueEnum.TheoNgay;

        var soPhongDuKien = model.DatChuaXepPhong ? model.SoPhongDuKien : phongIds.Count;
        var soNguoiDuKien = model.DatChuaXepPhong
            ? model.SoNguoiDuKien
            : Math.Max(1, model.SoNguoiDuKien ?? 1);

        var maDatPhong = await _datPhongs.GetNewMaDatPhongAsync(tx.Transaction, tx.Connection, cancellationToken);
        var createDp = await _datPhongs.CreateItemDatPhongAsync(
            new DatPhong
            {
                MaDatPhong = maDatPhong,
                KhachHangId = khachHangId,
                NguonDat = Enum.IsDefined(typeof(NguonDatEnum), model.NguonDat) ? model.NguonDat : 1,
                NgayNhanDuKien = model.NgayNhanDuKien,
                NgayTraDuKien = model.NgayTraDuKien,
                TongTienCoc = model.TienCoc,
                SoPhongDuKien = soPhongDuKien,
                SoNguoiDuKien = soNguoiDuKien,
                HinhThucThueDuKien = hinhThuc,
                TrangThai = (int)TrangThaiDatPhongEnum.ChoNhan,
                GhiChu = model.GhiChu?.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!createDp.Success || createDp.Data == Guid.Empty)
        {
            await tx.RollbackAsync(cancellationToken);
            return createDp;
        }

        var soPhongList = new List<string>();
        if (!model.DatChuaXepPhong)
        {
            var existingBookings = (await _datPhongs.GetListDatPhongAsync(transaction: tx.Transaction, connection: tx.Connection, cancellationToken: cancellationToken))
                .Where(b => b.DatPhongId.HasValue && b.TrangThai is (int)TrangThaiDatPhongEnum.ChoNhan or (int)TrangThaiDatPhongEnum.DaNhan)
                .ToDictionary(b => b.DatPhongId!.Value, b => b);

            var existingBookingDetails = await _datPhongs.GetListChiTietDatPhongAsync(transaction: tx.Transaction, connection: tx.Connection, cancellationToken: cancellationToken);
            var activeStays = await _luuTrus.GetListLuuTruAsync(trangThai: (int)TrangThaiLuuTruEnum.DangO, transaction: tx.Transaction, connection: tx.Connection, cancellationToken: cancellationToken);

            var totalCapacity = 0;
            foreach (var phongId in phongIds)
            {
                var phong = await _phongs.GetItemPhongAsync(phongId.ToString(), tx.Transaction, tx.Connection, cancellationToken);
                if (phong is null || phong.LoaiPhongId is null)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result<Guid>.Fail(404, "Một trong các phòng được chọn không tồn tại.");
                }

                if (phong.TrangThaiPhong is (int)TrangThaiPhongEnum.DangBaoTri or (int)TrangThaiPhongEnum.NgungSuDung)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result<Guid>.Fail(400, $"Phòng {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} đang bảo trì hoặc ngưng sử dụng.");
                }

                // Kiem tra trung lich voi cac phieu DatPhong khac
                foreach (var detail in existingBookingDetails.Where(d =>
                             d.PhongId == phongId
                             && d.DatPhongId.HasValue
                             && d.DatPhongId != createDp.Data
                             && d.TrangThai is (int)TrangThaiChiTietDatPhongEnum.GiuPhong or (int)TrangThaiChiTietDatPhongEnum.DaCheckIn))
                {
                    if (existingBookings.TryGetValue(detail.DatPhongId!.Value, out var otherDp)
                        && otherDp.NgayNhanDuKien.HasValue
                        && otherDp.NgayTraDuKien.HasValue
                        && model.NgayNhanDuKien < otherDp.NgayTraDuKien.Value
                        && model.NgayTraDuKien > otherDp.NgayNhanDuKien.Value)
                    {
                        await tx.RollbackAsync(cancellationToken);
                        return Result<Guid>.Fail(409, $"Phòng {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} đã được đặt trùng lịch bởi phiếu {otherDp.MaDatPhong} ({otherDp.NgayNhanDuKien:HH:mm dd/MM} - {otherDp.NgayTraDuKien:HH:mm dd/MM}).");
                    }
                }

                // Kiem tra trung lich voi khach dang LuuTru
                var activeStay = activeStays.FirstOrDefault(s => s.PhongId == phongId);
                if (activeStay is not null)
                {
                    var busyUntil = activeStay.GioTraDuKien ?? (activeStay.GioNhanPhong ?? DateTime.Now).AddDays(1);
                    if (model.NgayNhanDuKien < busyUntil || model.NgayNhanDuKien <= DateTime.Now.AddHours(2))
                    {
                        await tx.RollbackAsync(cancellationToken);
                        return Result<Guid>.Fail(409, $"Phòng {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} hiện đang có khách lưu trú (dự kiến đến {busyUntil:HH:mm dd/MM}).");
                    }
                }
                else if (phong.TrangThaiPhong == (int)TrangThaiPhongEnum.DaDat && model.NgayNhanDuKien <= DateTime.Now.AddDays(1))
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result<Guid>.Fail(409, $"Phòng {RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang)} đang ở trạng thái Đã đặt, không thể đặt trùng thời gian.");
                }

                var loaiPhong = await _loaiPhongs.GetItemLoaiPhongAsync(phong.LoaiPhongId.Value, tx.Transaction, tx.Connection, cancellationToken);
                totalCapacity += loaiPhong?.SoKhachToiDa is > 0 ? loaiPhong.SoKhachToiDa.Value : 2;
                var donGia = hinhThuc switch
                {
                    (int)HinhThucThueEnum.TheoGio => loaiPhong?.GiaGio ?? 0m,
                    (int)HinhThucThueEnum.QuaDem => loaiPhong?.GiaQuaDem ?? 0m,
                    _ => loaiPhong?.GiaNgay ?? 0m
                };

                var detailRes = await _datPhongs.CreateItemChiTietDatPhongAsync(
                    new ChiTietDatPhong
                    {
                        DatPhongId = createDp.Data,
                        PhongId = phongId,
                        HinhThucThue = hinhThuc,
                        DonGiaDuKien = donGia,
                        TrangThai = (int)TrangThaiChiTietDatPhongEnum.GiuPhong,
                        CurrentUser = currentUser
                    },
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!detailRes.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return detailRes;
                }

                // Neu phong dang Trong/San sang va lich nhan trong vong 24h -> danh dau DaDat tren So do phong
                if (phong.TrangThaiPhong is (int)TrangThaiPhongEnum.PhongTrong or (int)TrangThaiPhongEnum.SanSangDonKhach
                    && model.NgayNhanDuKien <= DateTime.Now.AddHours(24))
                {
                    var oldStatus = phong.TrangThaiPhong;
                    phong.TrangThaiPhong = (int)TrangThaiPhongEnum.DaDat;
                    phong.CurrentUser = currentUser;

                    var updPhong = await _phongs.UpdateItemPhongAsync(phong, tx.Transaction, tx.Connection, cancellationToken);
                    if (!updPhong.Success)
                    {
                        await tx.RollbackAsync(cancellationToken);
                        return Result<Guid>.Fail(updPhong.Code, updPhong.Message ?? "Không thể cập nhật trạng thái đặt phòng.");
                    }

                    await _lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
                        new LichSuTrangThaiPhong
                        {
                            PhongId = phongId,
                            TuTrangThai = oldStatus,
                            DenTrangThai = (int)TrangThaiPhongEnum.DaDat,
                            HanhDongNguon = "DatPhong",
                            DatPhongId = createDp.Data,
                            GhiChu = $"Giữ phòng cho phiếu {maDatPhong} ({khachTen})",
                            CurrentUser = currentUser
                        },
                        tx.Transaction,
                        tx.Connection,
                        cancellationToken);
                }

                soPhongList.Add(RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang));
            }

            if (soNguoiDuKien!.Value > totalCapacity && !model.XacNhanVuotSucChua)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(
                    400,
                    $"Số khách dự kiến ({soNguoiDuKien.Value} người) vượt quá sức chứa tiêu chuẩn của các phòng đã chọn ({totalCapacity} người).",
                    ["OVER_CAPACITY"]);
            }
        }

        if (model.TienCoc > 0)
        {
            var payRes = await _phieuTinhTiens.CreateItemThanhToanAsync(
                new ThanhToan
                {
                    DatPhongId = createDp.Data,
                    CaThuNganId = openCaId,
                    LoaiGiaoDich = (int)LoaiGiaoDichEnum.TienCoc,
                    PhuongThuc = Enum.IsDefined(typeof(PhuongThucThanhToanEnum), model.PhuongThucCoc) ? model.PhuongThucCoc : 1,
                    SoTien = model.TienCoc,
                    GhiChu = $"Tiền cọc đặt phòng {maDatPhong}",
                    NgayNghiepVu = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue),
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
        }

        var moTaDatPhong = model.DatChuaXepPhong
            ? $"chưa xếp phòng (dự kiến {(soPhongDuKien.HasValue ? $"{soPhongDuKien.Value} phòng" : "chưa rõ số phòng")}, {(soNguoiDuKien.HasValue ? $"{soNguoiDuKien.Value} khách" : "chưa rõ số khách")})"
            : string.Join(", ", soPhongList);

        await _nhatKy.GhiAsync(
            currentUser,
            "DatPhong",
            createDp.Data,
            "TaoDatPhong",
            $"Tạo đặt phòng {maDatPhong} cho khách {khachTen}: {moTaDatPhong}, cọc {model.TienCoc:#,##0}đ.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result<Guid>.Ok(createDp.Data, $"Tạo phiếu đặt phòng {maDatPhong} thành công.");
    }

    public async Task<Result> HuyAsync(
        string currentUser,
        DatPhongHuyViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền hủy đặt phòng.");
        }

        if (string.IsNullOrWhiteSpace(model.LyDoHuy))
        {
            return Result.Fail(400, "Vui lòng nhập lý do hủy đặt phòng.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var dp = await _datPhongs.GetItemDatPhongAsync(
            model.DatPhongId.ToString(),
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (dp is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phiếu đặt phòng.");
        }

        if (dp.TrangThai != (int)TrangThaiDatPhongEnum.ChoNhan)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Chỉ có thể hủy phiếu đặt phòng đang ở trạng thái Chờ nhận phòng.");
        }

        var targetTrangThai = model.TrangThaiHuy == (int)TrangThaiDatPhongEnum.KhongDen
            ? (int)TrangThaiDatPhongEnum.KhongDen
            : (int)TrangThaiDatPhongEnum.DaHuy;

        var updDp = await _datPhongs.UpdateItemDatPhongAsync(
            new DatPhong
            {
                DatPhongId = model.DatPhongId,
                TrangThai = targetTrangThai,
                LyDoHuy = model.LyDoHuy.Trim(),
                CurrentUser = currentUser
            },
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!updDp.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return updDp;
        }

        var details = await _datPhongs.GetListChiTietDatPhongAsync(
            model.DatPhongId,
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        foreach (var d in details.Where(x => x.ChiTietDatPhongId.HasValue && x.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong))
        {
            await _datPhongs.UpdateItemChiTietDatPhongAsync(
                new ChiTietDatPhong
                {
                    ChiTietDatPhongId = d.ChiTietDatPhongId,
                    TrangThai = (int)TrangThaiChiTietDatPhongEnum.DaHuy,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (d.PhongId.HasValue)
            {
                var phong = await _phongs.GetItemPhongAsync(d.PhongId.Value.ToString(), tx.Transaction, tx.Connection, cancellationToken);
                if (phong is not null && phong.TrangThaiPhong == (int)TrangThaiPhongEnum.DaDat)
                {
                    phong.TrangThaiPhong = (int)TrangThaiPhongEnum.PhongTrong;
                    phong.CurrentUser = currentUser;
                    await _phongs.UpdateItemPhongAsync(phong, tx.Transaction, tx.Connection, cancellationToken);

                    await _lichSuPhongs.CreateItemLichSuTrangThaiPhongAsync(
                        new LichSuTrangThaiPhong
                        {
                            PhongId = phong.PhongId,
                            TuTrangThai = (int)TrangThaiPhongEnum.DaDat,
                            DenTrangThai = (int)TrangThaiPhongEnum.PhongTrong,
                            HanhDongNguon = "HuyDatPhong",
                            DatPhongId = model.DatPhongId,
                            GhiChu = $"Trả phòng trống do hủy phiếu {dp.MaDatPhong}: {model.LyDoHuy.Trim()}",
                            CurrentUser = currentUser
                        },
                        tx.Transaction,
                        tx.Connection,
                        cancellationToken);
                }
            }
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "DatPhong",
            model.DatPhongId,
            "HuyDatPhong",
            $"Hủy phiếu {dp.MaDatPhong} ({dp.TenKhachHang}). Lý do: {model.LyDoHuy.Trim()}",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result.Ok($"Đã hủy phiếu đặt phòng {dp.MaDatPhong}.");
    }
}
