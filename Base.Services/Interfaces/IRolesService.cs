using Base.API.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IRolesService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when the role already exists, or role creation fails.
        /// </exception>
        Task CreateRoleAsync(string roleName);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no roles are currently defined.
        /// </exception>
        List<RoleDTO> GetRoles();

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the role does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when role deletion fails.
        /// </exception>
        Task DeleteRoleAsync(string roleName);
    }
}
