namespace BL_Comparator.Entities
{
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? LogoPublicId { get; set; } // Cloudinary Public ID
        public string? Country { get; set; } // e.g., "Germany", "USA", "Japan"
        public string? WebsiteUrl { get; set; }
        public int AverageLeadTimeDays { get; set; } = 3; // B2B estimated delivery lead time
        public bool IsDeleted { get; set; } = false;

        public ICollection<Product> Products { get; set; } = [];
    }
}
