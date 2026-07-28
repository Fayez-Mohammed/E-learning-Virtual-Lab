using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class ClassroomsAdminController : ControllerBase
    {
        private readonly IClassroomsAdminService classroomsAdminService;

        public ClassroomsAdminController(IClassroomsAdminService classroomsAdminService)
        {
            this.classroomsAdminService = classroomsAdminService;
        }

        // ============= CRUD Operations for Classrooms =============

        /// <summary>
        /// Retrieves all classrooms for a specific educational stage.
        /// </summary>
        [HttpGet("GetClassrooms")]
        public async Task<IActionResult> GetClassrooms([FromQuery] string educationalStageId)
        {
            if (string.IsNullOrEmpty(educationalStageId))
                throw new BadRequestException("Invalid educational stage ID.");

            var classroomDTOs = await classroomsAdminService.GetClassroomsAsync(educationalStageId);
            return Ok(classroomDTOs);
        }

        /// <summary>
        /// Creates a new classroom.
        /// </summary>
        [HttpPost("AddClassroom")]
        public async Task<IActionResult> AddClassroom([FromBody] CreateClassroomDTO classroomDTO)
        {
            if (classroomDTO == null)
                throw new BadRequestException("Invalid classroom data.");

            var schoolAdminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (schoolAdminUserId == null)
                throw new UnauthorizedException("Cannot identify the logged-in user.");

            var classroom = await classroomsAdminService.AddClassroomAsync(schoolAdminUserId, classroomDTO);

            return Ok(new { Message = "Classroom created successfully", Classroom = classroom });
        }

        /// <summary>
        /// Updates an existing classroom.
        /// </summary>
        [HttpPut("UpdateClassroom")]
        public async Task<IActionResult> UpdateClassroom([FromBody] ClassroomForUpdateDTO classroomDTO)
        {
            if (classroomDTO == null || string.IsNullOrEmpty(classroomDTO.Id))
                throw new BadRequestException("Invalid classroom data.");

            var classroom = await classroomsAdminService.UpdateClassroomAsync(classroomDTO);

            return Ok(new { Message = "Classroom updated successfully", Classroom = classroom });
        }

        /// <summary>
        /// Deletes a classroom by ID.
        /// </summary>
        [HttpDelete("DeleteClassroom")]
        public async Task<IActionResult> DeleteClassroom([FromQuery] string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new BadRequestException("Invalid classroom ID.");

            await classroomsAdminService.DeleteClassroomAsync(id);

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
                throw new BadRequestException("Invalid enrollment data.");

            var studentStage = await classroomsAdminService.EnrollStudentAsync(enrollmentDTO);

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
