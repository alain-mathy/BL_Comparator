using BL_Comparator.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Comparator.Data.Configurations
{
    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.ToTable("Brands");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.Slug)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(b => b.LogoUrl)
                .HasMaxLength(500);

            builder.Property(b => b.LogoPublicId)
                .HasMaxLength(200);

            builder.Property(b => b.Country)
                .HasMaxLength(80);

            builder.Property(b => b.WebsiteUrl)
                .HasMaxLength(250);

            // Indexes
            builder.HasIndex(b => b.Slug)
                .IsUnique();
        }
    }
}
