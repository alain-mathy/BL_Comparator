using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.Interfaces
{
    public interface ICategoryService
    {
        Task<ServiceResponse<List<CategoryDto>>> GetAllAsync();
        Task<ServiceResponse<CategoryDto>> GetByIdAsync(int id);
        Task<ServiceResponse<CategoryDto>> CreateAsync(CategoryUpsertDto dto);
        Task<ServiceResponse<CategoryDto>> UpdateAsync(int id, CategoryUpsertDto dto);
        Task<ServiceResponse<bool>> DeleteAsync(int id);
    }
}
