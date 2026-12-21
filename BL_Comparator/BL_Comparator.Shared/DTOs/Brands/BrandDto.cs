using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Brands
{
    public class BrandDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Country { get; set; }
        public string? WebsiteUrl { get; set; }
        public int AverageLeadTimeDays { get; set; }
        public int ProductCount { get; set; }
    }
}
