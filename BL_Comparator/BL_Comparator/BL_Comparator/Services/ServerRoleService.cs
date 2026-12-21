using BL_Comparator.Data;
using BL_Comparator.Shared.DTOs.Role;
using BL_Comparator.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Comparator.Services
{
    public class ServerRoleService(AppDbContext context) : IRoleService
    {
        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            return await context.Roles
                .AsNoTracking()
                .OrderBy(r => r.Id)
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    UserCount = r.Users.Count
                })
                .ToListAsync();
        }

        public async Task<RoleDto?> GetRoleByIdAsync(int id)
        {
            return await context.Roles
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    UserCount = r.Users.Count
                })
                .FirstOrDefaultAsync();
        }
    }
}
