using BL_Comparator.Data;
using BL_Comparator.Entities;
using BL_Comparator.Shared.DTOs.Auth;
using BL_Comparator.Shared.DTOs.Brands;
using BL_Comparator.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Comparator.Services
{
    public class ServerBrandService : IBrandService
    {
        private readonly AppDbContext _context;

        public ServerBrandService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<List<BrandDto>>> GetAllAsync()
        {
            var brands = await _context.Brands
                .Where(b => !b.IsDeleted)
                .OrderBy(b => b.Name)
                .Select(b => new BrandDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    Slug = b.Slug,
                    LogoUrl = b.LogoUrl,
                    Country = b.Country,
                    WebsiteUrl = b.WebsiteUrl,
                    AverageLeadTimeDays = b.AverageLeadTimeDays,
                    ProductCount = b.Products.Count(p => !p.IsDeleted)
                })
                .ToListAsync();

            return ServiceResponse<List<BrandDto>>.Ok(brands);
        }

        public async Task<ServiceResponse<BrandDto>> GetByIdAsync(int id)
        {
            var brand = await _context.Brands
                .Where(b => !b.IsDeleted && b.Id == id)
                .Select(b => new BrandDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    Slug = b.Slug,
                    LogoUrl = b.LogoUrl,
                    Country = b.Country,
                    WebsiteUrl = b.WebsiteUrl,
                    AverageLeadTimeDays = b.AverageLeadTimeDays,
                    ProductCount = b.Products.Count(p => !p.IsDeleted)
                })
                .FirstOrDefaultAsync();

            return brand == null
                ? ServiceResponse<BrandDto>.Fail("Brand not found.")
                : ServiceResponse<BrandDto>.Ok(brand);
        }

        public async Task<ServiceResponse<BrandDto>> CreateAsync(BrandUpsertDto dto)
        {
            var slug = GenerateSlug(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);

            if (await _context.Brands.AnyAsync(b => b.Slug == slug))
                return ServiceResponse<BrandDto>.Fail("A brand with this slug already exists.");

            var brand = new Brand
            {
                Name = dto.Name.Trim(),
                Slug = slug,
                Country = dto.Country?.Trim(),
                WebsiteUrl = dto.WebsiteUrl?.Trim(),
                AverageLeadTimeDays = dto.AverageLeadTimeDays
            };

            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(brand.Id);
        }

        public async Task<ServiceResponse<BrandDto>> UpdateAsync(int id, BrandUpsertDto dto)
        {
            var brand = await _context.Brands.FirstOrDefaultAsync(b => !b.IsDeleted && b.Id == id);
            if (brand == null)
                return ServiceResponse<BrandDto>.Fail("Brand not found.");

            var slug = GenerateSlug(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);
            if (await _context.Brands.AnyAsync(b => b.Id != id && b.Slug == slug))
                return ServiceResponse<BrandDto>.Fail("Another brand already uses this slug.");

            brand.Name = dto.Name.Trim();
            brand.Slug = slug;
            brand.Country = dto.Country?.Trim();
            brand.WebsiteUrl = dto.WebsiteUrl?.Trim();
            brand.AverageLeadTimeDays = dto.AverageLeadTimeDays;

            await _context.SaveChangesAsync();
            return await GetByIdAsync(brand.Id);
        }

        public async Task<ServiceResponse<bool>> DeleteAsync(int id)
        {
            var brand = await _context.Brands
                .Include(b => b.Products)
                .FirstOrDefaultAsync(b => !b.IsDeleted && b.Id == id);

            if (brand == null)
                return ServiceResponse<bool>.Fail("Brand not found.");

            if (brand.Products.Any(p => !p.IsDeleted))
                return ServiceResponse<bool>.Fail("Cannot delete a brand that still has active products.");

            brand.IsDeleted = true;
            await _context.SaveChangesAsync();

            return ServiceResponse<bool>.Ok(true, "Brand deleted successfully.");
        }

        private static string GenerateSlug(string input) =>
            input.Trim().ToLowerInvariant().Replace(" ", "-");
    }
}
