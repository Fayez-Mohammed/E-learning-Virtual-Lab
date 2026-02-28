using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Services.Interfaces;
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
    public class EducationalStagesAdminController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserService userService;

        public EducationalStagesAdminController(IUnitOfWork unitOfWork, IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userService = userService;
        }

        /// <summary>
        /// Retrieves the list of educational stages associated with the specified school.
        /// </summary>
        /// <param name="SchoolId">The unique identifier of the school for which to retrieve educational stages. Cannot be null or empty.</param>
        /// <returns>An <see cref="IActionResult"/> containing a collection of educational stages for the specified school.
        /// Returns an empty collection if no educational stages are found.</returns>
        [HttpGet("GetEducationalStages")]
        public async Task<IActionResult> GetEducationalStages()
        {
            var user= await userService.GetByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var repoadmin = unitOfWork.Repository<SchoolAdminProfile>();
            var specadmin= new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == user.Id);
            var schoolAdmin= await repoadmin.GetEntityWithSpecAsync(specadmin);

            var repo = unitOfWork.Repository<EducationalStage>();
            
            var spec = new BaseSpecification<EducationalStage>(es => es.SchoolId == schoolAdmin.SchoolId);
            var educationalStages = await repo.ListAsync(spec);
            if (educationalStages == null || !educationalStages.Any())
            {
                return Ok(new List<EducationalStage>());
            }
            var EducationalStagesDTOs = educationalStages.Select(es => new EducationalStageForUpdateDTO
            {
                Id = es.Id,
                Name = es.Name,
                SchoolId = es.SchoolId,
                NumberOfSessionsPerDay = es.NumberOfSessionsPerDay
            }).ToList();
            return Ok(EducationalStagesDTOs);
        }

        /// <summary>
        /// Adds a new educational stage to the system using the provided data.
        /// </summary>
        /// <param name="educationalStageDTO">An object containing the details of the educational stage to add. Must not be null.</param>
        /// <returns>An IActionResult that represents the result of the operation. Returns 200 OK with the created educational
        /// stage if successful; otherwise, returns 400 Bad Request if the input data is invalid.</returns>
        [HttpPost("AddEducationalStage")]
        public async Task<IActionResult> AddEducationalStage([FromQuery] EducationalStageDTO educationalStageDTO)
        {
            if (educationalStageDTO == null)
            {
                return BadRequest("Invalid educational stage data.");
            }
            EducationalStage educationalStage = new EducationalStage
            {
                Name = educationalStageDTO.Name,
                SchoolId = educationalStageDTO.SchoolId,
                NumberOfSessionsPerDay = educationalStageDTO.NumberOfSessionsPerDay
            };
            var repo = unitOfWork.Repository<EducationalStage>();
            await repo.AddAsync(educationalStage);
            await unitOfWork.CompleteAsync();
            return Ok(educationalStage);

        }

        /// <summary>
        /// Deletes the educational stage with the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the educational stage to delete. Cannot be null.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the delete operation. Returns <see
        /// cref="NotFoundResult"/> if the educational stage does not exist; otherwise, returns <see
        /// cref="OkObjectResult"/> on successful deletion.</returns>
        [HttpDelete("DeleteEducationalStage")]
        public async Task<IActionResult> DeleteEducationalStage([FromQuery] string id)
        {
            var repo = unitOfWork.Repository<EducationalStage>();
            var educationalStage = await repo.GetByIdAsync(id);
            if (educationalStage == null)
            {
                return NotFound("Educational stage not found.");
            }
            await repo.DeleteAsync(educationalStage);
            await unitOfWork.CompleteAsync();
            return Ok("Educational stage deleted successfully.");
        }

        /// <summary>
        /// Updates an existing educational stage with the specified values.
        /// </summary>
        /// <param name="educationalStageDTO">An object containing the updated values for the educational stage. The object must include a valid
        /// identifier for the educational stage to update. Cannot be null.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation. Returns <see cref="OkObjectResult"/>
        /// with the updated educational stage if successful; <see cref="BadRequestObjectResult"/> if the input is
        /// invalid; or <see cref="NotFoundObjectResult"/> if the educational stage does not exist.</returns>
        [HttpPut("UpdateEducationalStage")]
        public async Task<IActionResult> UpdateEducationalStage([FromQuery] EducationalStageForUpdateDTO educationalStageDTO)
        {
            if (educationalStageDTO == null || string.IsNullOrEmpty(educationalStageDTO.Id))
            {
                return BadRequest("Invalid educational stage data.");
            }
            var repo = unitOfWork.Repository<EducationalStage>();
            var educationalStage = await repo.GetByIdAsync(educationalStageDTO.Id);
            if (educationalStage == null)
            {
                return NotFound("Educational stage not found.");
            }
            educationalStage.Name = educationalStageDTO.Name;
            educationalStage.NumberOfSessionsPerDay = educationalStageDTO.NumberOfSessionsPerDay;
            await repo.UpdateAsync(educationalStage);
            await unitOfWork.CompleteAsync();
            return Ok(educationalStageDTO);
        }
    }
}
