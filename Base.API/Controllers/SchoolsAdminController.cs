using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Services.Interfaces;
using Base.Shared.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RepositoryProject.Specifications;

namespace Base.API.Controllers
{
    [Route("api/SystemAdmin")]
    [ApiController]
    [Authorize(Roles = "SystemAdmin")]
    public class SchoolsManagementSystemAdminController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IEmailService emailService;

        public SchoolsManagementSystemAdminController(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IEmailService emailService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.emailService = emailService;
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
            var repo = unitOfWork.Repository<School>();
            var spec = new BaseSpecification<School>(s => s.Status != null && s.Status.ToLower() == "pending");
            var AllPendingSchools = await repo.ListAsync(spec, true);
            var schoolDTO = new List<SchoolDTO>();
            foreach (var school in AllPendingSchools)
            {

                schoolDTO.Add(
                new SchoolDTO()
                {
                    Id = school.Id,
                    Name = school.Name,
                    Email = school.Email,
                    AddressCountry = school.AddressCountry,
                    AddressGovernRate = school.AddressGovernRate,
                    AddressCity = school.AddressCity,
                    AddressLocation = school.AddressLocation,
                    Status = school.Status,
                    Phone = school.Phone,
                    LogoPath = school.LogoPath
                }
                );



            }
          if (schoolDTO.IsNullOrEmpty())
            {
                return Ok("No Pending Schools Found");
            }

            return Ok(schoolDTO);
        }


        /// <summary>
        /// ////////////////////////////////////////////////////////////// Approve Pending School /////////////////////////////////////////////////
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="userManager"></param>
        /// <param name="emailService"></param>
        /// <returns></returns>

        [HttpPost("ApproveSchool")]
        public async Task<IActionResult> ApprovePendingSchool([FromQuery] string Id,
            [FromServices] UserManager<ApplicationUser> userManager,
            [FromServices] IEmailService emailService)
        {
            var spec = new BaseSpecification<School>(s => s.Id == Id && s.Status != null && s.Status.ToLower() == "pending");
            var school = await unitOfWork.Repository<School>().GetEntityWithSpecAsync(spec);
            if (school == null)
                return NotFound("School Not Found");

            school.Status = "active";
            await unitOfWork.Repository<School>().UpdateAsync(school);

            var user = await userManager.FindByEmailAsync(school.Email);
            if (user != null)
            {
                user.IsActive = true;
                await userManager.UpdateAsync(user);
                await unitOfWork.CompleteAsync();
                return Ok(new { Message = $"{school.Name} approved successfully and existing user activated." });
            }

            string CreatePassword = GenerateRandomPassword();
            var newAdminUser = new ApplicationUser
            {
                UserName = school.Email,
                Email = school.Email,
                FullName = $"{school.Name} Admin",
                Type = UserTypes.SchoolAdmin,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = school.Phone
            };
            var createResult = await userManager.CreateAsync(newAdminUser, CreatePassword);
            if (!createResult.Succeeded)
            {
                return BadRequest(new { Message = "Failed to create school admin user", Errors = createResult.Errors });
            }

            var schoolAdminProfile = new SchoolAdminProfile
            {
                UserId = newAdminUser.Id,
                SchoolId = school.Id
            };
            await unitOfWork.Repository<SchoolAdminProfile>().AddAsync(schoolAdminProfile);
            await userManager.AddToRoleAsync(newAdminUser, "SchoolAdmin");

            await unitOfWork.CompleteAsync();
            await emailService.SendSchoolAdminCredentialsAsync(school.Email, school.Name, school.Email, CreatePassword);

            return Ok(new { Message = $"{school.Name} approved and admin user created successfully." });




        }

        private string GenerateRandomPassword()
        {
            return "Admin@" + Guid.NewGuid().ToString().Substring(0, 8) + "!";
        }

        /// <summary>
        /// Rejects a pending school
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost("RejectSchool")]
        public async Task<IActionResult> RejectPendingSchool([FromQuery] string Id)
        {
            var spec = new BaseSpecification<School>(s => s.Id == Id && s.Status != null && s.Status.ToLower() == "pending");
            var school = await unitOfWork.Repository<School>().GetEntityWithSpecAsync(spec);
            if (school == null)
                return NotFound("School Not Found");

            school.Status = "Rejected";
            await unitOfWork.Repository<School>().UpdateAsync(school);
            await unitOfWork.CompleteAsync();

            return Ok(new { Message = $"{school.Name} Rejected successfully" });
        }

        /// <summary>
        /// ////////////////////////////////////////////////////////////// Get All Active Schools /////////////////////////////////////////////////
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllActiveSchools")]
        public async Task<IActionResult> GetAllActiveSchools()
        {

            var spec = new BaseSpecification<School>(s => s.Status != null && s.Status.ToLower() == "active");
            var allActiveSchools = await unitOfWork.Repository<School>().ListAsync(spec);
            var schoolDTO = new List<SchoolDTO>();

            foreach (var school in allActiveSchools)
            {

                schoolDTO.Add(
                new SchoolDTO()
                {
                    Id = school.Id,
                    Name = school.Name,
                    Email = school.Email,
                    AddressCountry = school.AddressCountry,
                    AddressGovernRate = school.AddressGovernRate,
                    AddressCity = school.AddressCity,
                    AddressLocation = school.AddressLocation,
                    Status = school.Status,
                    Phone = school.Phone,
                    LogoPath = school.LogoPath
                }
                );



            }


            return Ok(schoolDTO);
        }

        /// <summary>
        /// ///////////////////////////////////////////////////////////// Add New School /////////////////////////////////////////////////
        /// </summary>
        /// <param name="schoolDTO"></param>
        /// <returns></returns>
        [HttpPost("AddNewSchool")]
        public async Task<IActionResult> AddNewSchool([FromBody] SchoolDTO schoolDTO)
        {
            School school = new School
            {
                Name = schoolDTO.Name,
                Email = schoolDTO.Email,
                AddressCountry = schoolDTO.AddressCountry,
                AddressGovernRate = schoolDTO.AddressGovernRate,
                AddressCity = schoolDTO.AddressCity,
                AddressLocation = schoolDTO.AddressLocation,
                Phone = schoolDTO.Phone,
                LogoPath = schoolDTO.LogoPath
            };

            await unitOfWork.Repository<School>().AddAsync(school);
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "School registered successfully" });
        }

        /// <summary>
        ///     //////////////////////////////////////////////////////////// Get School By Id /////////////////////////////////////////////////
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetSchoolById")]
        public async Task<IActionResult> GetSchoolById([FromQuery] string id)
        {

            var school = await unitOfWork.Repository<School>().GetByIdAsync(id);
            return Ok(school);

        }

        /// <summary>
        /// /   /////////////////////////////////////////////////////////// Update School By Id /////////////////////////////////////////////////
        /// </summary>
        /// <param name="id"></param>
        /// <param name="schoolDTO"></param>
        /// <returns></returns>
        [HttpPut("UpdateSchoolById")]
        public async Task<IActionResult> UpdateSchoolById([FromQuery] string id, [FromBody] SchoolDTO schoolDTO)
        {
            var school = await unitOfWork.Repository<School>().GetByIdAsync(id);
            if (school == null)
                return NotFound("School Not Found");
            school.Name = schoolDTO.Name;
            school.Email = schoolDTO.Email;
            school.AddressCountry = schoolDTO.AddressCountry;
            school.AddressGovernRate = schoolDTO.AddressGovernRate;
            school.AddressCity = schoolDTO.AddressCity;
            school.AddressLocation = schoolDTO.AddressLocation;
            school.Phone = schoolDTO.Phone;
            school.LogoPath = schoolDTO.LogoPath;
            await unitOfWork.Repository<School>().UpdateAsync(school);
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = $"{school.Name} updated successfully" });
        }

        [HttpDelete("DeleteSchoolById")]
        public async Task<IActionResult> DeleteSchoolById([FromQuery] string id)
        {
            var school = await unitOfWork.Repository<School>().GetByIdAsync(id);
            if (school == null)
                return NotFound("School Not Found");
            await unitOfWork.Repository<School>().DeleteAsync(school);
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = $"{school.Name} deleted successfully" });
        }
    }
}
