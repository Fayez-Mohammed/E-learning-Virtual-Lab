using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Services.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Enums;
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
    public class TeacherAccountsController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserService userService;

        public TeacherAccountsController(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager, IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.userService = userService;
        }

        /// <summary>
        ///  Creates a new teacher account based on the provided request data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("CreateTeacherAccount")]
        public async Task<IActionResult> CreateTeacherAccount([FromBody] CreateTeacherRequestDTO request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,

                FullName = request.FullName,
                Type = UserTypes.SchoolTeacher,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = request.PhoneNumber
            };
            var SchoolAdminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (SchoolAdminUserId == null)
                return Unauthorized("Cannot identify the logged-in user.");
            var schoolAdminProfileSpec = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == SchoolAdminUserId);
            var schoolAdminProfile = await unitOfWork.Repository<SchoolAdminProfile>()
                .GetEntityWithSpecAsync(schoolAdminProfileSpec, true);
            var SchoolId = schoolAdminProfile?.SchoolId;

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Failed to create system admin user", Errors = result.Errors });
            }
            var NewTeacher = new Teacher
            {
                UserId = user.Id,
                SchoolId = SchoolId
            };
            await unitOfWork.Repository<Teacher>().AddAsync(NewTeacher);
            await userManager.AddToRoleAsync(user, UserTypes.SchoolTeacher.ToString());
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "School teacher user created successfully" });

        }

        /// <summary>
        /// Retrieves a list of teachers associated with the specified school ID.
        /// </summary>
        /// <param name="schoolId"></param>
        /// <returns></returns>
        [HttpGet("GetTeachersBySchoolId")]
        public async Task<IActionResult> GetTeachersBySchoolId()
        {
            var useradmin = await userService.GetByIdAsync(
                User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (useradmin == null)
                return Unauthorized();

            var repoadmin = unitOfWork.Repository<SchoolAdminProfile>();

            var specadmin = new BaseSpecification<SchoolAdminProfile>(
                sap => sap.UserId == useradmin.Id);

            var schoolAdmin = await repoadmin.GetEntityWithSpecAsync(specadmin);

            if (schoolAdmin == null)
                return NotFound("School admin profile not found.");

            var repo = unitOfWork.Repository<Teacher>();

            var spec = new BaseSpecification<Teacher>(
                t => t.SchoolId == schoolAdmin.SchoolId);

            spec.AddInclude(t => t.User);
            spec.AddInclude(t => t.User.Profile);

            var teachers = await repo.ListAsync(spec);

            if (teachers == null || !teachers.Any())
                return NotFound("No teachers found for the specified school ID.");

            var userDtos = teachers.Select(t => new UserDto
            {
                Id = t.User.Id,
                FullName = t.User.FullName,
                UserName = t.User.UserName,
                Email = t.User.Email,
                PhoneNumber = t.User.PhoneNumber,
                UserType = t.User.Type,
                IsActive = t.User.IsActive,
                ImagePath = t.User.ImagePath,
                DateOfCreation = t.User.Profile != null
                    ? t.User.Profile.DateOfCreattion
                    : DateTime.MinValue
            }).ToList();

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
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("School Teacher Not Found");
            UserDto userdto = new UserDto()
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                UserType = user.Type,
                IsActive = user.IsActive,
                ImagePath = user.ImagePath,



            };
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
            var user = await userService.GetByIdAsync(request.Id);
            if (user == null)
                return NotFound("User Not Found");
            user.ImagePath = request.ImagePath;
            user.FullName = request.FullName;
            user.IsActive = (bool)request.IsActive;
            user.Type = (UserTypes)request.UserType;
            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Failed to update School Teacher user", Errors = result.Errors });
            }
            await unitOfWork.CompleteAsync();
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
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("Teacher User Not Found");


            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Failed to delete teacher user", Errors = result.Errors });
            }

            //var repo = unitOfWork.Repository<SystemAdminProfile>();
            //var systemAdminProfile = await repo.GetByIdAsync(id);
            //await unitOfWork.Repository<SystemAdminProfile>().DeleteAsync(systemAdminProfile);

            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "Teacher user deleted successfully" });
        }
    }
}
