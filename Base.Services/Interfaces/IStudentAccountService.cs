using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IStudentAccountService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id cannot be identified.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when creating the student user account fails.
        /// </exception>
        /// <returns>The newly created student user's Id.</returns>
        Task<string> CreateStudentAccountAsync(CreateStudentRequestDTO request, string? schoolAdminUserId);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user cannot be identified.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no school admin profile exists for the caller, or no students are found for the school.
        /// </exception>
        Task<List<UserDto>> GetStudentsBySchoolIdAsync(string? schoolAdminUserId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the student does not exist.
        /// </exception>
        Task<UserDto> GetStudentByIdAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the student does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when deleting the student user account fails.
        /// </exception>
        Task DeleteStudentByIdAsync(string id);
    }
}
