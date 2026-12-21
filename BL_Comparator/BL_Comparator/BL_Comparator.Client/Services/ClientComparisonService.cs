using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Comparisons;
using BL_Comparator.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Comparator.Client.Services
{
    public class ClientComparisonService : IComparisonService
    {
        private readonly HttpClient _http;

        public ClientComparisonService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ServiceResponse<ComparisonMatrixDto>> BuildMatrixAsync(List<int> productIds, int targetQuantity = 1)
        {
            var queryParams = string.Join("&", productIds.Select(id => $"productIds={id}"));
            var url = $"api/comparisons/matrix?{queryParams}&targetQuantity={targetQuantity}";

            return await _http.GetFromJsonAsync<ServiceResponse<ComparisonMatrixDto>>(url)
                   ?? ServiceResponse<ComparisonMatrixDto>.Fail("Failed to build comparison matrix.");
        }

        public async Task<ServiceResponse<List<SavedComparisonDto>>> GetUserSavedComparisonsAsync()
            => await _http.GetFromJsonAsync<ServiceResponse<List<SavedComparisonDto>>>("api/comparisons/saved")
               ?? ServiceResponse<List<SavedComparisonDto>>.Fail("Failed to load saved comparisons.");

        public async Task<ServiceResponse<SavedComparisonDto>> SaveComparisonAsync(SaveComparisonRequest request)
        {
            var response = await _http.PostAsJsonAsync("api/comparisons/saved", request);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<SavedComparisonDto>>()
                   ?? ServiceResponse<SavedComparisonDto>.Fail("Failed to save comparison.");
        }

        public async Task<ServiceResponse<bool>> DeleteSavedComparisonAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/comparisons/saved/{id}");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>()
                   ?? ServiceResponse<bool>.Fail("Failed to delete saved comparison.");
        }
    }
}
