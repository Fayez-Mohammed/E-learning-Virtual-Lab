using Base.API.DTOs;
using Base.DAL.Models.SystemModels;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IClassroomsAdminService
    {
        Task<List<ClassroomResponseDTO>> GetClassroomsAsync(string educationalStageId);

        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when no school is associated with the given admin.
        /// </exception>
        Task<Classroom> AddClassroomAsync(string schoolAdminUserId, CreateClassroomDTO classroomDto);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the classroom does not exist.
        /// </exception>
        Task<Classroom> UpdateClassroomAsync(ClassroomForUpdateDTO classroomDto);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the classroom does not exist.
        /// </exception>
        Task DeleteClassroomAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the student, classroom, or educational stage does not exist.
        /// </exception>
        Task<StudentStage> EnrollStudentAsync(EnrollStudentDTO enrollmentDto);
    }
}
