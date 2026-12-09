using FinTrack.Business.Entities;
using FinTrack.Shared.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data.Configurations
{
    // Mapování entity User
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Email).IsRequired().HasMaxLength(UserRules.EmailMaxLength);
            builder.HasIndex(u => u.Email).IsUnique();

            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(UserRules.PasswordHashMaxLength);
            builder.Property(u => u.DisplayName).IsRequired().HasMaxLength(UserRules.DisplayNameMaxLength);
            builder.Property(u => u.DefaultCurrency).IsRequired().HasMaxLength(UserRules.CurrencyLength);

            // Kolekce přes privátní backing field
            builder.HasMany(u => u.Accounts).WithOne(a => a.User).HasForeignKey(a => a.UserId);
            builder.Navigation(u => u.Accounts).HasField("_accounts").UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(u => u.Categories).WithOne(c => c.User).HasForeignKey(c => c.UserId);
            builder.Navigation(u => u.Categories).HasField("_categories").UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
