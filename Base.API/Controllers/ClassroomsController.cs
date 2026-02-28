using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryProject.Specifications;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class ClassroomsController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public ClassroomsController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        // --- Helper Method ---
        private async Task<string?> GetCurrentTeacherProfileId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return null;

            // Synchronous lookup for simplicity (Consider async in production service)
            var spec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher =await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(spec);

            return teacher?.Id;
        }

        //////////////////
        /// <summary>
        /// Gets the list of students in a specific classroom.
        /// </summary>
        /// <param name="classroomId"></param>
        /// <returns></returns>
        [HttpGet("GetStudentsInClassroomByClassroomId")]
        public async Task<IActionResult> GetStudentsInClassroom([FromQuery] string classroomId)
        {
            // 1. Identify the Teacher
            var teacherId =await GetCurrentTeacherProfileId();
            if (teacherId == null) return Unauthorized("Teacher profile not found.");

            // 2. Validate Access (Optional but Recommended)
            // Ensure the teacher actually teaches in this classroom (via Schedule)
            // This prevents Teacher A from snooping on Teacher B's classroom list.
            var accessSpec = new BaseSpecification<Schedule>(s => s.TeacherId == teacherId && s.ClassroomId == classroomId);
            var hasAccess = await unitOfWork.Repository<Schedule>().CountAsync(accessSpec) > 0;

            if (!hasAccess)
            {
                // If no schedule exists, check if they are just assigned to the school (less strict)
                // For now, let's assume strict access:
                return Forbid("You are not scheduled to teach in this classroom.");
            }

            // 3. Fetch Students in the Classroom
            // We query StudentStages because that links Students <-> Classrooms
            var spec = new BaseSpecification<StudentStage>(ss => ss.ClassroomId == classroomId && ss.Status == "Enrolled");
            spec.AddInclude(ss => ss.Student);
            spec.AddInclude(ss => ss.Student.User); // Include User to get Name/Email

            var studentStages = await unitOfWork.Repository<StudentStage>().ListAsync(spec);

            if (studentStages == null || !studentStages.Any())
            {
                return Ok(new List<StudentDto>());
            }

            // 4. Map to DTO
            var studentsDto = studentStages.Select(ss => new StudentDto
            {
                Id = ss.Student.Id,
                UserId = ss.Student.UserId,
                FullName = ss.Student.User?.FullName ?? "Unknown",
                Email = ss.Student.User?.Email,
                Status = ss.Status,
                EnrollmentYear = ss.Year
            }).ToList();

            return Ok(studentsDto);
        }

        /// <summary>
        /// ClassroomsOfCurrentTeacher
        /// </summary>
        /// <returns></returns>
        [HttpGet("ClassroomsOfCurrentTeacher")]
        public async Task<IActionResult> GetClassroomsOfCurrentTeacher()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found");
            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                return NotFound("Teacher profile not found");
            var scheduleSpec = new BaseSpecification<Schedule>(s => s.TeacherId == teacher.Id);
            scheduleSpec.AddInclude(s => s.Classroom);
            var schedules = await unitOfWork.Repository<Schedule>().ListAsync(scheduleSpec);
            var classrooms = schedules.Select(s => s.Classroom).Distinct().ToList();
            var classroomDtos = classrooms.Select(c => new ClassroomDTO
            {
                Id = c.Id,
                Name = c.Name,
                MaxStudents = c.Capacity,
                SchoolId = c.SchoolId,
                EducationalStageId = c.EducationalStageId
            }).ToList();
            return Ok(classroomDtos);
        }
    }
}
