using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IStudentService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the student profile cannot be identified.
        /// </exception>
        Task<object> GetDashboardAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the student profile cannot be identified.
        /// </exception>
        Task<object> GetMyGradesAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the student profile cannot be identified.
        /// </exception>
        Task<object> GetAttendanceAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the student profile cannot be identified.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the student is not enrolled in a classroom.
        /// </exception>
        Task<object> GetMyLessonsAsync(string? userId);

        Task<List<string>> GetNotificationsAsync();

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user or student profile does not exist.
        /// </exception>
        Task<object> GetProfileAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user does not exist.
        /// </exception>
        Task UpdateProfileAsync(string? userId, UpdateProfileDto model);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the student profile cannot be identified.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the student is not enrolled in a classroom.
        /// </exception>
        Task<object> GetScheduleByDayAsync(string? userId, int day);
    }
}
