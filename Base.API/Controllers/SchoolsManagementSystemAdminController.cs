using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Base.API.Controllers
{
    [Route("api/SystemAdmin")]
    [ApiController]
    [Authorize(Roles = "SystemAdmin")]
    public class SchoolsManagementSystemAdminController : ControllerBase
    {
        private readonly ISchoolsManagementSystemAdminService schoolsManagementSystemAdminService;

        public SchoolsManagementSystemAdminController(ISchoolsManagementSystemAdminService schoolsManagementSystemAdminService)
        {
            this.schoolsManagementSystemAdminService = schoolsManagementSystemAdminService;
        }

        /// <summary>
        /// Retrieves a list of all schools with a status of "pending."
        /// </summary>
        /// <remarks>This endpoint is intended for use by administrators or systems that need to review or
        /// process schools awaiting approval. The returned list will be empty if there are no pending
        /// schools.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing a collection of <see cref="SchoolDTO"/> objects representing all
        /// pending schools. The result is returned with an HTTP 200 OK status.</returns>
        [HttpGet("GetPendingSchools")]
        public async Task<IActionResult> GetAllPending()
        {
            var schoolDTO = await schoolsManagementSystemAdminService.GetPendingSchoolsAsync();

            if (schoolDTO.IsNullOrEmpty())
            {
                return Ok("No Pending Schools Found");
            }

            return Ok(schoolDTO);
        }

        /// <summary>
        /// Approve Pending School
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost("ApproveSchool")]
        public async Task<IActionResult> ApprovePendingSchool([FromQuery] string Id)
        {
            var message = await schoolsManagementSystemAdminService.ApprovePendingSchoolAsync(Id);
            return Ok(new { Message = message });
        }

        /// <summary>
        /// Rejects a pending school
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost("RejectSchool")]
        public async Task<IActionResult> RejectPendingSchool([FromQuery] string Id)
        {
            var schoolName = await schoolsManagementSystemAdminService.RejectPendingSchoolAsync(Id);
            return Ok(new { Message = $"{schoolName} Rejected successfully" });
        }

        /// <summary>
        /// Get All Active Schools
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllActiveSchools")]
        public async Task<IActionResult> GetAllActiveSchools()
        {
            var schoolDTO = await schoolsManagementSystemAdminService.GetAllActiveSchoolsAsync();
            return Ok(schoolDTO);
        }

        /// <summary>
        /// Add New School
        /// </summary>
        /// <param name="schoolDTO"></param>
        /// <returns></returns>
        [HttpPost("AddNewSchool")]
        public async Task<IActionResult> AddNewSchool([FromBody] SchoolDTO schoolDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await schoolsManagementSystemAdminService.AddNewSchoolAsync(schoolDTO);
            return Ok(new { Message = "School registered successfully" });
        }

        /// <summary>
        /// Get School By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetSchoolById")]
        public async Task<IActionResult> GetSchoolById([FromQuery] string id)
        {
            var school = await schoolsManagementSystemAdminService.GetSchoolByIdAsync(id);
            return Ok(school);
        }

        /// <summary>
        /// Update School By Id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="schoolDTO"></param>
        /// <returns></returns>
        [HttpPut("UpdateSchoolById")]
        public async Task<IActionResult> UpdateSchoolById([FromQuery] string id, [FromBody] SchoolDTO schoolDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var schoolName = await schoolsManagementSystemAdminService.UpdateSchoolByIdAsync(id, schoolDTO);
            return Ok(new { Message = $"{schoolName} updated successfully" });
        }

        [HttpDelete("DeleteSchoolById")]
        public async Task<IActionResult> DeleteSchoolById([FromQuery] string id)
        {
            var schoolName = await schoolsManagementSystemAdminService.DeleteSchoolByIdAsync(id);
            return Ok(new { Message = $"{schoolName} deleted successfully" });
        }
    }
}
