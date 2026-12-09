using FinTrack.Business.Entities;
using FinTrack.Shared.Enums;

namespace FinTrack.Data.Seed
{
    // Naplnění prázdné databáze testovacími daty
    public static class DbSeeder
    {
        public const string DemoEmail = "demo@fintrack.cz";

        public static void Seed(FinTrackDbContext context, string demoPasswordHash)
        {
            if (context.Users.Any())
            {
                return;
            }

            var user = User.Create(DemoEmail, demoPasswordHash, "Demo uživatel");

            user.Accounts.Add(new Account { Name = "Běžný účet", Currency = "CZK", InitialBalance = 25000m });
            user.Accounts.Add(new Account { Name = "Spořicí účet", Currency = "CZK", InitialBalance = 100000m });

            user.Categories.Add(new Category { Name = "Mzda", Type = TransactionType.Income });
            user.Categories.Add(new Category { Name = "Potraviny", Type = TransactionType.Expense });
            user.Categories.Add(new Category { Name = "Bydlení", Type = TransactionType.Expense });
            user.Categories.Add(new Category { Name = "Doprava", Type = TransactionType.Expense });
            user.Categories.Add(new Category { Name = "Zábava", Type = TransactionType.Expense });

            context.Users.Add(user);
            context.SaveChanges();
        }
    }
}
