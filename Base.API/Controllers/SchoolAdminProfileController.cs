using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class SchoolAdminProfileController : ControllerBase
    {
        private readonly ISchoolAdminProfileService schoolAdminProfileService;

        public SchoolAdminProfileController(ISchoolAdminProfileService schoolAdminProfileService)
        {
            this.schoolAdminProfileService = schoolAdminProfileService;
        }

        /// <summary>
        /// Retrieves all schools from the system.
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllSchools")]
        public async Task<IActionResult> GetAllSchools()
        {
            var schoolDTOs = await schoolAdminProfileService.GetAllSchoolsAsync();
            return Ok(schoolDTOs);
        }

        /// <summary>
        /// Retrieves the profile information of the currently authenticated school administrator.
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetSchoolAdminProfile")]
        public async Task<IActionResult> GetSchoolAdminProfile()
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub")?.Value;

            var dto = await schoolAdminProfileService.GetSchoolAdminProfileAsync(userId);
            return Ok(dto);
        }
    }
}
