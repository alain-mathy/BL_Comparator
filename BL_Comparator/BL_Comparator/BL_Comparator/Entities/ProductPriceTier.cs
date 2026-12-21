namespace BL_Comparator.Entities
{
    public class ProductPriceTier
    {
        public int Id { get; set; }
        public int MinQuantity { get; set; } // e.g., 10
        public int? MaxQuantity { get; set; } // e.g., 49 (null = unlimited, e.g., 50+)
        public decimal UnitPrice { get; set; } // Discounted unit price for this volume tier

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;
    }
}
