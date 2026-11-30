using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.CaThuNgans;

namespace Hotel.Services;

public sealed class CaThuNganService : ICaThuNganService
{
    private readonly ICaThuNganRepository _caThuNgans;
    private readonly IPhieuTinhTienRepository _phieuTinhTiens;
    private readonly INhatKyService _nhatKy;
    private readonly IUserAccountRepository _userAccounts;
    private readonly CurrentUserRoleCache _roleCache;
    private readonly RoleScopeResolver _roleScopeResolver;
    private readonly TransactionHelper _transactionHelper;

    public CaThuNganService(
        ICaThuNganRepository caThuNgans,
        IPhieuTinhTienRepository phieuTinhTiens,
        INhatKyService nhatKy,
        IUserAccountRepository userAccounts,
        CurrentUserRoleCache roleCache,
        RoleScopeResolver roleScopeResolver,
        TransactionHelper transactionHelper)
    {
        _caThuNgans = caThuNgans;
        _phieuTinhTiens = phieuTinhTiens;
        _nhatKy = nhatKy;
        _userAccounts = userAccounts;
        _roleCache = roleCache;
        _roleScopeResolver = roleScopeResolver;
        _transactionHelper = transactionHelper;
    }

    public async Task<Result<CaThuNganIndexViewModel>> GetIndexAsync(
        string currentUser,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<CaThuNganIndexViewModel>.Fail(403, "Bạn không có quyền truy cập ca thu ngân.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase);

        var openShifts = await _caThuNgans.GetListCaThuNganAsync(
            currentUser,
            (int)TrangThaiCaThuNganEnum.DangMo,
            cancellationToken: cancellationToken);
        var myOpenShift = openShifts.FirstOrDefault();

        var payments = await _phieuTinhTiens.GetListThanhToanAsync(cancellationToken: cancellationToken);

        decimal tienMatPhatSinh = 0m;
        decimal chuyenKhoanPhatSinh = 0m;
        if (myOpenShift?.CaThuNganId is not null)
        {
            var shiftPayments = payments
                .Where(p => p.CaThuNganId == myOpenShift.CaThuNganId.Value)
                .ToList();

            tienMatPhatSinh = SumPhatSinh(shiftPayments, PhuongThucThanhToanEnum.TienMat);
            chuyenKhoanPhatSinh = SumPhatSinh(shiftPayments, PhuongThucThanhToanEnum.ChuyenKhoan);
        }

        var chuyenKhoanTheoCa = payments
            .Where(p => p.CaThuNganId.HasValue
                && p.PhuongThuc == (int)PhuongThucThanhToanEnum.ChuyenKhoan)
            .GroupBy(p => p.CaThuNganId!.Value)
            .ToDictionary(
                g => g.Key,
                g => SumPhatSinh(g, PhuongThucThanhToanEnum.ChuyenKhoan));

        var tienMatTheoCa = payments
            .Where(p => p.CaThuNganId.HasValue
                && p.PhuongThuc == (int)PhuongThucThanhToanEnum.TienMat)
            .GroupBy(p => p.CaThuNganId!.Value)
            .ToDictionary(
                g => g.Key,
                g => SumPhatSinh(g, PhuongThucThanhToanEnum.TienMat));

        var list = await _caThuNgans.GetListCaThuNganAsync(
            isAdmin ? null : currentUser,
            null,
            cancellationToken: cancellationToken);

        return Result<CaThuNganIndexViewModel>.Ok(new CaThuNganIndexViewModel
        {
            CaDangMoCuaToi = myOpenShift,
            TienMatPhatSinhTrongCa = tienMatPhatSinh,
            ChuyenKhoanPhatSinhTrongCa = chuyenKhoanPhatSinh,
            TienMatTheoCa = tienMatTheoCa,
            ChuyenKhoanTheoCa = chuyenKhoanTheoCa,
            DanhSachCa = list,
            CoQuyenXemTatCa = isAdmin,
            MoCaForm = new MoCaViewModel()
        });
    }

    public async Task<Result<Guid>> MoCaAsync(
        string currentUser,
        MoCaViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result<Guid>.Fail(403, "Bạn không có quyền mở ca thu ngân.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var res = await _caThuNgans.CreateItemCaThuNganAsync(
            new CaThuNgan
            {
                NguoiDung = currentUser,
                TienDauCa = model.TienDauCa,
                GhiChu = model.GhiChu,
                CurrentUser = currentUser
            },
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
            "CaThuNgan",
            res.Data,
            "MoCaThuNgan",
            $"Nhân viên {currentUser} mở ca thu ngân với quỹ đầu ca {model.TienDauCa:#,##0}đ.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return res;
    }

    public async Task<Result> DongCaAsync(
        string currentUser,
        DongCaViewModel model,
        CancellationToken cancellationToken = default)
    {
        var scope = await _roleScopeResolver.ResolveAsync(currentUser, cancellationToken);
        if (scope != DataScope.All)
        {
            return Result.Fail(403, "Bạn không có quyền đóng ca thu ngân.");
        }

        var roles = await _roleCache.GetAsync(currentUser, _userAccounts, cancellationToken);
        var isAdmin = roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase);

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);

        var existing = await _caThuNgans.GetItemCaThuNganAsync(
            model.CaThuNganId,
            tx.Transaction,
            tx.Connection,
            cancellationToken);

        if (existing is null)
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(404, "Không tìm thấy ca thu ngân.");
        }

        if (!isAdmin && !string.Equals(existing.NguoiDung, currentUser, StringComparison.OrdinalIgnoreCase))
        {
            await tx.RollbackAsync(cancellationToken);
            return Result.Fail(403, "Bạn không thể đóng ca thu ngân của nhân viên khác.");
        }

        var res = await _caThuNgans.UpdateItemCaThuNganAsync(
            new CaThuNgan
            {
                CaThuNganId = model.CaThuNganId,
                TienMatThucTe = model.TienMatThucTe,
                GhiChu = model.GhiChu,
                CurrentUser = currentUser
            },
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
            "CaThuNgan",
            model.CaThuNganId,
            "DongCaThuNgan",
            $"Đóng ca thu ngân của {existing.NguoiDung} với tiền mặt thực tế {model.TienMatThucTe:#,##0}đ.",
            transaction: tx.Transaction,
            connection: tx.Connection,
            cancellationToken: cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return res;
    }

    private static decimal SumPhatSinh(
        IEnumerable<ThanhToan> payments,
        PhuongThucThanhToanEnum phuongThuc)
    {
        return payments
            .Where(p => p.PhuongThuc == (int)phuongThuc)
            .Sum(p => p.LoaiGiaoDich == (int)LoaiGiaoDichEnum.HoanTien
                ? -(p.SoTien ?? 0m)
                : (p.SoTien ?? 0m));
    }
}
