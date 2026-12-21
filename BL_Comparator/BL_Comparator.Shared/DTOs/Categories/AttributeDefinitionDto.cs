using BL_Comparator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Categories
{
    public class AttributeDefinitionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Unit { get; set; }
        public AttributeDataType DataType { get; set; }
        public bool IsFilterable { get; set; }
        public bool? HigherIsBetter { get; set; }
        public int DisplayOrder { get; set; }
    }
}
