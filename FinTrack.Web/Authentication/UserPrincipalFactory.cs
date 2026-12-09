using System.Globalization;
using System.Security.Claims;
using FinTrack.Application.Users;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace FinTrack.Web.Authentication
{
    // Sestavení identity pro autentizační cookie
    public static class UserPrincipalFactory
    {
        public static ClaimsPrincipal Create(UserDto user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.DisplayName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }
    }
}
