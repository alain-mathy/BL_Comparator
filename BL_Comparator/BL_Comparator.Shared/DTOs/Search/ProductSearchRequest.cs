using BL_Comparator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Search
{
    public class ProductSearchRequest
    {
        public string? Query { get; set; }
        public int? CategoryId { get; set; }
        public List<int> BrandIds { get; set; } = [];
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool InStockOnly { get; set; }
        public int TargetQuantity { get; set; } = 1; // Used to filter/sort by volume pricing!

        // Dynamic attribute filters: Key = AttributeDefinitionId, Value = selected values (e.g., ["16", "32"])
        public Dictionary<int, List<string>> AttributeFilters { get; set; } = [];

        public ProductSortOption SortBy { get; set; } = ProductSortOption.Relevance;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public bool IncludeFacets { get; set; } = true;
    }
}
