using BL_Comparator.Shared.DTOs.Common;
using BL_Comparator.Shared.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Search
{
    public class ProductSearchResponse
    {
        public PagedResult<ProductListItemDto> Results { get; set; } = new();
        public List<BrandFacetDto> BrandFacets { get; set; } = [];
        public List<AttributeFacetDto> AttributeFacets { get; set; } = [];
        public decimal CatalogMinPrice { get; set; }
        public decimal CatalogMaxPrice { get; set; }
    }
}
