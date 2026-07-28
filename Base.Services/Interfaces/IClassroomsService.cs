using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IClassroomsService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user has no teacher profile.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.ForbiddenException">
        /// Thrown when the teacher is not scheduled to teach in this classroom.
        /// </exception>
        Task<List<StudentDto>> GetStudentsInClassroomAsync(string? userId, string classroomId);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id is missing.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no teacher profile exists for the user.
        /// </exception>
        Task<List<ClassroomDTO>> GetClassroomsOfCurrentTeacherAsync(string? userId);
    }
}
