using BL_Comparator.Data;
using BL_Comparator.Entities;
using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Categories;
using BL_Comparator.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Comparator.Services
{
    public class ServerCategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public ServerCategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<CategoryDto>>> GetAllAsync()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    Description = c.Description,
                    IconSvg = c.IconSvg,
                    ProductCount = c.Products.Count(p => !p.IsDeleted),
                    AttributeDefinitions = c.AttributeDefinitions
                        .Where(a => !a.IsDeleted)
                        .OrderBy(a => a.DisplayOrder)
                        .Select(a => new AttributeDefinitionDto
                        {
                            Id = a.Id,
                            Name = a.Name,
                            Unit = a.Unit,
                            DataType = a.DataType,
                            IsFilterable = a.IsFilterable,
                            HigherIsBetter = a.HigherIsBetter,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                })
                .ToListAsync();

            return ServiceResponse<List<CategoryDto>>.Ok(categories);
        }

        public async Task<ServiceResponse<CategoryDto>> GetByIdAsync(int id)
        {
            var category = await _context.Categories
                .Where(c => !c.IsDeleted && c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    Description = c.Description,
                    IconSvg = c.IconSvg,
                    ProductCount = c.Products.Count(p => !p.IsDeleted),
                    AttributeDefinitions = c.AttributeDefinitions
                        .Where(a => !a.IsDeleted)
                        .OrderBy(a => a.DisplayOrder)
                        .Select(a => new AttributeDefinitionDto
                        {
                            Id = a.Id,
                            Name = a.Name,
                            Unit = a.Unit,
                            DataType = a.DataType,
                            IsFilterable = a.IsFilterable,
                            HigherIsBetter = a.HigherIsBetter,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            return category == null
                ? ServiceResponse<CategoryDto>.Fail("Category not found.")
                : ServiceResponse<CategoryDto>.Ok(category);
        }

        public async Task<ServiceResponse<CategoryDto>> CreateAsync(CategoryUpsertDto dto)
        {
            var slug = GenerateSlug(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);
            if (await _context.Categories.AnyAsync(c => c.Slug == slug))
                return ServiceResponse<CategoryDto>.Fail("A category with this slug already exists.");

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Slug = slug,
                Description = dto.Description?.Trim(),
                IconSvg = dto.IconSvg?.Trim(),
                AttributeDefinitions = dto.AttributeDefinitions.Select((a, idx) => new AttributeDefinition
                {
                    Name = a.Name.Trim(),
                    Unit = a.Unit?.Trim(),
                    DataType = a.DataType,
                    IsFilterable = a.IsFilterable,
                    HigherIsBetter = a.HigherIsBetter,
                    DisplayOrder = a.DisplayOrder > 0 ? a.DisplayOrder : idx + 1
                }).ToList()
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(category.Id);
        }

        public async Task<ServiceResponse<CategoryDto>> UpdateAsync(int id, CategoryUpsertDto dto)
        {
            var category = await _context.Categories
                .Include(c => c.AttributeDefinitions)
                .FirstOrDefaultAsync(c => !c.IsDeleted && c.Id == id);

            if (category == null)
                return ServiceResponse<CategoryDto>.Fail("Category not found.");

            var slug = GenerateSlug(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);
            if (await _context.Categories.AnyAsync(c => c.Id != id && c.Slug == slug))
                return ServiceResponse<CategoryDto>.Fail("Another category already uses this slug.");

            category.Name = dto.Name.Trim();
            category.Slug = slug;
            category.Description = dto.Description?.Trim();
            category.IconSvg = dto.IconSvg?.Trim();

            // Sync AttributeDefinitions (soft-delete removed ones, update existing, add new)
            var incomingIds = dto.AttributeDefinitions.Where(a => a.Id.HasValue).Select(a => a.Id!.Value).ToHashSet();

            foreach (var existingAttr in category.AttributeDefinitions.Where(a => !a.IsDeleted))
            {
                if (!incomingIds.Contains(existingAttr.Id))
                {
                    existingAttr.IsDeleted = true;
                }
            }

            foreach (var (attrDto, idx) in dto.AttributeDefinitions.Select((item, index) => (item, index)))
            {
                if (attrDto.Id.HasValue)
                {
                    var existing = category.AttributeDefinitions.FirstOrDefault(a => a.Id == attrDto.Id.Value);
                    if (existing != null)
                    {
                        existing.Name = attrDto.Name.Trim();
                        existing.Unit = attrDto.Unit?.Trim();
                        existing.DataType = attrDto.DataType;
                        existing.IsFilterable = attrDto.IsFilterable;
                        existing.HigherIsBetter = attrDto.HigherIsBetter;
                        existing.DisplayOrder = attrDto.DisplayOrder > 0 ? attrDto.DisplayOrder : idx + 1;
                        existing.IsDeleted = false;
                    }
                }
                else
                {
                    category.AttributeDefinitions.Add(new AttributeDefinition
                    {
                        Name = attrDto.Name.Trim(),
                        Unit = attrDto.Unit?.Trim(),
                        DataType = attrDto.DataType,
                        IsFilterable = attrDto.IsFilterable,
                        HigherIsBetter = attrDto.HigherIsBetter,
                        DisplayOrder = attrDto.DisplayOrder > 0 ? attrDto.DisplayOrder : idx + 1
                    });
                }
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(category.Id);
        }

        public async Task<ServiceResponse<bool>> DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => !c.IsDeleted && c.Id == id);

            if (category == null)
                return ServiceResponse<bool>.Fail("Category not found.");

            if (category.Products.Any(p => !p.IsDeleted))
                return ServiceResponse<bool>.Fail("Cannot delete a category that still contains active products.");

            category.IsDeleted = true;
            await _context.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Category deleted successfully.");
        }

        private static string GenerateSlug(string input) =>
            input.Trim().ToLowerInvariant().Replace(" ", "-");
    }
}
