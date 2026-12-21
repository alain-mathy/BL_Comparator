using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Comparisons;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.Interfaces
{
    public interface IComparisonService
    {
        Task<ServiceResponse<ComparisonMatrixDto>> BuildMatrixAsync(List<int> productIds, int targetQuantity = 1);
        Task<ServiceResponse<List<SavedComparisonDto>>> GetUserSavedComparisonsAsync();
        Task<ServiceResponse<SavedComparisonDto>> SaveComparisonAsync(SaveComparisonRequest request);
        Task<ServiceResponse<bool>> DeleteSavedComparisonAsync(int id);
    }
}
