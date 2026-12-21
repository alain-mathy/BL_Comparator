namespace BL_Comparator.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty; // Unique product code
        public string Name { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? ShortDescription { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImagePublicId { get; set; } // Cloudinary Public ID

        public decimal BasePrice { get; set; } // Standard unit price for 1 item (or MinOrderQuantity)
        public decimal? DiscountPrice { get; set; } // Optional promo price
        public int MinOrderQuantity { get; set; } = 1; // B2B minimum order quantity (MOQ)
        public int StockQuantity { get; set; }
        public decimal Rating { get; set; } // e.g., 4.5 / 5.0
        public bool IsFeatured { get; set; }
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public int BrandId { get; set; }
        public Brand Brand { get; set; } = default!;

        public ICollection<ProductAttributeValue> AttributeValues { get; set; } = [];
        public ICollection<ProductPriceTier> PriceTiers { get; set; } = [];
    }
}
