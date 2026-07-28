using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class GradesController : ControllerBase
    {
        private readonly IGradesService gradesService;

        public GradesController(IGradesService gradesService)
        {
            this.gradesService = gradesService;
        }

        /// <summary>
        /// Saves or updates a batch of student grades for the current teacher.
        /// </summary>
        [HttpPost("grades/batch")]
        public async Task<IActionResult> SaveOrUpdateGradesBatch([FromBody] List<StudentGradeDTO> gradeDtos)
        {
            if (gradeDtos == null || !gradeDtos.Any())
                return BadRequest("No grades provided.");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await gradesService.SaveOrUpdateGradesBatchAsync(userId, gradeDtos);

            return Ok(new { Message = "Grades saved/updated successfully." });
        }
    }
}
