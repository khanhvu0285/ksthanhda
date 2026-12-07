using System.Security.Claims;
using Hotel.Common;
using Hotel.Data.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Hotel.Services;

public static class SecurityStampValidator
{
    public static async Task ValidatePrincipalAsync(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var userName = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var claimStampText = principal.FindFirstValue(ClaimTypesCustom.SecurityStamp);

        if (string.IsNullOrWhiteSpace(userName) || !Guid.TryParse(claimStampText, out var claimStamp))
        {
            await RejectAsync(context);
            return;
        }

        var userRepository = context.HttpContext.RequestServices.GetRequiredService<IUserAccountRepository>();
        var account = await userRepository.GetItemUserAccountAsync(
            userName,
            cancellationToken: context.HttpContext.RequestAborted);

        if (account is null
            || account.Status != UserAccountStatuses.Active
            || account.SecurityStamp != claimStamp)
        {
            await RejectAsync(context);
            return;
        }

        context.HttpContext.Items[HttpContextItemsKeys.CurrentUserAccount] = account;
    }

    private static async Task RejectAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
