using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Search
{
    public class BrandFacetDto
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
