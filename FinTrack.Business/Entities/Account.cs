namespace FinTrack.Business.Entities
{
    // Finanční účet uživatele
    public class Account : Entity
    {
        private List<Transaction>? _transactions;

        public string Name { get; set; } = string.Empty;

        public string Currency { get; set; } = "CZK";

        public decimal InitialBalance { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public ICollection<Transaction> Transactions => _transactions ??= [];
    }
}
