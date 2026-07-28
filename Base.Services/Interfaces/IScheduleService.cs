using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IScheduleService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id is missing.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no teacher profile exists for the user.
        /// </exception>
        Task<List<ScheduleDTO>> GetMyScheduleAsync(string? userId);
    }
}
