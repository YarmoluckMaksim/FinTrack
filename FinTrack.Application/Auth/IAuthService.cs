using FinTrack.Application.Common;
using FinTrack.Application.Users;

namespace FinTrack.Application.Auth
{
    // Registrace a ověření přihlašovacích údajů
    public interface IAuthService
    {
        Task<ServiceResult<UserDto>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

        // Null = neplatný e-mail nebo heslo
        Task<UserDto?> ValidateLoginAsync(string email, string password, CancellationToken cancellationToken = default);

        // Kontrola, že uživatel z cookie stále existuje (Id i e-mail musí sedět)
        Task<bool> UserExistsAsync(int id, string email, CancellationToken cancellationToken = default);
    }
}
