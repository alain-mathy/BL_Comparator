using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Comparisons
{
    public class SaveComparisonRequest
    {
        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [Required, MinLength(2), MaxLength(5)]
        public List<int> ProductIds { get; set; } = [];

        [Range(1, 100000)]
        public int TargetQuantity { get; set; } = 1;
    }
}
