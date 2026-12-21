using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Products;
using BL_Comparator.Shared.DTOs.Search;
using BL_Comparator.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Comparator.Client.Services
{
    public class ClientProductService : IProductService
    {
        private readonly HttpClient _http;

        public ClientProductService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ServiceResponse<ProductSearchResponse>> SearchAsync(ProductSearchRequest request)
        {
            var response = await _http.PostAsJsonAsync("api/products/search", request);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<ProductSearchResponse>>()
                   ?? ServiceResponse<ProductSearchResponse>.Fail("Search request failed.");
        }

        public async Task<ServiceResponse<ProductDetailDto>> GetByIdAsync(int id)
            => await _http.GetFromJsonAsync<ServiceResponse<ProductDetailDto>>($"api/products/{id}")
               ?? ServiceResponse<ProductDetailDto>.Fail("Product not found.");

        public async Task<ServiceResponse<ProductDetailDto>> CreateAsync(ProductUpsertDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/products", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<ProductDetailDto>>()
                   ?? ServiceResponse<ProductDetailDto>.Fail("Failed to create product.");
        }

        public async Task<ServiceResponse<ProductDetailDto>> UpdateAsync(int id, ProductUpsertDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/products/{id}", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<ProductDetailDto>>()
                   ?? ServiceResponse<ProductDetailDto>.Fail("Failed to update product.");
        }

        public async Task<ServiceResponse<bool>> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/products/{id}");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>()
                   ?? ServiceResponse<bool>.Fail("Failed to delete product.");
        }
    }
}
