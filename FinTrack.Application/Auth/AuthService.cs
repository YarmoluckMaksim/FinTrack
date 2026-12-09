using FinTrack.Application.Common;
using FinTrack.Application.Users;
using FinTrack.Business.Entities;
using FinTrack.Business.Exceptions;
using FinTrack.Data;
using FinTrack.Data.Repositories;
using FinTrack.Shared.Validation;

namespace FinTrack.Application.Auth
{
    // Registrace a přihlášení uživatele
    internal class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(IUserRepository users, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
        {
            _users = users;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<ServiceResult<UserDto>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
        {
            var password = request.Password ?? string.Empty;
            if (password.Length < UserRules.PasswordMinLength || password.Length > UserRules.PasswordMaxLength)
            {
                return ServiceResult<UserDto>.Failure("ERR_PASSWORD_LENGTH");
            }

            User user;
            try
            {
                user = User.Create(request.Email, _passwordHasher.Hash(password), request.DisplayName);
            }
            catch (DomainException ex)
            {
                return ServiceResult<UserDto>.Failure(ex.Message);
            }

            if (await _users.EmailExistsAsync(user.Email, cancellationToken))
            {
                return ServiceResult<UserDto>.Failure("ERR_EMAIL_TAKEN");
            }

            _users.Add(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<UserDto>.Success(ToDto(user));
        }

        public async Task<UserDto?> ValidateLoginAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(password))
            {
                return null;
            }

            var user = await _users.GetByEmailAsync(User.NormalizeEmail(email), cancellationToken);
            if (user is null || !_passwordHasher.Verify(user.PasswordHash, password))
            {
                return null;
            }

            return ToDto(user);
        }

        public Task<bool> UserExistsAsync(int id, string email, CancellationToken cancellationToken = default)
        {
            return _users.ExistsAsync(id, User.NormalizeEmail(email), cancellationToken);
        }

        private static UserDto ToDto(User user)
        {
            return new UserDto(user.Id, user.Email, user.DisplayName, user.DefaultCurrency);
        }
    }
}
