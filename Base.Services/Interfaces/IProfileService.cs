using Base.API.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IProfileService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user or teacher profile cannot be found.
        /// </exception>
        Task<TeacherProfileDTO> GetProfileAsync(string? userId);
    }
}
