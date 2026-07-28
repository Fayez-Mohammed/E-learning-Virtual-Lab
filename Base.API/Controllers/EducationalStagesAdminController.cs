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
    public class EducationalStagesAdminController : ControllerBase
    {
        private readonly IEducationalStagesAdminService educationalStagesAdminService;

        public EducationalStagesAdminController(IEducationalStagesAdminService educationalStagesAdminService)
        {
            this.educationalStagesAdminService = educationalStagesAdminService;
        }

        /// <summary>
        /// Retrieves the list of educational stages associated with the specified school.
        /// </summary>
        [HttpGet("GetEducationalStages")]
        public async Task<IActionResult> GetEducationalStages()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await educationalStagesAdminService.GetEducationalStagesAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Adds a new educational stage to the system using the provided data.
        /// </summary>
        [HttpPost("AddEducationalStage")]
        public async Task<IActionResult> AddEducationalStage([FromQuery] EducationalStageDTO educationalStageDTO)
        {
            if (educationalStageDTO == null)
                return BadRequest("Invalid educational stage data.");

            var result = await educationalStagesAdminService.AddEducationalStageAsync(educationalStageDTO);
            return Ok(result);
        }

        /// <summary>
        /// Deletes the educational stage with the specified identifier.
        /// </summary>
        [HttpDelete("DeleteEducationalStage")]
        public async Task<IActionResult> DeleteEducationalStage([FromQuery] string id)
        {
            await educationalStagesAdminService.DeleteEducationalStageAsync(id);
            return Ok("Educational stage deleted successfully.");
        }

        /// <summary>
        /// Updates an existing educational stage with the specified values.
        /// </summary>
        [HttpPut("UpdateEducationalStage")]
        public async Task<IActionResult> UpdateEducationalStage([FromQuery] EducationalStageForUpdateDTO educationalStageDTO)
        {
            if (educationalStageDTO == null || string.IsNullOrEmpty(educationalStageDTO.Id))
                return BadRequest("Invalid educational stage data.");

            var result = await educationalStagesAdminService.UpdateEducationalStageAsync(educationalStageDTO);
            return Ok(result);
        }
    }
}
