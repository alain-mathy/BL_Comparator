using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Categories;
using BL_Comparator.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Comparator.Client.Services
{
    public class ClientCategoryService : ICategoryService
    {
        private readonly HttpClient _http;

        public ClientCategoryService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ServiceResponse<List<CategoryDto>>> GetAllAsync()
            => await _http.GetFromJsonAsync<ServiceResponse<List<CategoryDto>>>("api/categories")
               ?? ServiceResponse<List<CategoryDto>>.Fail("Failed to load categories.");

        public async Task<ServiceResponse<CategoryDto>> GetByIdAsync(int id)
            => await _http.GetFromJsonAsync<ServiceResponse<CategoryDto>>($"api/categories/{id}")
               ?? ServiceResponse<CategoryDto>.Fail("Category not found.");

        public async Task<ServiceResponse<CategoryDto>> CreateAsync(CategoryUpsertDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/categories", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<CategoryDto>>()
                   ?? ServiceResponse<CategoryDto>.Fail("Failed to create category.");
        }

        public async Task<ServiceResponse<CategoryDto>> UpdateAsync(int id, CategoryUpsertDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/categories/{id}", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<CategoryDto>>()
                   ?? ServiceResponse<CategoryDto>.Fail("Failed to update category.");
        }

        public async Task<ServiceResponse<bool>> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/categories/{id}");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>()
                   ?? ServiceResponse<bool>.Fail("Failed to delete category.");
        }
    }
}
