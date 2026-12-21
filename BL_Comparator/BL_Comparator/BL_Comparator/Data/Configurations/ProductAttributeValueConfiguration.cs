using BL_Comparator.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Comparator.Data.Configurations
{
    public class ProductAttributeValueConfiguration : IEntityTypeConfiguration<ProductAttributeValue>
    {
        public void Configure(EntityTypeBuilder<ProductAttributeValue> builder)
        {
            builder.ToTable("ProductAttributeValues");

            builder.HasKey(pav => pav.Id);

            builder.Property(pav => pav.Value)
                .IsRequired()
                .HasMaxLength(500);

            // Prevent duplicate attribute entries for the same product
            builder.HasIndex(pav => new { pav.ProductId, pav.AttributeDefinitionId })
                .IsUnique();

            // Relationships
            builder.HasOne(pav => pav.Product)
                .WithMany(p => p.AttributeValues)
                .HasForeignKey(pav => pav.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pav => pav.AttributeDefinition)
                .WithMany(ad => ad.ProductValues)
                .HasForeignKey(pav => pav.AttributeDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
