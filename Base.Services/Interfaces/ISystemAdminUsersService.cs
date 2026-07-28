using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface ISystemAdminUsersService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when creating the system admin user fails.
        /// </exception>
        Task AddSystemAdminUserAsync(CreateUserRequestDTO request);

        Task<UserListDto> GetAllSystemAdminUsersAsync();

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the system admin user does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when deleting the system admin user fails.
        /// </exception>
        Task DeleteSystemAdminUserByIdAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the system admin user does not exist.
        /// </exception>
        Task<UserDto> GetSystemAdminUserByIdAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when updating the system admin user fails.
        /// </exception>
        Task UpdateSystemAdminAsync(UpdateUserRequestWithIdDTO request);
    }
}
