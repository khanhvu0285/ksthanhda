using Hotel.Common;
using Hotel.Models.Dtos.Auth;
using Hotel.Models.ViewModels.Auth;

namespace Hotel.Services;

public interface IAuthService
{
    Task<Result<AuthUserDto>> LoginAsync(
        LoginViewModel request,
        CancellationToken cancellationToken = default);

    Task<Result<AuthUserDto>> ChangePasswordAsync(
        string userName,
        ChangePasswordViewModel request,
        CancellationToken cancellationToken = default);

    Task<Result<UserProfileViewModel>> GetProfileAsync(
        string userName,
        CancellationToken cancellationToken = default);

    Task<Result<UserProfileViewModel>> UpdateProfileAsync(
        string userName,
        UserProfileViewModel request,
        CancellationToken cancellationToken = default);
}
