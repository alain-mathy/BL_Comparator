using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Comparisons
{
    public class ComparisonProductColumnDto
    {
        public int ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public decimal BasePrice { get; set; }
        public decimal EffectiveUnitPrice { get; set; } // Calculated for TargetQuantity
        public decimal TotalPriceForQuantity { get; set; } // EffectiveUnitPrice * TargetQuantity
        public int MinOrderQuantity { get; set; }
        public bool MeetsMinOrderQuantity { get; set; }
        public int StockQuantity { get; set; }
        public int AverageLeadTimeDays { get; set; }
        public decimal Rating { get; set; }
    }
}
