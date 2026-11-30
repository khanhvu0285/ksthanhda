using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.ViewModels.BaoCaos;

namespace Hotel.Services;

public sealed class BaoCaoService : IBaoCaoService
{
    private readonly IPhongRepository _phongs;
    private readonly ILoaiPhongRepository _loaiPhongs;
    private readonly ILuuTruRepository _luuTrus;
    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
    private readonly ICaThuNganRepository _caThuNgans;
    private readonly ICanhBaoDoiSoatRepository _canhBaos;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly BusinessDateProvider _businessDateProvider;

    public BaoCaoService(
        IPhongRepository phongs,
        ILoaiPhongRepository loaiPhongs,
        ILuuTruRepository luuTrus,
        IPhieuTinhTienRepository phieuTinhTiens,
        ICaThuNganRepository caThuNgans,
        ICanhBaoDoiSoatRepository canhBaos,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        BusinessDateProvider businessDateProvider)
    {
        _phongs = phongs;
        _loaiPhongs = loaiPhongs;
        _luuTrus = luuTrus;
        _phieuTinhTiens = phieuTinhTiens;
        _caThuNgans = caThuNgans;
        _canhBaos = canhBaos;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _businessDateProvider = businessDateProvider;
    }

    public async Task<Result<BaoCaoIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        string? tab = null,
        CancellationToken cancellationToken = default)
    {
        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        if (!roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase))
        {
            return Result<BaoCaoIndexViewModel>.Fail(403, "Chỉ Quản trị viên (Admin) mới có quyền xem Kiểm tra đột xuất & Báo cáo quản trị.");
        }

        var todayBiz = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);
        var fromDate = (tuNgay ?? todayBiz.AddDays(-6)).Date;
        var toDate = (denNgay ?? todayBiz).Date;
        if (toDate < fromDate) toDate = fromDate;
        var toDateEnd = toDate.AddDays(1).AddTicks(-1);

        var rooms = await _phongs.GetListPhongAsync(cancellationToken: cancellationToken);
        var loaiPhongs = await _loaiPhongs.GetListLoaiPhongAsync(cancellationToken: cancellationToken);
        var stays = await _luuTrus.GetListLuuTruAsync(cancellationToken: cancellationToken);
        var phieuTinhTiens = await _phieuTinhTiens.GetListPhieuTinhTienAsync(cancellationToken: cancellationToken);
        var chiTietPhieuTinhTiens = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(cancellationToken: cancellationToken);
        var thanhToans = await _phieuTinhTiens.GetListThanhToanAsync(cancellationToken: cancellationToken);
        var phanBoCocs = await _phieuTinhTiens.GetListPhanBoCocAsync(cancellationToken: cancellationToken);
        var caThuNgans = await _caThuNgans.GetListCaThuNganAsync(cancellationToken: cancellationToken);
        var openAlerts = await _canhBaos.GetListCanhBaoDoiSoatAsync(
            trangThai: (int)TrangThaiCanhBaoEnum.DangMo,
            cancellationToken: cancellationToken);

        var loaiMap = loaiPhongs
            .Where(l => l.LoaiPhongId.HasValue)
            .ToDictionary(l => l.LoaiPhongId!.Value);

        var phieuByLuuTru = phieuTinhTiens
            .Where(f => f.LuuTruId.HasValue)
            .GroupBy(f => f.LuuTruId!.Value)
            .ToDictionary(g => g.Key, g => g.First());

        var phieuMap = phieuTinhTiens
            .Where(f => f.PhieuTinhTienId.HasValue)
            .ToDictionary(f => f.PhieuTinhTienId!.Value);

        var activeStayByPhong = stays
            .Where(s => s.PhongId.HasValue && s.TrangThai == (int)TrangThaiLuuTruEnum.DangO)
            .GroupBy(s => s.PhongId!.Value)
            .ToDictionary(g => g.Key, g => g.First());

        var openAlertCountByPhong = openAlerts
            .Where(a => a.PhongId.HasValue)
            .GroupBy(a => a.PhongId!.Value)
            .ToDictionary(g => g.Key, g => g.Count());

        // Tab 1: Kiem tra dot xuat tat ca cac phong hoat dong
        var nowLocal = DateTime.Now;
        var spotCheckRooms = new List<KiemTraDotXuatPhongItem>();
        foreach (var room in rooms
                     .Where(r => r.PhongId.HasValue && r.TrangThaiPhong != (int)TrangThaiPhongEnum.NgungSuDung)
                     .OrderBy(r => r.Tang ?? 0)
                     .ThenBy(r => r.SoPhong))
        {
            var pid = room.PhongId!.Value;
            loaiMap.TryGetValue(room.LoaiPhongId ?? Guid.Empty, out var lp);
            activeStayByPhong.TryGetValue(pid, out var stay);

            Models.Entities.PhieuTinhTien? phieu = null;
            if (stay?.LuuTruId is Guid ltId)
            {
                phieuByLuuTru.TryGetValue(ltId, out phieu);
            }

            openAlertCountByPhong.TryGetValue(pid, out var alertCnt);
            var isOccupied = room.TrangThaiPhong == (int)TrangThaiPhongEnum.DangCoKhach;
            var hasStay = stay is not null;
            var overdue = hasStay && stay!.GioTraDuKien.HasValue && stay.GioTraDuKien.Value < nowLocal;
            var mismatch = alertCnt > 0 || (isOccupied && !hasStay) || (!isOccupied && hasStay);

            spotCheckRooms.Add(new KiemTraDotXuatPhongItem
            {
                PhongId = pid,
                SoPhong = room.SoPhong ?? string.Empty,
                Tang = room.Tang ?? 0,
                TenLoaiPhong = lp?.TenLoaiPhong ?? room.TenLoaiPhong ?? "Tiêu chuẩn",
                TrangThaiPhong = room.TrangThaiPhong ?? 0,
                LuuTruId = stay?.LuuTruId,
                PhieuTinhTienId = phieu?.PhieuTinhTienId,
                TenKhachDaiDien = stay?.TenKhachHang,
                SoKhachThucTe = stay?.SoNguoiO ?? 0,
                SucChuaToiDa = lp?.SoKhachToiDa is > 0 ? lp.SoKhachToiDa.Value : 2,
                GioNhanPhong = stay?.GioNhanPhong,
                GioTraDuKien = stay?.GioTraDuKien,
                CoXuatHoaDon = stay?.CoXuatHoaDon ?? false,
                TongChiPhi = phieu?.TongChiPhi ?? 0m,
                TongDaThu = phieu?.TongDaThu ?? 0m,
                ConNo = phieu?.ConNo ?? 0m,
                SoCanhBaoDangMo = alertCnt,
                QuaGioTra = overdue,
                BatThuongDoiSoat = mismatch
            });
        }

        // Tab 2: Doanh thu & Thanh toan theo ky
        var linesInPeriod = chiTietPhieuTinhTiens
            .Where(c =>
            {
                var dt = c.NgayNghiepVu ?? c.CreateDate;
                return dt.HasValue && dt.Value >= fromDate && dt.Value <= toDateEnd;
            })
            .ToList();

        var doanhThuTheoLoais = Enum.GetValues<LoaiDongPhieuTinhTienEnum>()
            .Select(loai =>
            {
                var matched = linesInPeriod.Where(l => l.LoaiDong == (int)loai).ToList();
                return new DoanhThuTheoLoaiItem
                {
                    LoaiDong = (int)loai,
                    TenLoai = loai.GetDescription(),
                    SoDong = matched.Count,
                    TongTien = matched.Sum(x => x.ThanhTien ?? 0m)
                };
            })
            .ToList();

        var paymentsInPeriod = thanhToans
            .Where(p =>
            {
                var dt = p.NgayNghiepVu ?? p.CreateDate;
                return dt.HasValue && dt.Value >= fromDate && dt.Value <= toDateEnd;
            })
            .ToList();

        var thanhToanTheoPhuongThucs = Enum.GetValues<PhuongThucThanhToanEnum>()
            .Select(pt =>
            {
                var matched = paymentsInPeriod.Where(p => p.PhuongThuc == (int)pt).ToList();
                var thu = matched
                    .Where(p => p.LoaiGiaoDich is (int)LoaiGiaoDichEnum.ThuTien or (int)LoaiGiaoDichEnum.TienCoc)
                    .Sum(p => p.SoTien ?? 0m);
                var hoan = matched
                    .Where(p => p.LoaiGiaoDich == (int)LoaiGiaoDichEnum.HoanTien)
                    .Sum(p => p.SoTien ?? 0m);
                return new ThanhToanTheoPhuongThucItem
                {
                    PhuongThuc = (int)pt,
                    TenPhuongThuc = pt.GetDescription(),
                    TongThu = thu,
                    TongHoan = hoan
                };
            })
            .ToList();

        var cocAllocatedInPeriod = phanBoCocs
            .Where(c => c.CreateDate.HasValue && c.CreateDate.Value >= fromDate && c.CreateDate.Value <= toDateEnd)
            .Sum(c => c.SoTien ?? 0m);

        var caReport = caThuNgans
            .Where(c => c.ThoiGianMo.HasValue && c.ThoiGianMo.Value >= fromDate && c.ThoiGianMo.Value <= toDateEnd)
            .OrderByDescending(c => c.ThoiGianMo)
            .Select(c => new BaoCaoCaThuNganItem
            {
                CaThuNganId = c.CaThuNganId ?? Guid.Empty,
                NguoiDung = c.NguoiDung ?? string.Empty,
                ThoiGianMo = c.ThoiGianMo,
                ThoiGianDong = c.ThoiGianDong,
                TrangThai = c.TrangThai ?? (int)TrangThaiCaThuNganEnum.DangMo,
                TienDauCa = c.TienDauCa ?? 0m,
                TienMatDuKien = c.TienMatDuKien ?? 0m,
                TienMatThucTe = c.TienMatThucTe ?? 0m,
                ChenhLech = c.ChenhLech ?? 0m
            })
            .ToList();

        // Tab 3: Chong that thoat
        var staysInPeriod = stays
            .Where(s => s.TrangThai != (int)TrangThaiLuuTruEnum.DaHuy
                        && s.GioNhanPhong.HasValue
                        && s.GioNhanPhong.Value >= fromDate
                        && s.GioNhanPhong.Value <= toDateEnd)
            .OrderByDescending(s => s.GioNhanPhong)
            .ToList();

        var luuTruKhongHoaDons = staysInPeriod
            .Where(s => !s.CoXuatHoaDon && s.LuuTruId.HasValue)
            .Select(s =>
            {
                phieuByLuuTru.TryGetValue(s.LuuTruId!.Value, out var f);
                return new LuuTruKhongHoaDonItem
                {
                    LuuTruId = s.LuuTruId!.Value,
                    PhieuTinhTienId = f?.PhieuTinhTienId,
                    SoPhong = s.SoPhong ?? string.Empty,
                    Tang = s.Tang,
                    TenKhachHang = s.TenKhachHang ?? string.Empty,
                    GioNhanPhong = s.GioNhanPhong,
                    GioTraThucTe = s.GioTraThucTe,
                    TrangThai = s.TrangThai ?? 0,
                    TongChiPhi = f?.TongChiPhi ?? 0m,
                    TongDaThu = f?.TongDaThu ?? 0m,
                    ConNo = f?.ConNo ?? 0m
                };
            })
            .ToList();

        var dieuChinhPhieuTinhTiens = linesInPeriod
            .Where(l => l.LoaiDong is (int)LoaiDongPhieuTinhTienEnum.GiamGia or (int)LoaiDongPhieuTinhTienEnum.DieuChinh)
            .OrderByDescending(l => l.CreateDate)
            .Select(l =>
            {
                phieuMap.TryGetValue(l.PhieuTinhTienId ?? Guid.Empty, out var f);
                return new DieuChinhPhieuTinhTienItem
                {
                    PhieuTinhTienId = l.PhieuTinhTienId ?? Guid.Empty,
                    SoPhong = f?.SoPhong ?? "---",
                    Tang = f?.Tang,
                    TenKhachHang = f?.TenKhachHang ?? "---",
                    LoaiDong = l.LoaiDong ?? 0,
                    DienGiai = l.DienGiai ?? string.Empty,
                    ThanhTien = l.ThanhTien ?? 0m,
                    LyDoDieuChinh = l.LyDoDieuChinh,
                    CreateBy = l.CreateBy,
                    CreateDate = l.CreateDate
                };
            })
            .ToList();

        return Result<BaoCaoIndexViewModel>.Ok(new BaoCaoIndexViewModel
        {
            TuNgay = fromDate,
            DenNgay = toDate,
            Tab = string.IsNullOrWhiteSpace(tab) ? "spotcheck" : tab.Trim().ToLowerInvariant(),
            TongDoanhThuKy = linesInPeriod.Sum(x => x.ThanhTien ?? 0m),
            TongThucThuKy = thanhToanTheoPhuongThucs.Sum(x => x.ThucThu),
            TongHoanTienKy = thanhToanTheoPhuongThucs.Sum(x => x.TongHoan),
            TongCongNoHienTai = phieuTinhTiens.Where(f => f.ConNo > 0).Sum(f => f.ConNo),
            TongTienMatKhauTruCocKy = cocAllocatedInPeriod,
            TongLuotCheckInKy = staysInPeriod.Count,
            TongLuotKhongHoaDonKy = luuTruKhongHoaDons.Count,
            TongCanhBaoDangMo = openAlerts.Count,
            SpotCheckRooms = spotCheckRooms,
            DoanhThuTheoLoais = doanhThuTheoLoais,
            ThanhToanTheoPhuongThucs = thanhToanTheoPhuongThucs,
            CaThuNgans = caReport,
            LuuTruKhongHoaDons = luuTruKhongHoaDons,
            DieuChinhPhieuTinhTiens = dieuChinhPhieuTinhTiens,
            OpenAlerts = openAlerts
        });
    }
}
