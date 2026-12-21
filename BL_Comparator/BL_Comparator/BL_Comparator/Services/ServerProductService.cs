using BL_Comparator.Data;
using BL_Comparator.Entities;
using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Common;
using BL_Comparator.Shared.DTOs.Products;
using BL_Comparator.Shared.DTOs.Search;
using BL_Comparator.Shared.Enums;
using BL_Comparator.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Comparator.Services
{
    public class ServerProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly ICloudinaryService _cloudinaryService;

        public ServerProductService(AppDbContext context, ICloudinaryService cloudinaryService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<ServiceResponse<ProductSearchResponse>> SearchAsync(ProductSearchRequest request)
        {
            var baseQuery = _context.Products
                .AsNoTracking()
                .Where(p => !p.IsDeleted && !p.Category.IsDeleted && !p.Brand.IsDeleted);

            // Text search across Name, SKU, Model, Brand, and Description
            if (!string.IsNullOrWhiteSpace(request.Query))
            {
                var term = request.Query.Trim().ToLower();
                baseQuery = baseQuery.Where(p =>
                    p.Name.ToLower().Contains(term) ||
                    p.Sku.ToLower().Contains(term) ||
                    (p.Model != null && p.Model.ToLower().Contains(term)) ||
                    p.Brand.Name.ToLower().Contains(term) ||
                    (p.ShortDescription != null && p.ShortDescription.ToLower().Contains(term)));
            }

            if (request.CategoryId.HasValue)
                baseQuery = baseQuery.Where(p => p.CategoryId == request.CategoryId.Value);

            if (request.InStockOnly)
                baseQuery = baseQuery.Where(p => p.StockQuantity > 0);

            if (request.MinPrice.HasValue)
                baseQuery = baseQuery.Where(p => (p.DiscountPrice ?? p.BasePrice) >= request.MinPrice.Value);

            if (request.MaxPrice.HasValue)
                baseQuery = baseQuery.Where(p => (p.DiscountPrice ?? p.BasePrice) <= request.MaxPrice.Value);

            // Build Brand facets before applying BrandIds filter so user sees all matching brands
            var brandFacets = await baseQuery
                .GroupBy(p => new { p.BrandId, p.Brand.Name })
                .Select(g => new BrandFacetDto
                {
                    BrandId = g.Key.BrandId,
                    BrandName = g.Key.Name,
                    Count = g.Count()
                })
                .OrderBy(b => b.BrandName)
                .ToListAsync();

            if (request.BrandIds.Count > 0)
                baseQuery = baseQuery.Where(p => request.BrandIds.Contains(p.BrandId));

            // Dynamic attribute facet filtering
            foreach (var filter in request.AttributeFilters.Where(f => f.Value.Count > 0))
            {
                var attrDefId = filter.Key;
                var allowedValues = filter.Value;
                baseQuery = baseQuery.Where(p => p.AttributeValues.Any(av =>
                    av.AttributeDefinitionId == attrDefId && allowedValues.Contains(av.Value)));
            }

            // Build Attribute facets when a category is selected
            var attributeFacets = new List<AttributeFacetDto>();
            if (request.CategoryId.HasValue)
            {
                var filterableDefs = await _context.AttributeDefinitions
                    .AsNoTracking()
                    .Where(ad => !ad.IsDeleted && ad.CategoryId == request.CategoryId.Value && ad.IsFilterable)
                    .OrderBy(ad => ad.DisplayOrder)
                    .ToListAsync();

                var matchingProductIds = await baseQuery.Select(p => p.Id).ToListAsync();

                var rawValues = await _context.ProductAttributeValues
                    .AsNoTracking()
                    .Where(pav => matchingProductIds.Contains(pav.ProductId))
                    .Select(pav => new { pav.AttributeDefinitionId, pav.Value })
                    .ToListAsync();

                foreach (var def in filterableDefs)
                {
                    var options = rawValues
                        .Where(v => v.AttributeDefinitionId == def.Id)
                        .GroupBy(v => v.Value)
                        .Select(g => new FacetOptionDto { Value = g.Key, Count = g.Count() })
                        .OrderBy(o => o.Value)
                        .ToList();

                    if (options.Count > 0)
                    {
                        attributeFacets.Add(new AttributeFacetDto
                        {
                            AttributeDefinitionId = def.Id,
                            AttributeName = def.Name,
                            Unit = def.Unit,
                            DataType = def.DataType,
                            Options = options
                        });
                    }
                }
            }

            // Price bounds
            var catalogMinPrice = await baseQuery.AnyAsync()
                ? await baseQuery.MinAsync(p => p.DiscountPrice ?? p.BasePrice)
                : 0m;
            var catalogMaxPrice = await baseQuery.AnyAsync()
                ? await baseQuery.MaxAsync(p => p.DiscountPrice ?? p.BasePrice)
                : 0m;

            // Sorting
            baseQuery = request.SortBy switch
            {
                ProductSortOption.PriceAsc => baseQuery.OrderBy(p => p.DiscountPrice ?? p.BasePrice),
                ProductSortOption.PriceDesc => baseQuery.OrderByDescending(p => p.DiscountPrice ?? p.BasePrice),
                ProductSortOption.RatingDesc => baseQuery.OrderByDescending(p => p.Rating),
                ProductSortOption.Newest => baseQuery.OrderByDescending(p => p.CreatedAt),
                _ => baseQuery.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.Rating)
            };

            var totalCount = await baseQuery.CountAsync();
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var products = await baseQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductListItemDto
                {
                    Id = p.Id,
                    Sku = p.Sku,
                    Name = p.Name,
                    Model = p.Model,
                    ShortDescription = p.ShortDescription,
                    ImageUrl = p.ImageUrl,
                    BasePrice = p.BasePrice,
                    DiscountPrice = p.DiscountPrice,
                    LowestTierUnitPrice = p.PriceTiers.Any()
                        ? p.PriceTiers.Min(pt => pt.UnitPrice)
                        : (p.DiscountPrice ?? p.BasePrice),
                    MinOrderQuantity = p.MinOrderQuantity,
                    StockQuantity = p.StockQuantity,
                    Rating = p.Rating,
                    IsFeatured = p.IsFeatured,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    BrandId = p.BrandId,
                    BrandName = p.Brand.Name,
                    AverageLeadTimeDays = p.Brand.AverageLeadTimeDays,
                    KeySpecs = p.AttributeValues
                        .Where(av => !av.AttributeDefinition.IsDeleted)
                        .OrderBy(av => av.AttributeDefinition.DisplayOrder)
                        .Take(3)
                        .Select(av => new ProductAttributeValueDto
                        {
                            AttributeDefinitionId = av.AttributeDefinitionId,
                            AttributeName = av.AttributeDefinition.Name,
                            Unit = av.AttributeDefinition.Unit,
                            DataType = av.AttributeDefinition.DataType,
                            HigherIsBetter = av.AttributeDefinition.HigherIsBetter,
                            Value = av.Value
                        }).ToList()
                })
                .ToListAsync();

            return ServiceResponse<ProductSearchResponse>.Ok(new ProductSearchResponse
            {
                Results = new PagedResult<ProductListItemDto>
                {
                    Items = products,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                },
                BrandFacets = brandFacets,
                AttributeFacets = attributeFacets,
                CatalogMinPrice = catalogMinPrice,
                CatalogMaxPrice = catalogMaxPrice
            });
        }

        public async Task<ServiceResponse<ProductDetailDto>> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.Id == id)
                .Select(p => new ProductDetailDto
                {
                    Id = p.Id,
                    Sku = p.Sku,
                    Name = p.Name,
                    Model = p.Model,
                    ShortDescription = p.ShortDescription,
                    ImageUrl = p.ImageUrl,
                    ImagePublicId = p.ImagePublicId,
                    BasePrice = p.BasePrice,
                    DiscountPrice = p.DiscountPrice,
                    LowestTierUnitPrice = p.PriceTiers.Any()
                        ? p.PriceTiers.Min(pt => pt.UnitPrice)
                        : (p.DiscountPrice ?? p.BasePrice),
                    MinOrderQuantity = p.MinOrderQuantity,
                    StockQuantity = p.StockQuantity,
                    Rating = p.Rating,
                    IsFeatured = p.IsFeatured,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    BrandId = p.BrandId,
                    BrandName = p.Brand.Name,
                    AverageLeadTimeDays = p.Brand.AverageLeadTimeDays,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    Attributes = p.AttributeValues
                        .Where(av => !av.AttributeDefinition.IsDeleted)
                        .OrderBy(av => av.AttributeDefinition.DisplayOrder)
                        .Select(av => new ProductAttributeValueDto
                        {
                            AttributeDefinitionId = av.AttributeDefinitionId,
                            AttributeName = av.AttributeDefinition.Name,
                            Unit = av.AttributeDefinition.Unit,
                            DataType = av.AttributeDefinition.DataType,
                            HigherIsBetter = av.AttributeDefinition.HigherIsBetter,
                            Value = av.Value
                        }).ToList(),
                    PriceTiers = p.PriceTiers
                        .OrderBy(pt => pt.MinQuantity)
                        .Select(pt => new ProductPriceTierDto
                        {
                            Id = pt.Id,
                            MinQuantity = pt.MinQuantity,
                            MaxQuantity = pt.MaxQuantity,
                            UnitPrice = pt.UnitPrice
                        }).ToList()
                }).FirstOrDefaultAsync();

            return product == null
            ? ServiceResponse<ProductDetailDto>.Fail("Product not found.")
            : ServiceResponse<ProductDetailDto>.Ok(product);
        }

        public async Task<ServiceResponse<ProductDetailDto>> CreateAsync(ProductUpsertDto dto)
        {
            if (await _context.Products.AnyAsync(p => p.Sku == dto.Sku.Trim()))
                return ServiceResponse<ProductDetailDto>.Fail("A product with this SKU already exists.");
            var product = new Product
            {
                Sku = dto.Sku.Trim(),
                Name = dto.Name.Trim(),
                Model = dto.Model?.Trim(),
                ShortDescription = dto.ShortDescription?.Trim(),
                ImageUrl = dto.ImageUrl,
                ImagePublicId = dto.ImagePublicId,
                BasePrice = dto.BasePrice,
                DiscountPrice = dto.DiscountPrice,
                MinOrderQuantity = dto.MinOrderQuantity,
                StockQuantity = dto.StockQuantity,
                Rating = dto.Rating,
                IsFeatured = dto.IsFeatured,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                AttributeValues = dto.Attributes
                    .Where(a => !string.IsNullOrWhiteSpace(a.Value))
                    .Select(a => new ProductAttributeValue
                    {
                        AttributeDefinitionId = a.AttributeDefinitionId,
                        Value = a.Value.Trim()
                    }).ToList(),
                        PriceTiers = dto.PriceTiers
                    .OrderBy(pt => pt.MinQuantity)
                    .Select(pt => new ProductPriceTier
                    {
                        MinQuantity = pt.MinQuantity,
                        MaxQuantity = pt.MaxQuantity,
                        UnitPrice = pt.UnitPrice
                    }).ToList()
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return await GetByIdAsync(product.Id);
        }

        public async Task<ServiceResponse<ProductDetailDto>> UpdateAsync(int id, ProductUpsertDto dto)
        {
            var product = await _context.Products
            .Include(p => p.AttributeValues)
            .Include(p => p.PriceTiers)
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.Id == id);

            if (product == null)
                return ServiceResponse<ProductDetailDto>.Fail("Product not found.");
            
            if (await _context.Products.AnyAsync(p => p.Id != id && p.Sku == dto.Sku.Trim()))
                return ServiceResponse<ProductDetailDto>.Fail("Another product already uses this SKU.");
            
            // If image was replaced on Cloudinary, clean up old image
            if (!string.IsNullOrWhiteSpace(product.ImagePublicId) && product.ImagePublicId != dto.ImagePublicId)
            {
                await _cloudinaryService.DeleteImageAsync(product.ImagePublicId);
            }
            
            product.Sku = dto.Sku.Trim();
            product.Name = dto.Name.Trim();
            product.Model = dto.Model?.Trim();
            product.ShortDescription = dto.ShortDescription?.Trim();
            product.ImageUrl = dto.ImageUrl;
            product.ImagePublicId = dto.ImagePublicId;
            product.BasePrice = dto.BasePrice;
            product.DiscountPrice = dto.DiscountPrice;
            product.MinOrderQuantity = dto.MinOrderQuantity;
            product.StockQuantity = dto.StockQuantity;
            product.Rating = dto.Rating;
            product.IsFeatured = dto.IsFeatured;
            product.CategoryId = dto.CategoryId;
            product.BrandId = dto.BrandId;
            product.UpdatedAt = DateTime.UtcNow;

            // Replace attribute values cleanly
            _context.ProductAttributeValues.RemoveRange(product.AttributeValues);
            product.AttributeValues = dto.Attributes
                .Where(a => !string.IsNullOrWhiteSpace(a.Value))
                .Select(a => new ProductAttributeValue
                {
                    ProductId = product.Id,
                    AttributeDefinitionId = a.AttributeDefinitionId,
                    Value = a.Value.Trim()
                }).ToList();

            // Replace price tiers cleanly
            _context.ProductPriceTiers.RemoveRange(product.PriceTiers);
            product.PriceTiers = dto.PriceTiers
                .OrderBy(pt => pt.MinQuantity)
                .Select(pt => new ProductPriceTier
                {
                    ProductId = product.Id,
                    MinQuantity = pt.MinQuantity,
                    MaxQuantity = pt.MaxQuantity,
                    UnitPrice = pt.UnitPrice
                }).ToList();

            await _context.SaveChangesAsync();
            return await GetByIdAsync(product.Id);
        }

        public async Task<ServiceResponse<bool>> DeleteAsync(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => !p.IsDeleted && p.Id == id);
            if (product == null)
                return ServiceResponse<bool>.Fail("Product not found.");
            
            if (!string.IsNullOrWhiteSpace(product.ImagePublicId))
            {
                await _cloudinaryService.DeleteImageAsync(product.ImagePublicId);
            }
            
            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            return ServiceResponse<bool>.Ok(true, "Product deleted successfully.");
        }
    }
}

