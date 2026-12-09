using System.Globalization;
using System.Security.Claims;
using FinTrack.Application.Auth;

namespace FinTrack.Web.Authentication
{
    // Přihlášený uživatel z autentizační cookie
    public class HttpCurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int Id => int.Parse(GetClaim(ClaimTypes.NameIdentifier), CultureInfo.InvariantCulture);

        public string Email => GetClaim(ClaimTypes.Email);

        private string GetClaim(string type)
        {
            return _httpContextAccessor.HttpContext?.User.FindFirstValue(type)
                ?? throw new InvalidOperationException("User is not authenticated.");
        }
    }
}
