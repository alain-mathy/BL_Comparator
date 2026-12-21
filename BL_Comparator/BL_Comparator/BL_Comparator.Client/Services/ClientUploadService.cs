using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Common;
using BL_Comparator.Shared.Interfaces;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BL_Comparator.Client.Services
{
    public class ClientCloudinaryService : ICloudinaryService
    {
        private readonly HttpClient _http;

        public ClientCloudinaryService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ServiceResponse<CloudinaryUploadResultDto>> UploadImageAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string folder = "products")
        {
            try
            {
                using var content = new MultipartFormDataContent();
                using var streamContent = new StreamContent(fileStream);
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

                content.Add(streamContent, "file", fileName);

                var url = $"api/uploads/image?folder={Uri.EscapeDataString(folder)}";
                var response = await _http.PostAsync(url, content);

                return await response.Content.ReadFromJsonAsync<ServiceResponse<CloudinaryUploadResultDto>>()
                       ?? ServiceResponse<CloudinaryUploadResultDto>.Fail("Invalid server response.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<CloudinaryUploadResultDto>.Fail($"Upload error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteImageAsync(string publicId)
        {
            var response = await _http.DeleteAsync($"api/uploads/image?publicId={Uri.EscapeDataString(publicId)}");
            return await response.Content.ReadFromJsonAsync<ServiceResponse<bool>>()
                   ?? ServiceResponse<bool>.Fail("Failed to delete image.");
        }
    }
}
