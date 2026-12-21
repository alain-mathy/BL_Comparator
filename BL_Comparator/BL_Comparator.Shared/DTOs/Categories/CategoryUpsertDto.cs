using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Categories
{
    public class CategoryUpsertDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(120)]
        public string? Slug { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(2000)]
        public string? IconSvg { get; set; }

        public List<AttributeDefinitionUpsertDto> AttributeDefinitions { get; set; } = [];
    }
}
