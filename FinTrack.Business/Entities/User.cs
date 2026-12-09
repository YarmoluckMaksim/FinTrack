using System.Net.Mail;
using FinTrack.Business.Exceptions;
using FinTrack.Shared.Validation;

namespace FinTrack.Business.Entities
{
    // Uživatel aplikace
    public class User : Entity
    {
        private List<Account>? _accounts;
        private List<Category>? _categories;

        // Pro EF Core
        private User()
        {
        }

        public string Email { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public string DisplayName { get; private set; } = string.Empty;

        public string DefaultCurrency { get; private set; } = UserRules.DefaultCurrency;

        public ICollection<Account> Accounts => _accounts ??= [];

        public ICollection<Category> Categories => _categories ??= [];

        // Vytvoření uživatele s validací
        public static User Create(string email, string passwordHash, string displayName, string defaultCurrency = UserRules.DefaultCurrency)
        {
            var normalizedEmail = NormalizeEmail(email);
            if (normalizedEmail.Length == 0)
            {
                throw new DomainException("ERR_EMAIL_REQUIRED");
            }

            if (normalizedEmail.Length > UserRules.EmailMaxLength)
            {
                throw new DomainException("ERR_EMAIL_TOO_LONG");
            }

            if (!IsValidEmail(normalizedEmail))
            {
                throw new DomainException("ERR_EMAIL_INVALID");
            }

            if (string.IsNullOrWhiteSpace(passwordHash) || passwordHash.Length > UserRules.PasswordHashMaxLength)
            {
                throw new DomainException("ERR_PASSWORD_HASH_INVALID");
            }

            var name = displayName?.Trim() ?? string.Empty;
            if (name.Length == 0)
            {
                throw new DomainException("ERR_DISPLAY_NAME_REQUIRED");
            }

            if (name.Length > UserRules.DisplayNameMaxLength)
            {
                throw new DomainException("ERR_DISPLAY_NAME_TOO_LONG");
            }

            var currency = defaultCurrency?.Trim().ToUpperInvariant() ?? string.Empty;
            if (currency.Length != UserRules.CurrencyLength || !currency.All(char.IsAsciiLetterUpper))
            {
                throw new DomainException("ERR_CURRENCY_INVALID");
            }

            return new User
            {
                Email = normalizedEmail,
                PasswordHash = passwordHash,
                DisplayName = name,
                DefaultCurrency = currency
            };
        }

        // Jednotná podoba e-mailu pro uložení i vyhledávání
        public static string NormalizeEmail(string? email)
        {
            return email?.Trim().ToLowerInvariant() ?? string.Empty;
        }

        private static bool IsValidEmail(string email)
        {
            return MailAddress.TryCreate(email, out var address) && address.Address == email;
        }
    }
}
