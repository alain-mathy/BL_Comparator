using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Products;
using BL_Comparator.Shared.DTOs.Search;
using BL_Comparator.Shared.Enums;
using BL_Comparator.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Comparator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost("search")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<ProductSearchResponse>>> Search([FromBody] ProductSearchRequest request)
        {
            var result = await _productService.SearchAsync(request);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<ProductDetailDto>>> GetById(int id)
        {
            var result = await _productService.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
        public async Task<ActionResult<ServiceResponse<ProductDetailDto>>> Create([FromBody] ProductUpsertDto dto)
        {
            var result = await _productService.CreateAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
        public async Task<ActionResult<ServiceResponse<ProductDetailDto>>> Update(int id, [FromBody] ProductUpsertDto dto)
        {
            var result = await _productService.UpdateAsync(id, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<ServiceResponse<bool>>> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
