using Base.API.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface ISchoolAdminProfileService
    {
        Task<List<SchoolDTO>> GetAllSchoolsAsync();

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id cannot be identified.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no school admin profile exists for the user.
        /// </exception>
        Task<SchoolAdminDTO> GetSchoolAdminProfileAsync(string? userId);
    }
}
