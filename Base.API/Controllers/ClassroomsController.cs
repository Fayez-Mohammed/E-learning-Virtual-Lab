using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class ClassroomsController : ControllerBase
    {
        private readonly IClassroomsService classroomsService;

        public ClassroomsController(IClassroomsService classroomsService)
        {
            this.classroomsService = classroomsService;
        }

        /// <summary>
        /// Gets the list of students in a specific classroom.
        /// </summary>
        [HttpGet("GetStudentsInClassroomByClassroomId")]
        public async Task<IActionResult> GetStudentsInClassroom([FromQuery] string classroomId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var students = await classroomsService.GetStudentsInClassroomAsync(userId, classroomId);
            return Ok(students);
        }

        /// <summary>
        /// ClassroomsOfCurrentTeacher
        /// </summary>
        [HttpGet("ClassroomsOfCurrentTeacher")]
        public async Task<IActionResult> GetClassroomsOfCurrentTeacher()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var classrooms = await classroomsService.GetClassroomsOfCurrentTeacherAsync(userId);
            return Ok(classrooms);
        }
    }
}
