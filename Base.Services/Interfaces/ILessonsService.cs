using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface ILessonsService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id is missing.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no teacher profile exists for the user.
        /// </exception>
        Task<List<SubjectRequestDTO>> GetTeacherSubjectsOfCurrentTeacherAsync(string? userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id is missing.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no teacher profile exists for the user, the TeacherSubject does not belong to them,
        /// or no lessons are found for the specified TeacherSubject.
        /// </exception>
        Task<List<TeacherSubjectLessonRequestWithtslIdDTO>> GetTeacherSubjectLessonsAttachmentsByCurrentTeacherAsync(
            string? userId, string teacherSubjectId);

        Task<List<SubjectRequestDTO>> GetTeacherSubjectsByTeacherIdAsync(string teacherId);

        /// <returns>The new lesson's Id.</returns>
        Task<string> CreateLessonAsync(TeacherSubjectLessonDTO lessonDTO);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the lesson does not exist.
        /// </exception>
        Task UpdateLessonAsync(TeacherSubjectLessonRequestDTO lessonDTO);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the lesson does not exist.
        /// </exception>
        Task DeleteLessonAsync(string lessonId);
    }
}
