using BL_Comparator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Products
{
    public class ProductAttributeValueDto
    {
        public int AttributeDefinitionId { get; set; }
        public string AttributeName { get; set; } = string.Empty;
        public string? Unit { get; set; }
        public AttributeDataType DataType { get; set; }
        public bool? HigherIsBetter { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
