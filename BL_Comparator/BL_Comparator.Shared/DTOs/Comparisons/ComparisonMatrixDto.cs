using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Comparisons
{
    public class ComparisonMatrixDto
    {
        public int TargetQuantity { get; set; } = 1;
        public List<ComparisonProductColumnDto> Products { get; set; } = [];
        public List<ComparisonAttributeRowDto> AttributeRows { get; set; } = [];
        public int? BestTotalPriceProductId { get; set; }
        public int? FastestDeliveryProductId { get; set; }
    }
}
