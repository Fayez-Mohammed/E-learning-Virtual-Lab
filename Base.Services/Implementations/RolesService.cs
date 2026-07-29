using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Base.API.Services
{
    public class RolesService : IRolesService
    {
        private readonly RoleManager<IdentityRole> roleManager;

        public RolesService(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }

        public async Task CreateRoleAsync(string roleName)
        {
            var exists = await roleManager.RoleExistsAsync(roleName);
            if (exists)
            {
                
                throw new BadRequestException($"Role '{roleName}' already exists.");
            }

            var newRole = new IdentityRole(roleName);
            var result = await roleManager.CreateAsync(newRole);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException(errors);
            }
        }

        public List<RoleDTO> GetRoles()
        {
            var roles = roleManager.Roles
                .Select(r => new RoleDTO { Id = r.Id, Name = r.Name })
                .ToList();

            if (!roles.Any())
                throw new NotFoundException("No roles are currently defined in the system.");

            return roles;
        }

        public async Task DeleteRoleAsync(string roleName)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
                throw new NotFoundException($"Role '{roleName}' does not exist.");

            var result = await roleManager.DeleteAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException(errors);
            }
        }
    }
}
