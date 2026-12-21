using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Products
{
    public class ProductListItemDto
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? ShortDescription { get; set; }
        public string? ImageUrl { get; set; }

        public decimal BasePrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal LowestTierUnitPrice { get; set; } // Best bulk unit price ("Starting at...")
        public int MinOrderQuantity { get; set; }
        public int StockQuantity { get; set; }
        public decimal Rating { get; set; }
        public bool IsFeatured { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int AverageLeadTimeDays { get; set; }

        // Key highlights (e.g., top 3 specs for search cards)
        public List<ProductAttributeValueDto> KeySpecs { get; set; } = [];
    }
}
