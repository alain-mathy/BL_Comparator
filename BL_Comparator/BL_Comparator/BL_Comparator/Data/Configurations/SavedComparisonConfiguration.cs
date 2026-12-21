using BL_Comparator.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Comparator.Data.Configurations
{
    public class SavedComparisonConfiguration : IEntityTypeConfiguration<SavedComparison>
    {
        public void Configure(EntityTypeBuilder<SavedComparison> builder)
        {
            builder.ToTable("SavedComparisons");

            builder.HasKey(sc => sc.Id);

            builder.Property(sc => sc.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(sc => sc.Notes)
                .HasMaxLength(1000);

            builder.Property(sc => sc.ProductIdsCsv)
                .IsRequired()
                .HasMaxLength(200);

            // Relationships
            builder.HasOne(sc => sc.User)
                .WithMany(u => u.SavedComparisons)
                .HasForeignKey(sc => sc.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
