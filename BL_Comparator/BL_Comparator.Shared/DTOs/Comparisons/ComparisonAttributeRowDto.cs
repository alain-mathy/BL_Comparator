using BL_Comparator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Comparisons
{
    public class ComparisonAttributeRowDto
    {
        public int AttributeDefinitionId { get; set; }
        public string AttributeName { get; set; } = string.Empty;
        public string? Unit { get; set; }
        public AttributeDataType DataType { get; set; }
        public bool? HigherIsBetter { get; set; }

        // Key = ProductId, Value = Cell info
        public Dictionary<int, ComparisonCellDto> ValuesByProductId { get; set; } = [];
    }
}
