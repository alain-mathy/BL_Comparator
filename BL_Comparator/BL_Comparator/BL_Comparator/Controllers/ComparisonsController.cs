using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Comparisons;
using BL_Comparator.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Comparator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComparisonsController : ControllerBase
    {
        private readonly IComparisonService _comparisonService;

        public ComparisonsController(IComparisonService comparisonService)
        {
            _comparisonService = comparisonService;
        }

        [HttpGet("matrix")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<ComparisonMatrixDto>>> BuildMatrix(
            [FromQuery] List<int> productIds,
            [FromQuery] int targetQuantity = 1)
        {
            var result = await _comparisonService.BuildMatrixAsync(productIds, targetQuantity);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("saved")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<List<SavedComparisonDto>>>> GetSaved()
        {
            var result = await _comparisonService.GetUserSavedComparisonsAsync();
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        [HttpPost("saved")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<SavedComparisonDto>>> Save([FromBody] SaveComparisonRequest request)
        {
            var result = await _comparisonService.SaveComparisonAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("saved/{id:int}")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<bool>>> DeleteSaved(int id)
        {
            var result = await _comparisonService.DeleteSavedComparisonAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
