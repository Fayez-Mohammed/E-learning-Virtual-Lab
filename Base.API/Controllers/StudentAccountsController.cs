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
    public class StudentAccountsController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserService userService;

        public StudentAccountsController(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager, IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.userService = userService;
        }

        /// <summary>
        /// Creates a new student account based on the provided request data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("CreateStudentAccount")]
        public async Task<IActionResult> CreateStudentAccount([FromBody] CreateStudentRequestDTO request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,

                FullName = request.FullName,
                Type = UserTypes.Student,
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
                return BadRequest(new { Message = "Failed to create Student user ", Errors = result.Errors });
            }
            var NewStudent = new Student
            {
                UserId = user.Id,
                SchoolId = SchoolId

            };
            await unitOfWork.Repository<Student>().AddAsync(NewStudent);
            await userManager.AddToRoleAsync(user, UserTypes.Student.ToString());


            await unitOfWork.CompleteAsync();
            return Ok(new { Message = $"Student user created successfully with ID: {user.Id}" });

        }

        /// <summary>
        /// Retrieves a list of students associated with the specified school ID.
        /// </summary>
        /// <param name="schoolId"></param>
        /// <returns></returns>
        [HttpGet("GetStudentsBySchoolId")]
        public async Task<IActionResult> GetStudentsBySchoolId()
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

            var repo = unitOfWork.Repository<Student>();

            var spec = new BaseSpecification<Student>(
                s => s.SchoolId == schoolAdmin.SchoolId);

            spec.AddInclude(s => s.User);
            spec.AddInclude(s => s.User.Profile);

            var students = await repo.ListAsync(spec);

            if (students == null || !students.Any())
                return NotFound("No Students found for the specified school ID.");

            var userDtos = students.Select(s => new UserDto
            {
                Id = s.User.Id,
                FullName = s.User.FullName,
                UserName = s.User.UserName,
                Email = s.User.Email,
                PhoneNumber = s.User.PhoneNumber,
                UserType = s.User.Type,
                IsActive = s.User.IsActive,
                ImagePath = s.User.ImagePath,
                DateOfCreation = s.User.Profile != null
                    ? s.User.Profile.DateOfCreattion
                    : DateTime.MinValue
            }).ToList();

            return Ok(userDtos);
        }

        /// <summary>
        /// Retrieves the student with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetStudentById")]
        public async Task<IActionResult> GetStudentByIdAsync([FromQuery] string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("Student Not Found");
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
        //[HttpPost("UpdateStudentById")]
        //public async Task<IActionResult> UpdateStudentById([FromBody] UpdateUserRequestWithIdDTO request)
        //{
        //    var user = await userService.GetByIdAsync(request.Id);
        //    if (user == null)
        //        return NotFound("User Not Found");
        //    user.ImagePath = request.ImagePath;
        //    user.FullName = request.FullName;
        //    user.IsActive = (bool)request.IsActive;
        //    user.Type = (UserTypes)request.UserType;
        //    var result = await userManager.UpdateAsync(user);
        //    if (!result.Succeeded)
        //    {
        //        return BadRequest(new { Message = "Failed to update Student", Errors = result.Errors });
        //    }
        //    await unitOfWork.CompleteAsync();
        //    return Ok(new { Message = "Student updated successfully" });
        //}

        /// <summary>
        /// Deletes the student with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("DeleteStudentById")]
        public async Task<IActionResult> DeleteStudentById([FromQuery] string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("Student Not Found");


            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Failed to delete Student", Errors = result.Errors });
            }

            //var repo = unitOfWork.Repository<SystemAdminProfile>();
            //var systemAdminProfile = await repo.GetByIdAsync(id);
            //await unitOfWork.Repository<SystemAdminProfile>().DeleteAsync(systemAdminProfile);

            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "Student deleted successfully" });
        }
    }
}
