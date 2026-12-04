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
            && (!model.SoPhongDuKien.HasValue || model.SoPhongDuKien.Value < 1))
        {
            return Result<Guid>.Fail(400, "Vui lòng nhập số phòng dự kiến (>= 1) khi đặt chưa xếp phòng ước chừng.");
        }

        if (model.NgayTraDuKien <= model.NgayNhanDuKien)
        {
            return Result<Guid>.Fail(400, "Ngày trả dự kiến phải sau ngày nhận dự kiến.");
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

        var hotelNow = _businessDateProvider.GetLocalNow();

        if (!model.DatChuaXepPhong && phongIds.Count > 0)
        {
            var lockRes = await BookingRoomReconciler.AcquireRoomLocksAsync(
                phongIds,
                tx.Transaction,
                tx.Connection,
                cancellationToken);
            if (!lockRes.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<Guid>.Fail(lockRes.Code, lockRes.Message ?? "Phòng đang được xử lý đồng thời.");
            }
        }

        var quota = await BookingRoomReconciler.GetWindowQuotaAsync(
            model.NgayNhanDuKien,
            model.NgayTraDuKien,
            hinhThuc,
            null,
            hotelNow,
            _datPhongs,
            _phongs,
            _loaiPhongs,
            _luuTrus,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        var requestedQuota = model.DatChuaXepPhong ? (model.SoPhongDuKien ?? 1) : phongIds.Count;
        var impactWarning = BookingRoomReconciler.BuildImpactWarning(quota, requestedQuota);
        var quotaWarningNote = string.IsNullOrWhiteSpace(impactWarning) ? string.Empty : $" (Cảnh báo: {impactWarning})";

        if (model.DatChuaXepPhong)
        {
            // Đặt ước chừng: không gán hay khóa phòng cụ thể trước ngày nhận — chỉ giữ suất lịch theo số lượng dự kiến.
            phongIds = [];
        }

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
                LaDatUocChung = model.DatChuaXepPhong,
                UocChungDaChot = !model.DatChuaXepPhong,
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
        if (phongIds.Count > 0)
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
                            GhiChu = model.DatChuaXepPhong
                                ? $"Khóa trước (ước chừng) cho phiếu {maDatPhong} ({khachTen})"
                                : $"Giữ phòng cho phiếu {maDatPhong} ({khachTen})",
                            CurrentUser = currentUser
                        },
                        tx.Transaction,
                        tx.Connection,
                        cancellationToken);
                }

                soPhongList.Add(RoomDisplayHelper.FormatRoom(phong.SoPhong, phong.Tang));
            }

            if (!model.DatChuaXepPhong
                && soNguoiDuKien.HasValue
                && soNguoiDuKien.Value > totalCapacity
                && !model.XacNhanVuotSucChua)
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
            ? $"chưa xếp phòng — xếp lịch giữ {(soPhongDuKien.HasValue ? $"{soPhongDuKien.Value} phòng" : "chưa rõ số phòng")}{(soNguoiDuKien.HasValue ? $", {soNguoiDuKien.Value} khách" : string.Empty)}"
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

        if (!string.IsNullOrWhiteSpace(impactWarning))
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "DatPhong",
                createDp.Data,
                model.XacNhanBoQuaCanhBao ? "XacNhanBoQuaCanhBao" : "CanhBaoVuotQuyPhong",
                $"[DatPhongId={createDp.Data}] {maDatPhong} ({khachTen}, cần {requestedQuota} phòng, khung {model.NgayNhanDuKien:HH:mm dd/MM}–{model.NgayTraDuKien:HH:mm dd/MM}): {impactWarning}",
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
        var msg = (model.DatChuaXepPhong
            ? $"Tạo phiếu đặt phòng {maDatPhong} thành công (đã xếp lịch giữ {(soPhongDuKien.HasValue ? $"{soPhongDuKien.Value} phòng" : "1 phòng")} — chọn phòng thực tế khi khách nhận phòng)."
            : $"Tạo phiếu đặt phòng {maDatPhong} thành công.") + quotaWarningNote;
        return Result<Guid>.Ok(createDp.Data, msg);
    }

    public async Task<Result<WindowQuotaSummaryViewModel>> GetWindowQuotaAsync(
        string currentUser,
        DateTime ngayNhan,
        DateTime ngayTra,
        int hinhThucThue = 3,
        Guid? excludeDatPhongId = null,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<WindowQuotaSummaryViewModel>.Fail(403, "Bạn không có quyền truy cập đặt phòng.");
        }

        if (ngayTra <= ngayNhan)
        {
            ngayTra = BookingRoomReconciler.ComputeSuggestedCheckout(
                ngayNhan,
                hinhThucThue,
                _businessDateProvider.BusinessDayStartHour);
        }

        var quota = await BookingRoomReconciler.GetWindowQuotaAsync(
            ngayNhan,
            ngayTra,
            hinhThucThue,
            excludeDatPhongId,
            _businessDateProvider.GetLocalNow(),
            _datPhongs,
            _phongs,
            _loaiPhongs,
            _luuTrus,
            cancellationToken: cancellationToken);

        return Result<WindowQuotaSummaryViewModel>.Ok(quota);
    }

    public async Task<Result<DatPhongPickRoomDataViewModel>> GetPickRoomDataAsync(
        string currentUser,
        Guid datPhongId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<DatPhongPickRoomDataViewModel>.Fail(403, "Bạn không có quyền truy cập đặt phòng.");
        }

        if (datPhongId == Guid.Empty)
        {
            return Result<DatPhongPickRoomDataViewModel>.Fail(400, "Phiếu đặt phòng không hợp lệ.");
        }

        var dp = await _datPhongs.GetItemDatPhongAsync(datPhongId.ToString(), cancellationToken: cancellationToken);
        if (dp is null || !dp.DatPhongId.HasValue)
        {
            return Result<DatPhongPickRoomDataViewModel>.Fail(404, "Không tìm thấy phiếu đặt phòng.");
        }

        if (dp.TrangThai is not ((int)TrangThaiDatPhongEnum.ChoNhan or (int)TrangThaiDatPhongEnum.DaNhan))
        {
            return Result<DatPhongPickRoomDataViewModel>.Fail(400, "Phiếu đặt phòng không còn ở trạng thái Chờ nhận hoặc Đã nhận.");
        }

        var details = await _datPhongs.GetListChiTietDatPhongAsync(datPhongId, cancellationToken: cancellationToken);
        var checkedInCount = details.Count(d => d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.DaCheckIn);
        var heldByThis = details
            .Where(d => d.TrangThai == (int)TrangThaiChiTietDatPhongEnum.GiuPhong && d.PhongId.HasValue)
            .GroupBy(d => d.PhongId!.Value)
            .ToDictionary(g => g.Key, g => g.First());

        var rooms = await _phongs.GetListPhongAsync(cancellationToken: cancellationToken);
        var loaiPhongs = await _loaiPhongs.GetListLoaiPhongAsync(cancellationToken: cancellationToken);
        var loaiMap = loaiPhongs.Where(l => l.LoaiPhongId.HasValue).ToDictionary(l => l.LoaiPhongId!.Value);
        var activeStays = await _luuTrus.GetListLuuTruAsync(trangThai: (int)TrangThaiLuuTruEnum.DangO, cancellationToken: cancellationToken);
        var busyStayRoomIds = activeStays.Where(s => s.PhongId.HasValue).Select(s => s.PhongId!.Value).ToHashSet();

        var hotelNow = _businessDateProvider.GetLocalNow();
        var windowStart = dp.GioHenMoi ?? dp.NgayNhanDuKien ?? hotelNow;
        var windowEnd = dp.NgayTraDuKien ?? windowStart.AddDays(1);
        var pickQuota = await BookingRoomReconciler.GetWindowQuotaAsync(
            windowStart,
            windowEnd,
            dp.HinhThucThueDuKien is 1 or 2 or 3 ? dp.HinhThucThueDuKien.Value : (int)HinhThucThueEnum.TheoNgay,
            dp.DatPhongId,
            hotelNow,
            _datPhongs,
            _phongs,
            _loaiPhongs,
            _luuTrus,
            cancellationToken: cancellationToken);
        var dateAvailableRoomIds = pickQuota.SpecificAvailableRooms.Select(r => r.PhongId).ToHashSet();

        var pickItems = new List<DatPhongPickRoomItemViewModel>();
        foreach (var p in rooms)
        {
            if (!p.PhongId.HasValue) continue;
            if (p.TrangThaiPhong is (int)TrangThaiPhongEnum.DangBaoTri or (int)TrangThaiPhongEnum.NgungSuDung) continue;

            var pid = p.PhongId.Value;
            var isLockedForThis = heldByThis.TryGetValue(pid, out var heldDetail);
            var isCurrentlyReady = p.TrangThaiPhong is (int)TrangThaiPhongEnum.PhongTrong or (int)TrangThaiPhongEnum.SanSangDonKhach;
            var isDateAvailable = dateAvailableRoomIds.Contains(pid);

            if (!isLockedForThis)
            {
                if (!isCurrentlyReady || busyStayRoomIds.Contains(pid) || !isDateAvailable)
                {
                    continue;
                }
            }

            var isReadyForCheckIn = !busyStayRoomIds.Contains(pid)
                && (isLockedForThis
                    ? p.TrangThaiPhong is (int)TrangThaiPhongEnum.DaDat or (int)TrangThaiPhongEnum.PhongTrong or (int)TrangThaiPhongEnum.SanSangDonKhach
                    : isCurrentlyReady && isDateAvailable);

            loaiMap.TryGetValue(p.LoaiPhongId ?? Guid.Empty, out var lp);
            pickItems.Add(new DatPhongPickRoomItemViewModel
            {
                PhongId = pid,
                ChiTietDatPhongId = heldDetail?.ChiTietDatPhongId,
                SoPhong = p.SoPhong ?? string.Empty,
                Tang = p.Tang ?? 0,
                TenLoaiPhong = lp?.TenLoaiPhong ?? p.TenLoaiPhong ?? "Phòng tiêu chuẩn",
                TrangThaiPhong = p.TrangThaiPhong ?? (int)TrangThaiPhongEnum.PhongTrong,
                TrangThaiText = EnumExtensions.GetTrangThaiPhongDescription(p.TrangThaiPhong),
                SoKhachToiDa = lp?.SoKhachToiDa is > 0 ? lp.SoKhachToiDa.Value : 2,
                GiaGio = lp?.GiaGio ?? 0m,
                GiaQuaDem = lp?.GiaQuaDem ?? 0m,
                GiaNgay = lp?.GiaNgay ?? 0m,
                IsLockedForThisBooking = isLockedForThis,
                IsReadyForCheckIn = isReadyForCheckIn
            });
        }

        var ordered = pickItems
            .OrderBy(r => r.IsLockedForThisBooking ? 0 : 1)
            .ThenBy(r => r.IsReadyForCheckIn ? 0 : 1)
            .ThenBy(r => r.TrangThaiPhong == (int)TrangThaiPhongEnum.SanSangDonKhach ? 0 : 1)
            .ThenBy(r => r.Tang)
            .ThenBy(r => r.SoPhong)
            .ToList();

        return Result<DatPhongPickRoomDataViewModel>.Ok(new DatPhongPickRoomDataViewModel
        {
            DatPhongId = dp.DatPhongId.Value,
            MaDatPhong = dp.MaDatPhong ?? string.Empty,
            TenKhachHang = dp.TenKhachHang ?? string.Empty,
            SoDienThoai = dp.SoDienThoai,
            HinhThucThueDuKien = dp.HinhThucThueDuKien is 1 or 2 or 3 ? dp.HinhThucThueDuKien.Value : (int)HinhThucThueEnum.TheoNgay,
            NgayNhanDuKien = dp.GioHenMoi ?? dp.NgayNhanDuKien ?? hotelNow,
            NgayTraDuKien = dp.NgayTraDuKien ?? hotelNow.AddDays(1),
            TongTienCoc = dp.TongTienCoc ?? 0m,
            SoPhongDuKien = dp.SoPhongDuKien,
            SoNguoiDuKien = dp.SoNguoiDuKien,
            SoPhongThucTe = dp.SoPhongThucTe,
            LaDatUocChung = dp.LaDatUocChung == true,
            UocChungDaChot = dp.UocChungDaChot == true,
            CheckedInCount = checkedInCount,
            HeldCount = heldByThis.Count,
            Rooms = ordered
        });
    }

    public async Task<Result> UpdateEstimateAsync(
        string currentUser,
        DatPhongUpdateEstimateViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền điều chỉnh phiếu đặt phòng.");
        }

        if (model.DatPhongId == Guid.Empty || model.SoPhongDuKien < 1)
        {
            return Result.Fail(400, "Số phòng dự kiến phải từ 1 trở lên.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        var dp = await _datPhongs.GetItemDatPhongAsync(model.DatPhongId.ToString(), tx.Transaction, tx.Connection, cancellationToken);
        if (dp is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phiếu đặt phòng.");
        }

        if (dp.TrangThai != (int)TrangThaiDatPhongEnum.ChoNhan)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Chỉ có thể sửa số phòng giữ chỗ khi phiếu đang Chờ nhận phòng.");
        }

        if (dp.UocChungDaChot == true)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Phiếu giữ chỗ đã chốt phòng thực tế, không thể sửa số lượng giữ chỗ.");
        }

        var oldCount = dp.SoPhongDuKien ?? 0;
        var hotelNow = _businessDateProvider.GetLocalNow();
        var quota = await BookingRoomReconciler.GetWindowQuotaAsync(
            dp.GioHenMoi ?? dp.NgayNhanDuKien ?? hotelNow,
            dp.NgayTraDuKien ?? hotelNow.AddDays(1),
            dp.HinhThucThueDuKien is 1 or 2 or 3 ? dp.HinhThucThueDuKien.Value : (int)HinhThucThueEnum.TheoNgay,
            dp.DatPhongId,
            hotelNow,
            _datPhongs,
            _phongs,
            _loaiPhongs,
            _luuTrus,
            tx.Transaction,
            tx.Connection,
            cancellationToken);
        var impactWarning = BookingRoomReconciler.BuildImpactWarning(quota, model.SoPhongDuKien);
        var upd = await _datPhongs.UpdateItemDatPhongAsync(
            new DatPhong
            {
                DatPhongId = model.DatPhongId,
                SoPhongDuKien = model.SoPhongDuKien,
                SoNguoiDuKien = model.SoNguoiDuKien,
                GhiChu = string.IsNullOrWhiteSpace(model.GhiChu) ? null : model.GhiChu.Trim(),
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
            "DatPhong",
            model.DatPhongId,
            "DieuChinhGiuCho",
            $"[DatPhongId={model.DatPhongId}] Cập nhật số phòng giữ chỗ {dp.MaDatPhong} ({dp.TenKhachHang}): {oldCount} → {model.SoPhongDuKien} phòng.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        if (!string.IsNullOrWhiteSpace(impactWarning))
        {
            await _nhatKy.GhiAsync(
                currentUser,
                "DatPhong",
                model.DatPhongId,
                "CanhBaoVuotQuyPhong",
                $"[DatPhongId={model.DatPhongId}] Giữ chỗ {dp.MaDatPhong} tăng lên {model.SoPhongDuKien} phòng vượt quỹ: {impactWarning}",
                transaction: tx.Transaction,
                connection: tx.Connection,
                cancellationToken: cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
        var warningSuffix = string.IsNullOrWhiteSpace(impactWarning) ? string.Empty : $" Cảnh báo: {impactWarning}";
        return Result.Ok($"Đã cập nhật số lượng phòng giữ chỗ phiếu {dp.MaDatPhong} thành {model.SoPhongDuKien} phòng.{warningSuffix}");
    }

    public async Task<Result> AdjustRoomsAsync(
        string currentUser,
        DatPhongAdjustRoomsViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền điều chỉnh phiếu đặt phòng.");
        }

        if (model.DatPhongId == Guid.Empty)
        {
            return Result.Fail(400, "Phiếu đặt phòng không hợp lệ.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var dp = await _datPhongs.GetItemDatPhongAsync(model.DatPhongId.ToString(), tx.Transaction, tx.Connection, cancellationToken);
        if (dp is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy phiếu đặt phòng.");
        }

        if (dp.TrangThai is not ((int)TrangThaiDatPhongEnum.ChoNhan or (int)TrangThaiDatPhongEnum.DaNhan))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Chỉ có thể điều chỉnh phòng cho phiếu đang Chờ nhận hoặc Đã nhận.");
        }

        if (dp.LaDatUocChung == true && dp.UocChungDaChot != true)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(400, "Phiếu giữ chỗ không gán trước phòng cụ thể. Vui lòng dùng 'Sửa số phòng' trước ngày nhận hoặc bấm 'Chọn phòng & Nhận' khi khách đến.");
        }

        var recRes = await BookingRoomReconciler.ReconcileForCheckInAsync(
            dp,
            model.PhongIds ?? [],
            model.SoNguoiDuKien,
            finalizeEstimate: false,
            lockNewRoomsWithin24h: true,
            _businessDateProvider.GetLocalNow(),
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
            return Result.Fail(recRes.Code, recRes.Message ?? "Không thể điều chỉnh danh sách phòng.");
        }

        var totalAfter = recRes.Data.CheckedInCount + recRes.Data.SelectedHeldDetails.Count;
        await _nhatKy.GhiAsync(
            currentUser,
            "DatPhong",
            dp.DatPhongId,
            "DieuChinhPhong",
            $"Điều chỉnh số lượng/danh sách phòng phiếu {dp.MaDatPhong}: tổng {totalAfter} phòng (thêm: {(recRes.Data.AddedRooms.Count > 0 ? string.Join(", ", recRes.Data.AddedRooms) : "không")}, trả: {(recRes.Data.ReleasedRooms.Count > 0 ? string.Join(", ", recRes.Data.ReleasedRooms) : "không")}).",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result.Ok($"Đã cập nhật danh sách phòng cho phiếu {dp.MaDatPhong} ({totalAfter} phòng).");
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
                UocChungDaChot = true,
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

        var isNoShow = targetTrangThai == (int)TrangThaiDatPhongEnum.KhongDen;
        await _nhatKy.GhiAsync(
            currentUser,
            "DatPhong",
            model.DatPhongId,
            "HuyDatPhong",
            $"[DatPhongId={model.DatPhongId}] {(isNoShow ? "Đánh dấu khách không đến" : "Hủy phiếu")} {dp.MaDatPhong} ({dp.TenKhachHang}). Lý do: {model.LyDoHuy.Trim()}",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result.Ok(isNoShow
            ? $"Đã đánh dấu khách không đến cho phiếu {dp.MaDatPhong} và giải phóng suất giữ chỗ."
            : $"Đã hủy phiếu đặt phòng {dp.MaDatPhong}.");
    }
}
