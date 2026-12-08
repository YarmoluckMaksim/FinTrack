using FinTrack.Business.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Data
{
    // Databázový kontext aplikace (SQLite)
    public class FinTrackDbContext : DbContext
    {
        public FinTrackDbContext(DbContextOptions<FinTrackDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Account> Accounts => Set<Account>();

        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(b =>
            {
                b.Property(u => u.Name).IsRequired().HasMaxLength(100);
                b.Property(u => u.Email).IsRequired().HasMaxLength(200);
                b.HasIndex(u => u.Email).IsUnique();

                // Kolekce přes privátní backing field
                b.HasMany(u => u.Accounts).WithOne(a => a.User).HasForeignKey(a => a.UserId);
                b.Navigation(u => u.Accounts).HasField("_accounts").UsePropertyAccessMode(PropertyAccessMode.Field);

                b.HasMany(u => u.Categories).WithOne(c => c.User).HasForeignKey(c => c.UserId);
                b.Navigation(u => u.Categories).HasField("_categories").UsePropertyAccessMode(PropertyAccessMode.Field);
            });

            modelBuilder.Entity<Account>(b =>
            {
                b.Property(a => a.Name).IsRequired().HasMaxLength(100);
                b.Property(a => a.Currency).IsRequired().HasMaxLength(3);

                b.HasMany(a => a.Transactions).WithOne(t => t.Account).HasForeignKey(t => t.AccountId);
                b.Navigation(a => a.Transactions).HasField("_transactions").UsePropertyAccessMode(PropertyAccessMode.Field);
            });

            modelBuilder.Entity<Category>(b =>
            {
                b.Property(c => c.Name).IsRequired().HasMaxLength(100);
                b.Property(c => c.Type).HasConversion<string>().HasMaxLength(20);

                b.HasMany(c => c.Transactions).WithOne(t => t.Category).HasForeignKey(t => t.CategoryId)
                    .OnDelete(DeleteBehavior.SetNull);
                b.Navigation(c => c.Transactions).HasField("_transactions").UsePropertyAccessMode(PropertyAccessMode.Field);
            });

            modelBuilder.Entity<Transaction>(b =>
            {
                b.Property(t => t.Description).HasMaxLength(500);
                b.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
            });
        }
    }
}
