using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IGetAllInfoService
    {
        Task<List<TeacherDTO>> GetTeachersAsync();
        Task<List<SubjectDTO>> GetSubjectsAsync();
        Task<List<StudentDTO>> GetStudentsAsync();
        Task<List<ClassroomDTO>> GetClassesAsync();
        Task<List<ParentDTO>> GetParentsAsync();
        Task<List<TeachersSubjectsDTO>> GetAllTeacherSubjectsAsync();
    }
}
