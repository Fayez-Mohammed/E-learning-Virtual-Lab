using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface ITeacherAccountService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id cannot be identified.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when creating the teacher user account fails.
        /// </exception>
        Task CreateTeacherAccountAsync(CreateTeacherRequestDTO request, string? schoolAdminUserId);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user cannot be identified.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no school admin profile exists for the caller, or no teachers are found for the school.
        /// </exception>
        Task<List<UserDto>> GetTeachersBySchoolIdAsync(string? schoolAdminUserId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the teacher does not exist.
        /// </exception>
        Task<UserDto> GetTeacherByIdAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when updating the teacher user account fails.
        /// </exception>
        Task UpdateTeacherByIdAsync(UpdateUserRequestWithIdDTO request);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the teacher does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when deleting the teacher user account fails.
        /// </exception>
        Task DeleteTeacherByIdAsync(string id);
    }
}
