using BL_Comparator.Services;
using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Common;
using BL_Comparator.Shared.Enums;
using BL_Comparator.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Comparator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
    public class UploadsController : ControllerBase
    {
        private readonly ICloudinaryService _cloudinaryService;

        public UploadsController(ICloudinaryService cloudinaryService)
        {
            _cloudinaryService = cloudinaryService;
        }

        [HttpPost("image")]
        public async Task<ActionResult<ServiceResponse<CloudinaryUploadResultDto>>> UploadImage(IFormFile file, [FromQuery] string folder = "products")
        {
            if (file == null || file.Length == 0)
                return BadRequest(ServiceResponse<CloudinaryUploadResultDto>.Fail("No file provided."));

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(ext))
                return BadRequest(ServiceResponse<CloudinaryUploadResultDto>.Fail("Invalid image format. Allowed: JPG, JPEG, PNG, WEBP."));

            if (file.Length > 5 * 1024 * 1024) // 5 MB max
                return BadRequest(ServiceResponse<CloudinaryUploadResultDto>.Fail("File size exceeds 5 MB limit."));

            await using var stream = file.OpenReadStream();
            var result = await _cloudinaryService.UploadImageAsync(
                stream,
                file.FileName,
                file.ContentType,
                folder);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("image")]
        public async Task<ActionResult<ServiceResponse<bool>>> DeleteImage([FromQuery] string publicId)
        {
            var result = await _cloudinaryService.DeleteImageAsync(publicId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
