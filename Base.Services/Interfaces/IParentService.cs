using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IParentService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no student is linked to the parent.
        /// </exception>
        Task<StudentInfDTO> GetChildInfoAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no student is linked to the parent.
        /// </exception>
        Task<List<StudentGradeDTO>> GetChildGradesAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no student is linked to the parent.
        /// </exception>
        Task<List<AttendanceDTO>> GetChildAttendanceAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no student is linked to the parent, or the child is not currently enrolled in a stage.
        /// </exception>
        Task<List<ChildLessonDTO>> GetChildLessonsAsync(string? userId);

        Task<List<string>> GetChildNotificationsAsync();

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user or parent profile cannot be found.
        /// </exception>
        Task<ParentProfileDTO> GetProfileAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user cannot be found.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when the profile update fails.
        /// </exception>
        Task UpdateProfileAsync(string? userId, UpdateProfileDto model);
    }
}
