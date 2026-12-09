using Microsoft.AspNetCore.Identity;

namespace FinTrack.Application.Auth
{
    // Obálka nad PasswordHasher z ASP.NET Core Identity (PBKDF2)
    internal class PasswordHasher : IPasswordHasher
    {
        // Výchozí implementace instanci uživatele nepoužívá
        private static readonly object _subject = new();

        private readonly PasswordHasher<object> _hasher = new();

        public string Hash(string password)
        {
            return _hasher.HashPassword(_subject, password);
        }

        public bool Verify(string passwordHash, string password)
        {
            var result = _hasher.VerifyHashedPassword(_subject, passwordHash, password);
            return result != PasswordVerificationResult.Failed;
        }
    }
}
