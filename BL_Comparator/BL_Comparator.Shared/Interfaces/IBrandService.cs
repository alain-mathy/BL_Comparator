using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Brands;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.Interfaces
{
    public interface IBrandService
    {
        Task<ServiceResponse<List<BrandDto>>> GetAllAsync();
        Task<ServiceResponse<BrandDto>> GetByIdAsync(int id);
        Task<ServiceResponse<BrandDto>> CreateAsync(BrandUpsertDto dto);
        Task<ServiceResponse<BrandDto>> UpdateAsync(int id, BrandUpsertDto dto);
        Task<ServiceResponse<bool>> DeleteAsync(int id);
    }
}
