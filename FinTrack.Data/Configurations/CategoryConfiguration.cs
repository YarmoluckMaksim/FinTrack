using FinTrack.Business.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data.Configurations
{
    // Mapování entity Category
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Type).HasConversion<string>().HasMaxLength(20);

            builder.HasMany(c => c.Transactions).WithOne(t => t.Category).HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
            builder.Navigation(c => c.Transactions).HasField("_transactions").UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
