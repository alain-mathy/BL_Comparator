using BL_Comparator.Data;
using BL_Comparator.Entities;
using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Comparisons;
using BL_Comparator.Shared.Enums;
using BL_Comparator.Shared.Interfaces;
using System.Globalization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace BL_Comparator.Services
{
    public class ServerComparisonService : IComparisonService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ServerComparisonService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ServiceResponse<ComparisonMatrixDto>> BuildMatrixAsync(List<int> productIds, int targetQuantity = 1)
        {
            var distinctIds = productIds.Distinct().Take(5).ToList();
            if (distinctIds.Count < 2)
                return ServiceResponse<ComparisonMatrixDto>.Fail("Select at least 2 products to compare.");

            targetQuantity = Math.Max(1, targetQuantity);

            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Brand)
                .Include(p => p.Category)
                    .ThenInclude(c => c.AttributeDefinitions)
                .Include(p => p.AttributeValues)
                .Include(p => p.PriceTiers)
                .Where(p => !p.IsDeleted && distinctIds.Contains(p.Id))
                .ToListAsync();

            if (products.Count < 2)
                return ServiceResponse<ComparisonMatrixDto>.Fail("Not enough valid products found for comparison.");

            // Keep requested order
            products = distinctIds
                .Select(id => products.FirstOrDefault(p => p.Id == id))
                .Where(p => p != null)
                .Cast<Product>()
                .ToList();

            var columns = products.Select(p =>
            {
                var effectiveUnitPrice = CalculateEffectiveUnitPrice(p, targetQuantity);
                return new ComparisonProductColumnDto
                {
                    ProductId = p.Id,
                    Sku = p.Sku,
                    Name = p.Name,
                    BrandName = p.Brand.Name,
                    CategoryName = p.Category.Name,
                    ImageUrl = p.ImageUrl,
                    BasePrice = p.DiscountPrice ?? p.BasePrice,
                    EffectiveUnitPrice = effectiveUnitPrice,
                    TotalPriceForQuantity = effectiveUnitPrice * targetQuantity,
                    MinOrderQuantity = p.MinOrderQuantity,
                    MeetsMinOrderQuantity = targetQuantity >= p.MinOrderQuantity,
                    StockQuantity = p.StockQuantity,
                    AverageLeadTimeDays = p.Brand.AverageLeadTimeDays,
                    Rating = p.Rating
                };
            }).ToList();

            // Gather all unique attribute definitions across compared products
            var allDefinitions = products
                .SelectMany(p => p.Category.AttributeDefinitions.Where(ad => !ad.IsDeleted))
                .GroupBy(ad => ad.Id)
                .Select(g => g.First())
                .OrderBy(ad => ad.DisplayOrder)
                .ToList();

            var rows = new List<ComparisonAttributeRowDto>();

            foreach (var def in allDefinitions)
            {
                var row = new ComparisonAttributeRowDto
                {
                    AttributeDefinitionId = def.Id,
                    AttributeName = def.Name,
                    Unit = def.Unit,
                    DataType = def.DataType,
                    HigherIsBetter = def.HigherIsBetter
                };

                var numericValues = new Dictionary<int, decimal>();

                foreach (var product in products)
                {
                    var attrVal = product.AttributeValues.FirstOrDefault(av => av.AttributeDefinitionId == def.Id);
                    var raw = attrVal?.Value ?? "-";

                    row.ValuesByProductId[product.Id] = new ComparisonCellDto { RawValue = raw };

                    if (attrVal != null && def.HigherIsBetter.HasValue)
                    {
                        if ((def.DataType == AttributeDataType.Number || def.DataType == AttributeDataType.Decimal) &&
                            decimal.TryParse(attrVal.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var num))
                        {
                            numericValues[product.Id] = num;
                        }
                        else if (def.DataType == AttributeDataType.Boolean &&
                                 bool.TryParse(attrVal.Value, out var bVal))
                        {
                            numericValues[product.Id] = bVal ? 1m : 0m;
                        }
                    }
                }

                // Highlight winning cells if values differ
                if (def.HigherIsBetter.HasValue && numericValues.Count >= 2 && numericValues.Values.Distinct().Count() > 1)
                {
                    var winningValue = def.HigherIsBetter.Value
                        ? numericValues.Values.Max()
                        : numericValues.Values.Min();

                    foreach (var kvp in numericValues.Where(k => k.Value == winningValue))
                    {
                        row.ValuesByProductId[kvp.Key].IsWinner = true;
                    }
                }

                rows.Add(row);
            }

            var bestPriceCol = columns.OrderBy(c => c.TotalPriceForQuantity).FirstOrDefault();
            var fastestCol = columns.OrderBy(c => c.AverageLeadTimeDays).FirstOrDefault();

            return ServiceResponse<ComparisonMatrixDto>.Ok(new ComparisonMatrixDto
            {
                TargetQuantity = targetQuantity,
                Products = columns,
                AttributeRows = rows,
                BestTotalPriceProductId = bestPriceCol?.ProductId,
                FastestDeliveryProductId = fastestCol?.ProductId
            });
        }

        public async Task<ServiceResponse<List<SavedComparisonDto>>> GetUserSavedComparisonsAsync()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return ServiceResponse<List<SavedComparisonDto>>.Fail("User not authenticated.");

            var items = await _context.SavedComparisons
                .AsNoTracking()
                .Where(sc => sc.UserId == userId.Value)
                .OrderByDescending(sc => sc.CreatedAt)
                .ToListAsync();

            var dtos = items.Select(sc => new SavedComparisonDto
            {
                Id = sc.Id,
                Title = sc.Title,
                Notes = sc.Notes,
                ProductIds = sc.ProductIdsCsv
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList(),
                TargetQuantity = sc.TargetQuantity,
                CreatedAt = sc.CreatedAt,
                UpdatedAt = sc.UpdatedAt
            }).ToList();

            return ServiceResponse<List<SavedComparisonDto>>.Ok(dtos);
        }

        public async Task<ServiceResponse<SavedComparisonDto>> SaveComparisonAsync(SaveComparisonRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return ServiceResponse<SavedComparisonDto>.Fail("User not authenticated.");

            var distinctIds = request.ProductIds.Distinct().Take(5).ToList();
            if (distinctIds.Count < 2)
                return ServiceResponse<SavedComparisonDto>.Fail("At least 2 products are required.");

            var entity = new SavedComparison
            {
                Title = request.Title.Trim(),
                Notes = request.Notes?.Trim(),
                ProductIdsCsv = string.Join(',', distinctIds),
                TargetQuantity = request.TargetQuantity,
                UserId = userId.Value
            };

            _context.SavedComparisons.Add(entity);
            await _context.SaveChangesAsync();

            return ServiceResponse<SavedComparisonDto>.Ok(new SavedComparisonDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Notes = entity.Notes,
                ProductIds = distinctIds,
                TargetQuantity = entity.TargetQuantity,
                CreatedAt = entity.CreatedAt
            }, "Comparison saved.");
        }

        public async Task<ServiceResponse<bool>> DeleteSavedComparisonAsync(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return ServiceResponse<bool>.Fail("User not authenticated.");

            var entity = await _context.SavedComparisons
                .FirstOrDefaultAsync(sc => sc.Id == id && sc.UserId == userId.Value);

            if (entity == null)
                return ServiceResponse<bool>.Fail("Saved comparison not found.");

            _context.SavedComparisons.Remove(entity);
            await _context.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Saved comparison removed.");
        }

        private static decimal CalculateEffectiveUnitPrice(Product product, int quantity)
        {
            var standardPrice = product.DiscountPrice ?? product.BasePrice;

            var matchingTier = product.PriceTiers
                .Where(t => quantity >= t.MinQuantity && (!t.MaxQuantity.HasValue || quantity <= t.MaxQuantity.Value))
                .OrderBy(t => t.UnitPrice)
                .FirstOrDefault();

            return matchingTier != null
                ? Math.Min(standardPrice, matchingTier.UnitPrice) : standardPrice;
        }

        private int? GetCurrentUserId()
        {
            var claim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }
    }
}
