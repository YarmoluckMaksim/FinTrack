using System.Globalization;
using System.Security.Claims;
using FinTrack.Application.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace FinTrack.Web.Authentication
{
    // Odmítne cookie, jejíž Id + e-mail už v databázi neodpovídá žádnému uživateli
    public static class UserPrincipalValidator
    {
        public static async Task ValidateAsync(CookieValidatePrincipalContext context)
        {
            var idValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = context.Principal?.FindFirstValue(ClaimTypes.Email);
            var exists = int.TryParse(idValue, NumberStyles.None, CultureInfo.InvariantCulture, out var id)
                && !string.IsNullOrEmpty(email)
                && await context.HttpContext.RequestServices.GetRequiredService<IAuthService>()
                    .UserExistsAsync(id, email, context.HttpContext.RequestAborted);

            if (!exists)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }
    }
}
