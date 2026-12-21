using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Products;
using BL_Comparator.Shared.DTOs.Search;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.Interfaces
{
    public interface IProductService
    {
        Task<ServiceResponse<ProductSearchResponse>> SearchAsync(ProductSearchRequest request);
        Task<ServiceResponse<ProductDetailDto>> GetByIdAsync(int id);
        Task<ServiceResponse<ProductDetailDto>> CreateAsync(ProductUpsertDto dto);
        Task<ServiceResponse<ProductDetailDto>> UpdateAsync(int id, ProductUpsertDto dto);
        Task<ServiceResponse<bool>> DeleteAsync(int id);
    }
}
