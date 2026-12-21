using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Brands
{
    public class BrandUpsertDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(120)]
        public string? Slug { get; set; }

        [MaxLength(80)]
        public string? Country { get; set; }

        [MaxLength(250), Url]
        public string? WebsiteUrl { get; set; }

        [Range(1, 365)]
        public int AverageLeadTimeDays { get; set; } = 3;
    }
}
