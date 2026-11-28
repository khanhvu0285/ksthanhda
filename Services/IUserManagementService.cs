using Hotel.Common;
using Hotel.Models.ViewModels.AdminUsers;

namespace Hotel.Services;

public interface IUserManagementService
{
    Task<Result<UserIndexViewModel>> GetUsersAsync(
        string currentUser,
        string? keyword,
        string? roleFilter,
        int? statusFilter,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Result> CreateUserAsync(
        string currentUser,
        UserCreateViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateUserAsync(
        string currentUser,
        UserEditViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> ResetPasswordAsync(
        string currentUser,
        ResetPasswordViewModel model,
        CancellationToken cancellationToken = default);

    Task<Result> LockUserAsync(
        string currentUser,
        string userName,
        CancellationToken cancellationToken = default);

    Task<Result> UnlockUserAsync(
        string currentUser,
        string userName,
        CancellationToken cancellationToken = default);
}
