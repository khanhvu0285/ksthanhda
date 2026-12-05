using System.Data.Common;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.HoaDonTaiChinhs;

namespace Hotel.Services;

public sealed class HoaDonTaiChinhService : IHoaDonTaiChinhService
{
    private readonly IHoaDonTaiChinhRepository _hoaDons;
    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
    private readonly ILuuTruRepository _luuTrus;
    private readonly INhatKyService _nhatKy;
    private readonly BusinessDateProvider _businessDateProvider;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly TransactionHelper _transactionHelper;

    public HoaDonTaiChinhService(
        IHoaDonTaiChinhRepository hoaDons,
        IPhieuTinhTienRepository phieuTinhTiens,
        ILuuTruRepository luuTrus,
        INhatKyService nhatKy,
        BusinessDateProvider businessDateProvider,
        RoleScopeResolver roleScopeResolver,
        TransactionHelper transactionHelper)
    {
        _hoaDons = hoaDons;
        _phieuTinhTiens = phieuTinhTiens;
        _luuTrus = luuTrus;
        _nhatKy = nhatKy;
        _businessDateProvider = businessDateProvider;
        _roleScopeResolver = roleScopeResolver;
        _transactionHelper = transactionHelper;
    }

    public async Task<Result<HoaDonTaiChinhIndexViewModel>> GetIndexAsync(
        string currentUser,
        DateTime? tuNgay,
        DateTime? denNgay,
        int? trangThaiFilter,
        string? tuKhoa,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<HoaDonTaiChinhIndexViewModel>.Fail(403, "Bạn không có quyền xem danh sách hóa đơn tài chính.");
        }

        var items = await _hoaDons.GetListHoaDonTaiChinhAsync(tuNgay, denNgay, trangThaiFilter, tuKhoa, cancellationToken: cancellationToken);
        var activePhieuIds = items
            .Where(h => h.TrangThai == (int)TrangThaiHoaDonTaiChinhEnum.HieuLuc && h.PhieuTinhTienId.HasValue)
            .Select(h => h.PhieuTinhTienId!.Value)
            .ToHashSet();

        var allPhieus = await _phieuTinhTiens.GetListPhieuTinhTienAsync(cancellationToken: cancellationToken);
        var pendingPhieus = allPhieus
            .Where(p => p.CoXuatHoaDon && p.PhieuTinhTienId.HasValue && !activePhieuIds.Contains(p.PhieuTinhTienId.Value))
            .OrderByDescending(p => p.NgayNghiepVu)
            .ToList();

        var allForCounts = (trangThaiFilter.HasValue || tuNgay.HasValue || denNgay.HasValue || !string.IsNullOrWhiteSpace(tuKhoa))
            ? await _hoaDons.GetListHoaDonTaiChinhAsync(tuNgay, denNgay, null, tuKhoa, cancellationToken: cancellationToken)
            : items;
        var statusCounts = allForCounts
            .GroupBy(h => h.TrangThai ?? (int)TrangThaiHoaDonTaiChinhEnum.HieuLuc)
            .ToDictionary(g => g.Key, g => g.Count());

        return Result<HoaDonTaiChinhIndexViewModel>.Ok(new HoaDonTaiChinhIndexViewModel
        {
            Items = items,
            PhieuChoXuatHoaDon = pendingPhieus,
            TuNgay = tuNgay,
            DenNgay = denNgay,
            TrangThaiFilter = trangThaiFilter,
            TuKhoa = tuKhoa?.Trim(),
            TotalAllCount = allForCounts.Count,
            StatusCounts = statusCounts,
            TongTienHieuLucAll = allForCounts
                .Where(h => h.TrangThai == (int)TrangThaiHoaDonTaiChinhEnum.HieuLuc)
                .Sum(h => h.TongThanhToan)
        });
    }

    public async Task<Result<HoaDonTaiChinhDetailViewModel>> GetDetailAsync(
        string currentUser,
        Guid keyId,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<HoaDonTaiChinhDetailViewModel>.Fail(403, "Bạn không có quyền xem hóa đơn tài chính.");
        }

        if (keyId == Guid.Empty)
        {
            return Result<HoaDonTaiChinhDetailViewModel>.Fail(400, "Mã hóa đơn / phiếu tính tiền không hợp lệ.");
        }

        var hd = await _hoaDons.GetItemHoaDonTaiChinhAsync(keyId, cancellationToken: cancellationToken);
        PhieuTinhTien? phieu = null;
        if (hd?.PhieuTinhTienId is not null)
        {
            phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(hd.PhieuTinhTienId.Value, cancellationToken: cancellationToken);
        }
        else
        {
            phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(keyId, cancellationToken: cancellationToken);
            if (phieu?.PhieuTinhTienId is not null)
            {
                hd = await _hoaDons.GetItemHoaDonTaiChinhAsync(phieu.PhieuTinhTienId.Value, cancellationToken: cancellationToken);
            }
        }

        if (phieu is null || !phieu.PhieuTinhTienId.HasValue || !phieu.LuuTruId.HasValue)
        {
            return Result<HoaDonTaiChinhDetailViewModel>.Fail(404, "Không tìm thấy hóa đơn tài chính hoặc phiếu tính tiền tương ứng.");
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(phieu.LuuTruId.Value, cancellationToken: cancellationToken) ?? new LuuTru();
        var chiTiet = await _phieuTinhTiens.GetListChiTietPhieuTinhTienAsync(phieu.PhieuTinhTienId.Value, cancellationToken: cancellationToken);
        var thanhToans = await _phieuTinhTiens.GetListThanhToanAsync(phieu.PhieuTinhTienId.Value, cancellationToken: cancellationToken);

        var chuaLap = hd is null;
        if (hd is null)
        {
            var tongThanhToan = Math.Max(0m, Math.Round(phieu.TongChiPhi, 0, MidpointRounding.AwayFromZero));
            hd = new HoaDonTaiChinh
            {
                PhieuTinhTienId = phieu.PhieuTinhTienId.Value,
                LuuTruId = phieu.LuuTruId,
                SoPhong = phieu.SoPhong,
                Tang = phieu.Tang,
                TenKhachHang = phieu.TenKhachHang,
                CoXuatHoaDon = luuTru.CoXuatHoaDon,
                KyHieuMau = "1C26TKS",
                ThueSuatVat = 0m,
                GiaDaGomVat = false,
                TienTruocThue = 0m,
                TienThueVat = 0m,
                TongThanhToan = tongThanhToan,
                HinhThucThanhToanText = ResolvePaymentMethodLabel(thanhToans)
            };
        }

        return Result<HoaDonTaiChinhDetailViewModel>.Ok(new HoaDonTaiChinhDetailViewModel
        {
            HoaDon = hd,
            PhieuTinhTien = phieu,
            LuuTru = luuTru,
            ChiTiet = chiTiet,
            ThanhToans = thanhToans,
            TongTienBangChu = VietnameseNumberHelper.DocTienBangChu(hd.TongThanhToan),
            ChuaLapHoaDon = chuaLap
        });
    }

    public async Task<Result<Guid>> LuuHoaDonAsync(
        string currentUser,
        HoaDonTaiChinhSaveViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Bạn không có quyền lập hoặc cập nhật hóa đơn tài chính.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var phieu = await _phieuTinhTiens.GetItemPhieuTinhTienAsync(model.PhieuTinhTienId, tx.Transaction, tx.Connection, cancellationToken);
        if (phieu is null || !phieu.PhieuTinhTienId.HasValue || !phieu.LuuTruId.HasValue)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result<Guid>.Fail(404, "Không tìm thấy phiếu tính tiền.");
        }

        var thanhToans = await _phieuTinhTiens.GetListThanhToanAsync(phieu.PhieuTinhTienId.Value, transaction: tx.Transaction, connection: tx.Connection, cancellationToken: cancellationToken);
        var payText = string.IsNullOrWhiteSpace(model.HinhThucThanhToanText)
            ? ResolvePaymentMethodLabel(thanhToans)
            : model.HinhThucThanhToanText.Trim();

        var upsertRes = await UpsertInTransactionAsync(
            phieu.PhieuTinhTienId.Value,
            model.TenDonVi,
            model.MaSoThue,
            model.DiaChi,
            model.EmailNhan,
            phieu.TongChiPhi,
            payText,
            model.ThueSuatVat,
            model.GiaDaGomVat,
            model.KyHieuMau,
            model.GhiChu,
            currentUser,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!upsertRes.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return upsertRes;
        }

        var luuTru = await _luuTrus.GetItemLuuTruAsync(phieu.LuuTruId.Value, tx.Transaction, tx.Connection, cancellationToken);
        if (luuTru is not null && !luuTru.CoXuatHoaDon)
        {
            await _luuTrus.UpdateItemLuuTruAsync(
                new LuuTru
                {
                    LuuTruId = luuTru.LuuTruId,
                    CoXuatHoaDon = true,
                    CurrentUser = currentUser
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
        return upsertRes;
    }

    public async Task<Result> HuyHoaDonAsync(
        string currentUser,
        HoaDonTaiChinhHuyViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền hủy hóa đơn tài chính.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var hd = await _hoaDons.GetItemHoaDonTaiChinhAsync(model.HoaDonTaiChinhId, tx.Transaction, tx.Connection, cancellationToken);
        if (hd is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy biên lai.");
        }

        var res = await _hoaDons.HuyItemHoaDonTaiChinhAsync(
            model.HoaDonTaiChinhId,
            model.LyDoHuy,
            currentUser,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (!res.Success)
        {
            await tx.RollbackAsync(cancellationToken);
            return res;
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "HoaDonTaiChinh",
            model.HoaDonTaiChinhId,
            "HuyHoaDonTaiChinh",
            $"Hủy hóa đơn tài chính {hd.SoHoaDon} ({hd.TenDonVi} - MST {hd.MaSoThue}): {model.LyDoHuy.Trim()}",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return res;
    }

    public async Task<Result<Guid>> UpsertInTransactionAsync(
        Guid phieuTinhTienId,
        string? tenDonVi,
        string? maSoThue,
        string? diaChi,
        string? emailNhan,
        decimal baseTotal,
        string? hinhThucThanhToanText,
        decimal thueSuatVat,
        bool giaDaGomVat,
        string? kyHieuMau,
        string? ghiChu,
        string currentUser,
        DbTransaction transaction,
        DbConnection connection,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateCompanyInvoiceFields(tenDonVi, maSoThue, diaChi, emailNhan);
        if (validationError is not null)
        {
            return Result<Guid>.Fail(400, validationError);
        }

        var tongThanhToan = Math.Max(0m, Math.Round(baseTotal, 0, MidpointRounding.AwayFromZero));
        const decimal tienTruocThue = 0m;
        const decimal tienThueVat = 0m;
        const decimal zeroVatRate = 0m;
        var businessDate = _businessDateProvider.GetCurrentBusinessDate().ToDateTime(TimeOnly.MinValue);

        var existing = await _hoaDons.GetItemHoaDonTaiChinhAsync(phieuTinhTienId, transaction, connection, cancellationToken);
        if (existing is not null && existing.HoaDonTaiChinhId.HasValue && existing.TrangThai == (int)TrangThaiHoaDonTaiChinhEnum.HieuLuc)
        {
            var updRes = await _hoaDons.UpdateItemHoaDonTaiChinhAsync(
                new HoaDonTaiChinh
                {
                    HoaDonTaiChinhId = existing.HoaDonTaiChinhId.Value,
                    KyHieuMau = string.IsNullOrWhiteSpace(kyHieuMau) ? existing.KyHieuMau : kyHieuMau.Trim(),
                    TenDonVi = tenDonVi!.Trim(),
                    MaSoThue = maSoThue!.Trim(),
                    DiaChi = diaChi!.Trim(),
                    EmailNhan = emailNhan!.Trim(),
                    HinhThucThanhToanText = string.IsNullOrWhiteSpace(hinhThucThanhToanText) ? existing.HinhThucThanhToanText : hinhThucThanhToanText.Trim(),
                    ThueSuatVat = zeroVatRate,
                    GiaDaGomVat = false,
                    TienTruocThue = tienTruocThue,
                    TienThueVat = tienThueVat,
                    TongThanhToan = tongThanhToan,
                    GhiChu = ghiChu?.Trim(),
                    CurrentUser = currentUser
                },
                transaction,
                connection,
                cancellationToken);

            if (!updRes.Success)
            {
                return Result<Guid>.Fail(updRes.Code, updRes.Message ?? "Không thể cập nhật thông tin hóa đơn tài chính.");
            }

            await _nhatKy.GhiAsync(
                currentUser,
                "HoaDonTaiChinh",
                existing.HoaDonTaiChinhId.Value,
                "CapNhatHoaDonTaiChinh",
                $"Cập nhật thông tin xuất hóa đơn {existing.SoHoaDon}: {tenDonVi.Trim()} • MST {maSoThue.Trim()} • Email {emailNhan.Trim()}.",
                transaction: transaction,
                connection: connection,
                cancellationToken: cancellationToken);

            return Result<Guid>.Ok(existing.HoaDonTaiChinhId.Value, updRes.Message ?? "Đã cập nhật thông tin xuất hóa đơn.");
        }

        var createRes = await _hoaDons.CreateItemHoaDonTaiChinhAsync(
            new HoaDonTaiChinh
            {
                PhieuTinhTienId = phieuTinhTienId,
                KyHieuMau = string.IsNullOrWhiteSpace(kyHieuMau) ? "1C26TKS" : kyHieuMau.Trim(),
                NgayNghiepVu = businessDate,
                TenDonVi = tenDonVi!.Trim(),
                MaSoThue = maSoThue!.Trim(),
                DiaChi = diaChi!.Trim(),
                EmailNhan = emailNhan!.Trim(),
                HinhThucThanhToanText = string.IsNullOrWhiteSpace(hinhThucThanhToanText) ? "TM/CK" : hinhThucThanhToanText.Trim(),
                ThueSuatVat = zeroVatRate,
                GiaDaGomVat = false,
                TienTruocThue = tienTruocThue,
                TienThueVat = tienThueVat,
                TongThanhToan = tongThanhToan,
                GhiChu = ghiChu?.Trim(),
                CurrentUser = currentUser
            },
            transaction,
            connection,
            cancellationToken);

        if (!createRes.Success)
        {
            return createRes;
        }

        await _nhatKy.GhiAsync(
            currentUser,
            "HoaDonTaiChinh",
            createRes.Data,
            "LapHoaDonTaiChinh",
            $"Lưu thông tin xuất hóa đơn công ty: {tenDonVi.Trim()} • MST {maSoThue.Trim()} • Email {emailNhan.Trim()} ({tongThanhToan:#,##0}đ).",
            transaction: transaction,
            connection: connection,
            cancellationToken: cancellationToken);

        return createRes;
    }

    public static string? ValidateCompanyInvoiceFields(
        string? tenDonVi,
        string? maSoThue,
        string? diaChi,
        string? emailNhan)
    {
        if (string.IsNullOrWhiteSpace(tenDonVi)) return "Vui lòng nhập Tên công ty / đơn vị để xuất hóa đơn.";
        if (string.IsNullOrWhiteSpace(maSoThue)) return "Vui lòng nhập Mã số thuế công ty.";
        if (string.IsNullOrWhiteSpace(diaChi)) return "Vui lòng nhập Địa chỉ công ty.";
        if (string.IsNullOrWhiteSpace(emailNhan)) return "Vui lòng nhập Email công ty để gửi hóa đơn.";

        var mst = maSoThue.Trim();
        if (!Regex.IsMatch(mst, @"^\d{10}(\d{3}|-\d{3})?$"))
        {
            return "Mã số thuế không hợp lệ. Vui lòng nhập 10 hoặc 13 chữ số (có thể có dấu '-' trước 3 số chi nhánh).";
        }

        var email = emailNhan.Trim();
        if (!MailAddress.TryCreate(email, out var addr) || !string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase) || !email.Contains('.'))
        {
            return "Email công ty không đúng định dạng.";
        }

        return null;
    }

    public static (decimal TienTruocThue, decimal TienThueVat, decimal TongThanhToan) ComputeVatBreakdown(
        decimal baseTotal,
        decimal thueSuatVat,
        bool giaDaGomVat)
    {
        var safeBase = Math.Max(0m, Math.Round(baseTotal, 0, MidpointRounding.AwayFromZero));
        var safeVatRate = Math.Clamp(thueSuatVat, 0m, 100m);

        if (safeBase == 0m) return (0m, 0m, 0m);

        if (giaDaGomVat)
        {
            var tienTruoc = safeVatRate > 0m
                ? Math.Round(safeBase / (1m + safeVatRate / 100m), 0, MidpointRounding.AwayFromZero)
                : safeBase;
            var tienThue = Math.Max(0m, safeBase - tienTruoc);
            return (tienTruoc, tienThue, safeBase);
        }

        var thue = Math.Round(safeBase * (safeVatRate / 100m), 0, MidpointRounding.AwayFromZero);
        return (safeBase, thue, safeBase + thue);
    }

    private static string ResolvePaymentMethodLabel(IReadOnlyList<ThanhToan> thanhToans)
    {
        var methods = thanhToans
            .Where(t => t.LoaiGiaoDich == (int)LoaiGiaoDichEnum.ThuTien && t.PhuongThuc.HasValue)
            .Select(t => EnumExtensions.GetPhuongThucDescription(t.PhuongThuc))
            .Distinct()
            .ToList();

        return methods.Count > 0 ? string.Join(" / ", methods) : "TM/CK";
    }
}
