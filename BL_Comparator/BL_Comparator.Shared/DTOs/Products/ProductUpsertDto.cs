using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Products
{
    public class ProductUpsertDto
    {
        [Required, MaxLength(50)]
        public string Sku { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Model { get; set; }

        [MaxLength(1000)]
        public string? ShortDescription { get; set; }

        public string? ImageUrl { get; set; }
        public string? ImagePublicId { get; set; }

        [Range(0.01, 9999999)]
        public decimal BasePrice { get; set; }

        public decimal? DiscountPrice { get; set; }

        [Range(1, 100000)]
        public int MinOrderQuantity { get; set; } = 1;

        [Range(0, 1000000)]
        public int StockQuantity { get; set; }

        [Range(0, 5)]
        public decimal Rating { get; set; } = 4.5m;

        public bool IsFeatured { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int BrandId { get; set; }

        public List<ProductAttributeInputDto> Attributes { get; set; } = [];
        public List<ProductPriceTierDto> PriceTiers { get; set; } = [];
    }
}
