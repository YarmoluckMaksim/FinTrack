using FinTrack.Business.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Data.Repositories
{
    // EF Core implementace repozitáře uživatelů
    internal class UserRepository : IUserRepository
    {
        private readonly FinTrackDbContext _context;

        public UserRepository(FinTrackDbContext context)
        {
            _context = context;
        }

        public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public Task<bool> ExistsAsync(int id, string normalizedEmail, CancellationToken cancellationToken = default)
        {
            return _context.Users.AnyAsync(u => u.Id == id && u.Email == normalizedEmail, cancellationToken);
        }

        public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
        }

        public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        {
            return _context.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }
    }
}
