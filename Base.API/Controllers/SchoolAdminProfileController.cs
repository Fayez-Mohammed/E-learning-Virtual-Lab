using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RepositoryProject.Specifications;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class SchoolAdminProfileController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public SchoolAdminProfileController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Retrieves all schools from the system.
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllSchools")]
        public async Task<IActionResult> GetAllSchools()
        {
            var repo = unitOfWork.Repository<School>();
            var schools = await repo.ListAllAsync();
            var SchoolDTOs = schools.Select(s => new SchoolDTO
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                AddressCountry = s.AddressCountry,
                AddressGovernRate = s.AddressGovernRate,
                AddressCity = s.AddressCity,
                AddressLocation = s.AddressLocation,
                Status = s.Status,
                Phone = s.Phone,
                LogoPath = s.LogoPath
            }).ToList();
            return Ok(SchoolDTOs);
        }

        /// <summary>
        /// Retrieves the profile information of the currently authenticated school administrator.
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetSchoolAdminProfile")]
        public async Task<IActionResult> GetSchoolAdminProfile([FromServices] UserManager<ApplicationUser> userManager)
        {
            // extract userId safely
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub")?.Value;

            if (userId == null)
                return Unauthorized("Cannot identify the logged-in user.");

            var repo = unitOfWork.Repository<SchoolAdminProfile>();
            var spec = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == userId);
            var profile = await repo.GetEntityWithSpecAsync(spec, true);

            if (profile == null)
                return NotFound("School admin profile not found.");

            var dto = new SchoolAdminDTO
            {
                SchoolAdminId = profile.Id,
                UserId = profile.UserId,
                SchoolId = profile.SchoolId,
                SchoolName = profile.School?.Name
            };

            return Ok(dto);
        }
    }
}
