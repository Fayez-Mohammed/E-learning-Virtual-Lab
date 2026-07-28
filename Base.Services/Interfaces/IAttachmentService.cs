using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IAttachmentService
    {
        /// <returns>The new attachment's Id.</returns>
        Task<string> CreateAttachmentAsync(AttatchmentDTO attachmentDto);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the attachment does not exist.
        /// </exception>
        Task DeleteAttachmentAsync(string attachmentId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the attachment does not exist.
        /// </exception>
        Task UpdateAttachmentAsync(AttatchmentWithIdDTO attachmentDto);

        Task<List<AttatchmentWithId2DTO>> GetAttachmentsByLessonIdAsync(string lessonId);

        /// <exception cref="Base.Shared.Responses.Exceptions.UnauthorizedException">
        /// Thrown when the calling user id is missing.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no teacher profile exists for the user.
        /// </exception>
        Task<List<TeacherSubjectLessonAttachmentDTO>> GetAllAttachmentsOfCurrentTeacherAsync(string? userId);
    }
}
