using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class StudentAccountsController : ControllerBase
    {
        private readonly IStudentAccountService studentAccountService;

        public StudentAccountsController(IStudentAccountService studentAccountService)
        {
            this.studentAccountService = studentAccountService;
        }

        /// <summary>
        /// Creates a new student account based on the provided request data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("CreateStudentAccount")]
        public async Task<IActionResult> CreateStudentAccount([FromBody] CreateStudentRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var schoolAdminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var studentId = await studentAccountService.CreateStudentAccountAsync(request, schoolAdminUserId);

            return Ok(new { Message = $"Student user created successfully with ID: {studentId}" });
        }

        /// <summary>
        /// Retrieves a list of students associated with the specified school ID.
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetStudentsBySchoolId")]
        public async Task<IActionResult> GetStudentsBySchoolId()
        {
            var schoolAdminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userDtos = await studentAccountService.GetStudentsBySchoolIdAsync(schoolAdminUserId);

            return Ok(userDtos);
        }

        /// <summary>
        /// Retrieves the student with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetStudentById")]
        public async Task<IActionResult> GetStudentByIdAsync([FromQuery] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Student id is required");

            var userdto = await studentAccountService.GetStudentByIdAsync(id);
            return Ok(userdto);
        }

        /// <summary>
        /// Deletes the student with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("DeleteStudentById")]
        public async Task<IActionResult> DeleteStudentById([FromQuery] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Student id is required");

            await studentAccountService.DeleteStudentByIdAsync(id);
            return Ok(new { Message = "Student deleted successfully" });
        }
    }
}
