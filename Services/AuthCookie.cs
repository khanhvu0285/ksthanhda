using System.Security.Claims;
using Hotel.Common;
using Hotel.Models.Dtos.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Hotel.Services;

public static class AuthCookie
{
    public static async Task SignInAsync(
        HttpContext httpContext,
        AuthUserDto user,
        bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserName),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypesCustom.SecurityStamp, user.SecurityStamp.ToString())
        };

        claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var isAdmin = user.Roles.Contains(Roles.Admin, StringComparer.OrdinalIgnoreCase);
        var effectivePersistent = isPersistent && !isAdmin;

        var properties = new AuthenticationProperties
        {
            IsPersistent = effectivePersistent,
            ExpiresUtc = effectivePersistent ? DateTimeOffset.UtcNow.AddDays(7) : null
        };

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            properties);
    }

    public static Task SignOutAsync(HttpContext httpContext) =>
        httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}
