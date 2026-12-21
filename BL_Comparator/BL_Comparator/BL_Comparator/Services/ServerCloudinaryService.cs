using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Common;
using BL_Comparator.Shared.Interfaces;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Identity.Client.NativeInterop;

namespace BL_Comparator.Services
{
    public class ServerCloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        private readonly string? _uploadPreset;

        public ServerCloudinaryService(IConfiguration config)
        {
            var account = new CloudinaryDotNet.Account(
                config["Cloudinary:CloudName"],
                config["Cloudinary:ApiKey"],
                config["Cloudinary:ApiSecret"]
            );
            _cloudinary = new Cloudinary(account) { Api = { Secure = true } };
            _uploadPreset = config["Cloudinary:UploadPreset"];
        }

        public async Task<ServiceResponse<CloudinaryUploadResultDto>> UploadImageAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string folder = "products")
        {
            if (fileStream == null || fileStream.Length == 0)
                return ServiceResponse<CloudinaryUploadResultDto>.Fail("No file provided.");

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName, fileStream),
                UploadPreset = _uploadPreset,
                Folder = string.IsNullOrWhiteSpace(folder) ? null : folder
            };

            var result = await _cloudinary.UploadAsync(uploadParams);

            if (result.Error != null)
                return ServiceResponse<CloudinaryUploadResultDto>.Fail(result.Error.Message);

            return ServiceResponse<CloudinaryUploadResultDto>.Ok(new CloudinaryUploadResultDto
            {
                Url = result.SecureUrl.ToString(),
                PublicId = result.PublicId
            });
        }

        public async Task<ServiceResponse<bool>> DeleteImageAsync(string publicId)
        {
            if (string.IsNullOrWhiteSpace(publicId))
                return ServiceResponse<bool>.Ok(true);

            var deletionParams = new DeletionParams(publicId);
            var result = await _cloudinary.DestroyAsync(deletionParams);

            return result.Result == "ok" || result.Result == "not found"
                ? ServiceResponse<bool>.Ok(true)
                : ServiceResponse<bool>.Fail("Failed to delete image from Cloudinary.");
        }
    }
}
