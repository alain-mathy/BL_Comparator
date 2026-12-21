using BL_Comparator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Search
{
    public class AttributeFacetDto
    {
        public int AttributeDefinitionId { get; set; }
        public string AttributeName { get; set; } = string.Empty;
        public string? Unit { get; set; }
        public AttributeDataType DataType { get; set; }
        public List<FacetOptionDto> Options { get; set; } = [];
    }
}
