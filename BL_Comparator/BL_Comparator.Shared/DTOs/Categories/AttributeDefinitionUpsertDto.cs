using BL_Comparator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Categories
{
    public class AttributeDefinitionUpsertDto
    {
        public int? Id { get; set; } // Null if creating a new attribute

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Unit { get; set; }

        public AttributeDataType DataType { get; set; } = AttributeDataType.Text;
        public bool IsFilterable { get; set; } = true;
        public bool? HigherIsBetter { get; set; } = true;
        public int DisplayOrder { get; set; }
    }
}
