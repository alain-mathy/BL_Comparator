using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Brands;
using BL_Comparator.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Comparator.Client.Services
{
    public class ClientBrandService : IBrandService
    {
        private readonly HttpClient _http;

        public ClientBrandService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ServiceResponse<List<BrandDto>>> GetAllAsync()
            => await _http.GetFromJsonAsync<ServiceResponse<List<BrandDto>>>("api/brands")
               ?? ServiceResponse<List<BrandDto>>.Fail("Failed to load brands.");

        public async Task<ServiceResponse<BrandDto>> GetByIdAsync(int id)
            => await _http.GetFromJsonAsync<ServiceResponse<BrandDto>>($"api/brands/{id}")
               ?? ServiceResponse<BrandDto>.Fail("Brand not found.");

        public async Task<ServiceResponse<BrandDto>> CreateAsync(BrandUpsertDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/brands", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<BrandDto>>()
                   ?? ServiceResponse<BrandDto>.Fail("Failed to create brand.");
        }

        public async Task<ServiceResponse<BrandDto>> UpdateAsync(int id, BrandUpsertDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/brands/{id}", dto);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<BrandDto>>()
                   ?? ServiceResponse<BrandDto>.Fail("Failed to update brand.");
        }

        public async Task<ServiceResponse<bool>> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/brands/{id}");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>()
                   ?? ServiceResponse<bool>.Fail("Failed to delete brand.");
        }
    }
}
