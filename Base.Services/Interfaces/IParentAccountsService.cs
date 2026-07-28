using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IParentAccountsService
    {
        /// <returns>The new parent user's Id.</returns>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when Identity user creation fails.
        /// </exception>
        Task<string> CreateParentAccountAsync(CreateParentRequestDTO request);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the parent does not exist.
        /// </exception>
        Task<UserDto> GetParentByIdAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the parent does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when Identity user deletion fails.
        /// </exception>
        Task DeleteParentByIdAsync(string id);
    }
}
