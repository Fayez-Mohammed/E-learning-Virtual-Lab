using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class ClassroomsService : IClassroomsService
    {
        private readonly IUnitOfWork unitOfWork;

        public ClassroomsService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        private async Task<string?> GetTeacherProfileIdAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId)) return null;

            var spec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(spec);

            return teacher?.Id;
        }

        public async Task<List<StudentDto>> GetStudentsInClassroomAsync(string? userId, string classroomId)
        {
            // 1. Identify the Teacher
            var teacherId = await GetTeacherProfileIdAsync(userId);
            if (teacherId == null)
                throw new UnauthorizedException("Teacher profile not found.");

            // 2. Validate Access
            // Ensure the teacher actually teaches in this classroom (via Schedule).
            // This prevents Teacher A from snooping on Teacher B's classroom list.
            var accessSpec = new BaseSpecification<Schedule>(s => s.TeacherId == teacherId && s.ClassroomId == classroomId);
            var hasAccess = await unitOfWork.Repository<Schedule>().CountAsync(accessSpec) > 0;

            if (!hasAccess)
                throw new ForbiddenException("You are not scheduled to teach in this classroom.");

            // 3. Fetch Students in the Classroom
            // We query StudentStages because that links Students <-> Classrooms
            var spec = new BaseSpecification<StudentStage>(ss => ss.ClassroomId == classroomId && ss.Status == "Enrolled");
            spec.AddInclude(ss => ss.Student);
            spec.AddInclude(ss => ss.Student.User); // Include User to get Name/Email

            var studentStages = await unitOfWork.Repository<StudentStage>().ListAsync(spec);

            if (studentStages == null || !studentStages.Any())
                return new List<StudentDto>();

            // 4. Map to DTO
            return studentStages.Select(ss => new StudentDto
            {
                Id = ss.Student.Id,
                UserId = ss.Student.UserId,
                FullName = ss.Student.User?.FullName ?? "Unknown",
                Email = ss.Student.User?.Email,
                Status = ss.Status,
                EnrollmentYear = ss.Year
            }).ToList();
        }

        public async Task<List<ClassroomDTO>> GetClassroomsOfCurrentTeacherAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedException("User not found");

            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                throw new NotFoundException("Teacher profile not found");

            var scheduleSpec = new BaseSpecification<Schedule>(s => s.TeacherId == teacher.Id);
            scheduleSpec.AddInclude(s => s.Classroom);
            var schedules = await unitOfWork.Repository<Schedule>().ListAsync(scheduleSpec);

            var classrooms = schedules.Select(s => s.Classroom).Distinct().ToList();

            return classrooms.Select(c => new ClassroomDTO
            {
                Id = c.Id,
                Name = c.Name,
                MaxStudents = c.Capacity,
                SchoolId = c.SchoolId,
                EducationalStageId = c.EducationalStageId
            }).ToList();
        }
    }
}
