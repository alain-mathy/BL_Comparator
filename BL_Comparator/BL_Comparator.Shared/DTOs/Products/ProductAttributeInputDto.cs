using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Products
{
    public class ProductAttributeInputDto
    {
        public int AttributeDefinitionId { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
