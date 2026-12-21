using BL_Comparator.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Comparator.Data.Configurations
{
    public class ProductPriceTierConfiguration : IEntityTypeConfiguration<ProductPriceTier>
    {
        public void Configure(EntityTypeBuilder<ProductPriceTier> builder)
        {
            builder.ToTable("ProductPriceTiers");

            builder.HasKey(pt => pt.Id);

            builder.Property(pt => pt.UnitPrice)
                .HasPrecision(18, 2);

            // Relationships
            builder.HasOne(pt => pt.Product)
                .WithMany(p => p.PriceTiers)
                .HasForeignKey(pt => pt.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
