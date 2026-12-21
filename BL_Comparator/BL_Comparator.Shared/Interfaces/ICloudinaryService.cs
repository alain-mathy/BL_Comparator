using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Comparator.Shared.Interfaces
{
    public interface ICloudinaryService
    {
        Task<ServiceResponse<CloudinaryUploadResultDto>> UploadImageAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string folder = "products");

        Task<ServiceResponse<bool>> DeleteImageAsync(string publicId);
    }
}
