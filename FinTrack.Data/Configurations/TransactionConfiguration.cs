using FinTrack.Business.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data.Configurations
{
    // Mapování entity Transaction
    internal class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.Property(t => t.Description).HasMaxLength(500);
            builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
        }
    }
}
