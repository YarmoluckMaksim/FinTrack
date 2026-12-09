namespace FinTrack.Shared.Validation
{
    // Limity uživatelských údajů sdílené všemi vrstvami
    public static class UserRules
    {
        public const int EmailMaxLength = 200;

        public const int DisplayNameMaxLength = 100;

        public const int CurrencyLength = 3;

        public const int PasswordHashMaxLength = 500;

        public const int PasswordMinLength = 8;

        public const int PasswordMaxLength = 100;

        public const string DefaultCurrency = "CZK";
    }
}
