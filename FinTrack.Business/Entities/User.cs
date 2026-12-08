namespace FinTrack.Business.Entities
{
    // Uživatel aplikace
    public class User : Entity
    {
        private List<Account>? _accounts;
        private List<Category>? _categories;

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public ICollection<Account> Accounts => _accounts ??= [];

        public ICollection<Category> Categories => _categories ??= [];
    }
}
