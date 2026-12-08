using FinTrack.Shared.Enums;

namespace FinTrack.Business.Entities
{
    // Kategorie příjmů nebo výdajů
    public class Category : Entity
    {
        private List<Transaction>? _transactions;

        public string Name { get; set; } = string.Empty;

        public TransactionType Type { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public ICollection<Transaction> Transactions => _transactions ??= [];
    }
}
