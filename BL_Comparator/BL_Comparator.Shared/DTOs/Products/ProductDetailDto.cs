using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Products
{
    public class ProductDetailDto : ProductListItemDto
    {
        public string? ImagePublicId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<ProductAttributeValueDto> Attributes { get; set; } = [];
        public List<ProductPriceTierDto> PriceTiers { get; set; } = [];
    }
}
