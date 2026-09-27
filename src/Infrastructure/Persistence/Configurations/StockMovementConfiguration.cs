using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.HasKey(m => m.Id);
        
        builder.Property(m => m.Note).IsRequired().HasMaxLength(500);
        builder.Property(m => m.MovementType).HasConversion<string>();

        builder.HasOne(m => m.StockItem)
            .WithMany(i => i.StockMovements)
            .HasForeignKey(m => m.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.User)
            .WithMany()
            .HasForeignKey(m => m.PerformedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}