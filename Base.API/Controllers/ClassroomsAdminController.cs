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
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class ClassroomsAdminController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public ClassroomsAdminController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        // ============= CRUD Operations for Classrooms =============

        /// <summary>
        /// Retrieves all classrooms for a specific educational stage.
        /// </summary>
        [HttpGet("GetClassrooms")]
        public async Task<IActionResult> GetClassrooms([FromQuery] string educationalStageId)
        {
            if (string.IsNullOrEmpty(educationalStageId))
            {
                return BadRequest("Invalid educational stage ID.");
            }

            var repo = unitOfWork.Repository<Classroom>();
            var spec = new BaseSpecification<Classroom>(c => c.EducationalStageId == educationalStageId);
            var classrooms = await repo.ListAsync(spec);

            if (classrooms == null || !classrooms.Any())
            {
                return Ok(new List<ClassroomResponseDTO>());
            }

            var classroomDTOs = classrooms.Select(c => new ClassroomResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
                Capacity = c.Capacity,
                SchoolId = c.SchoolId,
                EducationalStageId = c.EducationalStageId,
                EducationalStageName = c.EducationalStage?.Name
            }).ToList();

            return Ok(classroomDTOs);
        }

        /// <summary>
        /// Creates a new classroom.
        /// </summary>
        [HttpPost("AddClassroom")]
        public async Task<IActionResult> AddClassroom([FromBody] CreateClassroomDTO classroomDTO)
        {
            if (classroomDTO == null)
            {
                return BadRequest("Invalid classroom data.");
            }

            var schoolAdminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (schoolAdminUserId == null)
                return Unauthorized("Cannot identify the logged-in user.");

            var schoolAdminProfileSpec = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == schoolAdminUserId);
            var schoolAdminProfile = await unitOfWork.Repository<SchoolAdminProfile>()
                .GetEntityWithSpecAsync(schoolAdminProfileSpec, true);
            var schoolId = schoolAdminProfile?.SchoolId;

            if (string.IsNullOrEmpty(schoolId))
                return BadRequest("School ID not found for this admin.");

            var classroom = new Classroom
            {
                Name = classroomDTO.Name,
                Capacity = classroomDTO.Capacity,
                SchoolId = schoolId,
                EducationalStageId = classroomDTO.EducationalStageId
            };

            var repo = unitOfWork.Repository<Classroom>();
            await repo.AddAsync(classroom);
            await unitOfWork.CompleteAsync();

            return Ok(new { Message = "Classroom created successfully", Classroom = classroom });
        }

        /// <summary>
        /// Updates an existing classroom.
        /// </summary>
        [HttpPut("UpdateClassroom")]
        public async Task<IActionResult> UpdateClassroom([FromBody] ClassroomForUpdateDTO classroomDTO)
        {
            if (classroomDTO == null || string.IsNullOrEmpty(classroomDTO.Id))
            {
                return BadRequest("Invalid classroom data.");
            }

            var repo = unitOfWork.Repository<Classroom>();
            var classroom = await repo.GetByIdAsync(classroomDTO.Id);

            if (classroom == null)
            {
                return NotFound("Classroom not found.");
            }

            classroom.Name = classroomDTO.Name;
            classroom.Capacity = classroomDTO.Capacity;
            classroom.EducationalStageId = classroomDTO.EducationalStageId;

            await repo.UpdateAsync(classroom);
            await unitOfWork.CompleteAsync();

            return Ok(new { Message = "Classroom updated successfully", Classroom = classroom });
        }

        /// <summary>
        /// Deletes a classroom by ID.
        /// </summary>
        [HttpDelete("DeleteClassroom")]
        public async Task<IActionResult> DeleteClassroom([FromQuery] string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Invalid classroom ID.");
            }

            var repo = unitOfWork.Repository<Classroom>();

            var classroom = await repo.GetByIdAsync(id);

            if (classroom == null)
            {
                return NotFound("Classroom not found.");
            }

            await repo.DeleteAsync(classroom);
            await unitOfWork.CompleteAsync();

            return Ok(new { Message = "Classroom deleted successfully." });
        }

        // ============= Student Enrollment =============

        /// <summary>
        /// Enrolls a student into a classroom and educational stage for a specific year.
        /// </summary>
        [HttpPost("EnrollStudent")]
        public async Task<IActionResult> EnrollStudent([FromBody] EnrollStudentDTO enrollmentDTO)
        {
            if (enrollmentDTO == null)
            {
                return BadRequest("Invalid enrollment data.");
            }

            var studentRepo = unitOfWork.Repository<Student>();
            var studentSpec = new BaseSpecification<Student>(s => s.Id == enrollmentDTO.StudentId);
            var student = await studentRepo.GetEntityWithSpecAsync(studentSpec, true);

            if (student == null)
            {
                return NotFound("Student not found.");
            }

            var classroomRepo = unitOfWork.Repository<Classroom>();
            var classroom = await classroomRepo.GetByIdAsync(enrollmentDTO.ClassroomId);

            if (classroom == null)
            {
                return NotFound("Classroom not found.");
            }

            var stageRepo = unitOfWork.Repository<EducationalStage>();
            var stage = await stageRepo.GetByIdAsync(enrollmentDTO.EducationalStageId);

            if (stage == null)
            {
                return NotFound("Educational stage not found.");
            }

            var studentStage = new StudentStage
            {
                StudentId = enrollmentDTO.StudentId,
                ClassroomId = enrollmentDTO.ClassroomId,
                EducationalStageId = enrollmentDTO.EducationalStageId,
                Year = enrollmentDTO.Year,
                Status = enrollmentDTO.Status
            };

            var studentStageRepo = unitOfWork.Repository<StudentStage>();
            await studentStageRepo.AddAsync(studentStage);
            await unitOfWork.CompleteAsync();

            return Ok(new
            {
                Message = "Student enrolled successfully",
                Enrollment = new
                {
                    StudentStageId = studentStage.Id,
                    StudentId = studentStage.StudentId,
                    ClassroomId = studentStage.ClassroomId,
                    EducationalStageId = studentStage.EducationalStageId,
                    Year = studentStage.Year,
                    Status = studentStage.Status
                }
            });
        }
    }
}
