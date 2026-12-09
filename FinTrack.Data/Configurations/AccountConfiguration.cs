using FinTrack.Business.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data.Configurations
{
    // Mapování entity Account
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.Property(a => a.Name).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Currency).IsRequired().HasMaxLength(3);

            builder.HasMany(a => a.Transactions).WithOne(t => t.Account).HasForeignKey(t => t.AccountId);
            builder.Navigation(a => a.Transactions).HasField("_transactions").UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
