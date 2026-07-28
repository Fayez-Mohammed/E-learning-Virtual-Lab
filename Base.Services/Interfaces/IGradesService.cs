using Base.API.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IGradesService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id is missing.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no teacher profile exists for the user.
        /// </exception>
        Task SaveOrUpdateGradesBatchAsync(string? userId, List<StudentGradeDTO> gradeDtos);
    }
}
