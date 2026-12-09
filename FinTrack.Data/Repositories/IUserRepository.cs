using FinTrack.Business.Entities;

namespace FinTrack.Data.Repositories
{
    // Přístup k uživatelům; neukládá – ukládá IUnitOfWork
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        // E-mail musí být normalizovaný (User.NormalizeEmail)
        Task<bool> ExistsAsync(int id, string normalizedEmail, CancellationToken cancellationToken = default);

        // E-mail musí být normalizovaný (User.NormalizeEmail)
        Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

        Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default);

        void Add(User user);
    }
}
