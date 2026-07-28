using Base.API.DTOs;
using Base.DAL.Models.SystemModels;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface ISubjectsAdminService
    {
        Task<List<Subject>> AddSubjectsAsync(List<SubjectDTO> subjectsDTO);

        Task<List<SubjectRequestDTO>> GetSubjectsByEducationalStageIdAsync(string educationalStageId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the subject does not exist.
        /// </exception>
        Task<SubjectRequestDTO> UpdateSubjectByIdAsync(SubjectRequestDTO subject);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the subject does not exist.
        /// </exception>
        Task DeleteSubjectByIdAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when the teacher, or any of the given subjects, does not exist.
        /// </exception>
        Task AddSubjectsToTeacherAsync(TeacherSubjectsDTO dto);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the teacher-subject association does not exist.
        /// </exception>
        Task RemoveSubjectsFromTeacherByTeacherSubjectIdAsync(string teacherSubjectId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no subjects are found for the specified teacher.
        /// </exception>
        Task UpdateSubjectsForTeacherAsync(TeacherSubjectsDTO teacherSubjectsDTO);
    }
}
