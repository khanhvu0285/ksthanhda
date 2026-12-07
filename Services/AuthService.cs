using Hotel.Common;
using Hotel.Data.Repositories;
using Hotel.Infrastructure;
using Hotel.Models.Dtos.Auth;
using Hotel.Models.Entities;
using Hotel.Models.ViewModels.Auth;
using Microsoft.AspNetCore.Identity;

namespace Hotel.Services;

public sealed class AuthService : IAuthService
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly IUserAccountRepository _userAccounts;
    private readonly IPasswordHasher<UserAccount> _passwordHasher;
    private readonly TransactionHelper _transactionHelper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserAccountRepository userAccounts,
        IPasswordHasher<UserAccount> passwordHasher,
        TransactionHelper transactionHelper,
        ILogger<AuthService> logger)
    {
        _userAccounts = userAccounts;
        _passwordHasher = passwordHasher;
        _transactionHelper = transactionHelper;
        _logger = logger;
    }

    public async Task<Result<AuthUserDto>> LoginAsync(
        LoginViewModel request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrEmpty(request.Password))
        {
            return Result<AuthUserDto>.Fail(400, "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
        }

        var userName = request.UserName.Trim();
        var account = await _userAccounts.GetItemUserAccountAsync(userName, cancellationToken: cancellationToken);

        if (account is null || string.IsNullOrWhiteSpace(account.UserName) || string.IsNullOrWhiteSpace(account.PasswordHash))
        {
            return Result<AuthUserDto>.Fail(401, "Tên đăng nhập hoặc mật khẩu không đúng.");
        }

        if (account.Status != UserAccountStatuses.Active)
        {
            return Result<AuthUserDto>.Fail(403, "Tài khoản đã bị vô hiệu hóa.");
        }

        var now = DateTime.UtcNow;
        if (account.LockoutEnd.HasValue && account.LockoutEnd.Value > now)
        {
            return Result<AuthUserDto>.Fail(
                423,
                $"Tài khoản đang tạm khóa đến {TimeHelper.ToVietnamTime(account.LockoutEnd.Value):HH:mm dd/MM/yyyy}.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(account, account.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            var failedAttempts = (account.AccessFailedCount ?? 0) + 1;
            var lockoutEnd = failedAttempts >= MaxFailedAttempts ? now.Add(LockoutDuration) : (DateTime?)null;

            await _userAccounts.UpdateItemUserAccountAsync(
                new UserAccount
                {
                    UserName = account.UserName,
                    AccessFailedCount = failedAttempts,
                    LockoutEnd = lockoutEnd,
                    LastFailedLoginAt = now,
                    CurrentUser = account.UserName
                },
                cancellationToken: cancellationToken);

            return failedAttempts >= MaxFailedAttempts
                ? Result<AuthUserDto>.Fail(423, "Sai mật khẩu quá nhiều lần. Tài khoản bị khóa 15 phút.")
                : Result<AuthUserDto>.Fail(401, "Tên đăng nhập hoặc mật khẩu không đúng.");
        }

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var newHash = verification == PasswordVerificationResult.SuccessRehashNeeded
                ? _passwordHasher.HashPassword(account, request.Password)
                : null;

            var updateResult = await _userAccounts.UpdateItemUserAccountAsync(
                new UserAccount
                {
                    UserName = account.UserName,
                    PasswordHash = newHash,
                    PasswordChangedAt = newHash is not null ? now : null,
                    LastLogin = now,
                    AccessFailedCount = 0,
                    CurrentUser = account.UserName
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!updateResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<AuthUserDto>.Fail(updateResult.Code, updateResult.Message ?? "Không thể ghi nhận đăng nhập.");
            }

            if (account.LockoutEnd.HasValue)
            {
                var clearLockout = await _userAccounts.PatchItemUserAccountAsync(
                    account.UserName,
                    "LockoutEnd",
                    string.Empty,
                    account.UserName,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);

                if (!clearLockout.Success)
                {
                    await tx.RollbackAsync(cancellationToken);
                    return Result<AuthUserDto>.Fail(clearLockout.Code, clearLockout.Message ?? "Không thể xóa thời gian khóa cũ.");
                }
            }

            var refreshed = await _userAccounts.GetItemUserAccountAsync(
                account.UserName,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            var userRoles = await _userAccounts.GetListUserRoleAsync(
                account.UserName,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            await tx.CommitAsync(cancellationToken);

            var roles = userRoles
                .Where(r => !string.IsNullOrWhiteSpace(r.RoleName))
                .Select(r => r.RoleName!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var stamp = refreshed?.SecurityStamp ?? account.SecurityStamp ?? Guid.Empty;

            return Result<AuthUserDto>.Ok(
                new AuthUserDto(account.UserName, stamp, roles),
                "Đăng nhập thành công.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error during login for user {UserName}.", userName);
            return Result<AuthUserDto>.Fail(500, "Lỗi hệ thống khi đăng nhập.");
        }
    }

    public async Task<Result<AuthUserDto>> ChangePasswordAsync(
        string userName,
        ChangePasswordViewModel request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName) || request is null)
        {
            return Result<AuthUserDto>.Fail(400, "Yêu cầu đổi mật khẩu không hợp lệ.");
        }

        if (!IsPasswordStrong(request.NewPassword, out var passwordError))
        {
            return Result<AuthUserDto>.Fail(400, passwordError);
        }

        if (string.Equals(request.CurrentPassword, request.NewPassword, StringComparison.Ordinal))
        {
            return Result<AuthUserDto>.Fail(400, "Mật khẩu mới không được trùng với mật khẩu hiện tại.");
        }

        var account = await _userAccounts.GetItemUserAccountAsync(userName, cancellationToken: cancellationToken);
        if (account is null || string.IsNullOrWhiteSpace(account.UserName) || string.IsNullOrWhiteSpace(account.PasswordHash))
        {
            return Result<AuthUserDto>.Fail(404, "Không tìm thấy tài khoản.");
        }

        if (account.Status != UserAccountStatuses.Active)
        {
            return Result<AuthUserDto>.Fail(403, "Tài khoản đã bị vô hiệu hóa.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(account, account.PasswordHash, request.CurrentPassword);
        if (verification == PasswordVerificationResult.Failed)
        {
            return Result<AuthUserDto>.Fail(400, "Mật khẩu hiện tại không đúng.");
        }

        var now = DateTime.UtcNow;
        var newHash = _passwordHasher.HashPassword(account, request.NewPassword);

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var updateResult = await _userAccounts.UpdateItemUserAccountAsync(
                new UserAccount
                {
                    UserName = account.UserName,
                    PasswordHash = newHash,
                    PasswordChangedAt = now,
                    AccessFailedCount = 0,
                    CurrentUser = account.UserName
                },
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!updateResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<AuthUserDto>.Fail(updateResult.Code, updateResult.Message ?? "Không thể đổi mật khẩu.");
            }

            if (account.LockoutEnd.HasValue)
            {
                await _userAccounts.PatchItemUserAccountAsync(
                    account.UserName,
                    "LockoutEnd",
                    string.Empty,
                    account.UserName,
                    tx.Transaction,
                    tx.Connection,
                    cancellationToken);
            }

            var refreshed = await _userAccounts.GetItemUserAccountAsync(
                account.UserName,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            var userRoles = await _userAccounts.GetListUserRoleAsync(
                account.UserName,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            await tx.CommitAsync(cancellationToken);

            var roles = userRoles
                .Where(r => !string.IsNullOrWhiteSpace(r.RoleName))
                .Select(r => r.RoleName!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var newStamp = refreshed?.SecurityStamp ?? Guid.NewGuid();
            return Result<AuthUserDto>.Ok(
                new AuthUserDto(account.UserName, newStamp, roles),
                "Đổi mật khẩu thành công.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error changing password for user {UserName}.", userName);
            return Result<AuthUserDto>.Fail(500, "Lỗi hệ thống khi đổi mật khẩu.");
        }
    }

    public async Task<Result<UserProfileViewModel>> GetProfileAsync(
        string userName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            return Result<UserProfileViewModel>.Fail(401, "Phiên đăng nhập không hợp lệ.");
        }

        var account = await _userAccounts.GetItemUserAccountAsync(userName, cancellationToken: cancellationToken);
        if (account is null || string.IsNullOrWhiteSpace(account.UserName))
        {
            return Result<UserProfileViewModel>.Fail(404, "Không tìm thấy tài khoản.");
        }

        if (account.Status != UserAccountStatuses.Active)
        {
            return Result<UserProfileViewModel>.Fail(403, "Tài khoản đã bị vô hiệu hóa.");
        }

        var userRoles = await _userAccounts.GetListUserRoleAsync(account.UserName, cancellationToken: cancellationToken);
        return Result<UserProfileViewModel>.Ok(MapProfileViewModel(account, userRoles));
    }

    public async Task<Result<UserProfileViewModel>> UpdateProfileAsync(
        string userName,
        UserProfileViewModel request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName) || request is null)
        {
            return Result<UserProfileViewModel>.Fail(400, "Dữ liệu thông tin cá nhân không hợp lệ.");
        }

        if (request.NgaySinh.HasValue)
        {
            var birthDate = request.NgaySinh.Value.Date;
            if (birthDate > DateTime.Today)
            {
                return Result<UserProfileViewModel>.Fail(400, "Ngày sinh không được lớn hơn ngày hiện tại.");
            }

            if (birthDate.Year < 1900)
            {
                return Result<UserProfileViewModel>.Fail(400, "Ngày sinh không hợp lệ.");
            }
        }

        var existing = await _userAccounts.GetItemUserAccountAsync(userName, cancellationToken: cancellationToken);
        if (existing is null || string.IsNullOrWhiteSpace(existing.UserName))
        {
            return Result<UserProfileViewModel>.Fail(404, "Không tìm thấy tài khoản.");
        }

        if (existing.Status != UserAccountStatuses.Active)
        {
            return Result<UserProfileViewModel>.Fail(403, "Tài khoản đã bị vô hiệu hóa.");
        }

        var updatedAccount = new UserAccount
        {
            UserName = existing.UserName,
            HoTen = UserAccountProfileHelper.NullIfBlank(request.HoTen),
            SoDienThoai = UserAccountProfileHelper.NullIfBlank(request.SoDienThoai),
            Email = UserAccountProfileHelper.NullIfBlank(request.Email),
            SoGiayTo = UserAccountProfileHelper.NullIfBlank(request.SoGiayTo),
            NgaySinh = request.NgaySinh?.Date,
            GioiTinh = UserAccountProfileHelper.NormalizeGender(request.GioiTinh),
            DiaChi = UserAccountProfileHelper.NullIfBlank(request.DiaChi),
            GhiChu = UserAccountProfileHelper.NullIfBlank(request.GhiChu),
            CurrentUser = existing.UserName
        };

        await using var tx = await _transactionHelper.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var updResult = await _userAccounts.UpdateItemUserAccountAsync(
                updatedAccount,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!updResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<UserProfileViewModel>.Fail(updResult.Code, updResult.Message ?? "Không thể cập nhật thông tin cá nhân.");
            }

            var clearResult = await UserAccountProfileHelper.ClearBlankPersonalFieldsAsync(
                _userAccounts,
                existing,
                updatedAccount,
                existing.UserName,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            if (!clearResult.Success)
            {
                await tx.RollbackAsync(cancellationToken);
                return Result<UserProfileViewModel>.Fail(clearResult.Code, clearResult.Message ?? "Không thể xóa trường thông tin trống.");
            }

            var refreshed = await _userAccounts.GetItemUserAccountAsync(
                existing.UserName,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            var userRoles = await _userAccounts.GetListUserRoleAsync(
                existing.UserName,
                tx.Transaction,
                tx.Connection,
                cancellationToken);

            await tx.CommitAsync(cancellationToken);

            var finalAccount = refreshed ?? new UserAccount
            {
                UserName = existing.UserName,
                Status = existing.Status,
                LastLogin = existing.LastLogin,
                PasswordChangedAt = existing.PasswordChangedAt,
                HoTen = updatedAccount.HoTen,
                SoDienThoai = updatedAccount.SoDienThoai,
                Email = updatedAccount.Email,
                SoGiayTo = updatedAccount.SoGiayTo,
                NgaySinh = updatedAccount.NgaySinh,
                GioiTinh = updatedAccount.GioiTinh,
                DiaChi = updatedAccount.DiaChi,
                GhiChu = updatedAccount.GhiChu
            };

            return Result<UserProfileViewModel>.Ok(
                MapProfileViewModel(finalAccount, userRoles),
                "Đã cập nhật thông tin cá nhân thành công.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error updating profile for user {UserName}.", userName);
            return Result<UserProfileViewModel>.Fail(500, "Lỗi hệ thống khi cập nhật thông tin cá nhân.");
        }
    }

    private static UserProfileViewModel MapProfileViewModel(UserAccount account, IReadOnlyList<UserRole> userRoles)
    {
        var roles = userRoles
            .Where(r => !string.IsNullOrWhiteSpace(r.RoleName))
            .Select(r => r.RoleName!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new UserProfileViewModel
        {
            UserName = account.UserName ?? string.Empty,
            RoleNames = roles,
            Status = account.Status ?? UserAccountStatuses.Disabled,
            LastLogin = account.LastLogin,
            PasswordChangedAt = account.PasswordChangedAt,
            HoTen = account.HoTen,
            SoDienThoai = account.SoDienThoai,
            Email = account.Email,
            SoGiayTo = account.SoGiayTo,
            NgaySinh = account.NgaySinh,
            GioiTinh = account.GioiTinh,
            DiaChi = account.DiaChi,
            GhiChu = account.GhiChu
        };
    }

    public static bool IsPasswordStrong(string password, out string error)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            error = "Mật khẩu phải có ít nhất 8 ký tự.";
            return false;
        }

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            error = "Mật khẩu phải chứa ít nhất một chữ cái và một chữ số.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
