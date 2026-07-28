using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class TeacherAccountsController : ControllerBase
    {
        private readonly ITeacherAccountService teacherAccountService;

        public TeacherAccountsController(ITeacherAccountService teacherAccountService)
        {
            this.teacherAccountService = teacherAccountService;
        }

        /// <summary>
        ///  Creates a new teacher account based on the provided request data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("CreateTeacherAccount")]
        public async Task<IActionResult> CreateTeacherAccount([FromBody] CreateTeacherRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var schoolAdminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await teacherAccountService.CreateTeacherAccountAsync(request, schoolAdminUserId);

            return Ok(new { Message = "School teacher user created successfully" });
        }

        /// <summary>
        /// Retrieves a list of teachers associated with the specified school ID.
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetTeachersBySchoolId")]
        public async Task<IActionResult> GetTeachersBySchoolId()
        {
            var schoolAdminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userDtos = await teacherAccountService.GetTeachersBySchoolIdAsync(schoolAdminUserId);

            return Ok(userDtos);
        }

        /// <summary>
        /// Retrieves the teacher with the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the teacher to retrieve. Cannot be null.</param>
        /// <returns>An <see cref="IActionResult"/> containing the teacher if found; otherwise, a result indicating that the
        /// teacher was not found or the request was invalid.</returns>
        [HttpGet("GetTeacherById")]
        public async Task<IActionResult> GetTeacherByIdAsync([FromQuery] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Teacher id is required");

            var userdto = await teacherAccountService.GetTeacherByIdAsync(id);

            return Ok(userdto);
        }

        /// <summary>
        /// Updates the teacher with the specified identifier using the provided request data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("UpdateTeacherById")]
        public async Task<IActionResult> UpdateTeacherById([FromBody] UpdateUserRequestWithIdDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await teacherAccountService.UpdateTeacherByIdAsync(request);

            return Ok(new { Message = "School Teacher user updated successfully" });
        }

        /// <summary>
        /// Deletes the teacher with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("DeleteTeacherById")]
        public async Task<IActionResult> DeleteTeacherById([FromQuery] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Teacher id is required");

            await teacherAccountService.DeleteTeacherByIdAsync(id);

            return Ok(new { Message = "Teacher user deleted successfully" });
        }
    }
}
