using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Categories
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconSvg { get; set; }
        public int ProductCount { get; set; }
        public List<AttributeDefinitionDto> AttributeDefinitions { get; set; } = [];
    }
}
