using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolsController : ControllerBase
    {
        private readonly ISchoolRegistrationService schoolRegistrationService;

        public SchoolsController(ISchoolRegistrationService schoolRegistrationService)
        {
            this.schoolRegistrationService = schoolRegistrationService;
        }

        /// <summary>
        /// Register a new school
        /// </summary>
        /// <param name="schoolDTO"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateSchoolRequestDTO schoolDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await schoolRegistrationService.RegisterSchoolAsync(schoolDTO);

            return Ok(new { Message = "School registered successfully" });
        }
    }
}
