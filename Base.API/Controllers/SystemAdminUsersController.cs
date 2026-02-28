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

namespace Base.API.Controllers
{
    [Route("api/SystemAdmin")]
    [ApiController]
    [Authorize(Roles = "SystemAdmin")]
    public class SystemAdminUsersController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserService userService;

        public SystemAdminUsersController(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.userService = userService;
        }

        //[HttpPost("AddSystemAdminUser")]
        //public async Task<IActionResult> AddSystemAdminUser([FromBody] CreateUserRequest request)
        //{
        //    var result = await userService.CreateUserWithUserTypeAsync(request.ToApplicationUser(), request.Password, "SystemAdmin");
        //    if (!result)
        //    {
        //        return BadRequest(new { Message = "Failed to create system admin user" });
        //    }
        //    var systemAdminProfile = new SystemAdminProfile
        //    {
        //        UserId = (await userManager.FindByEmailAsync(request.Email)).Id
        //    };
        //    var user = await userProfileService.CreateAsync(request);
        //    if (user == null)
        //    {
        //        return BadRequest(new { Message = "Failed to create system admin user profile" });
        //    }

        //    return Ok(new { Message = "System admin user created successfully" });
        //}

        /// <summary>
        /// Creates a new system administrator user account and associated profile using the specified user details.
        /// </summary>
        /// <remarks>This endpoint is intended for administrative use to provision new system
        /// administrator accounts. The created user will have the SystemAdmin role and will be marked as active with a
        /// confirmed email address.</remarks>
        /// <param name="request">The user information required to create the system administrator account, including email, full name,
        /// password, and phone number. Cannot be null.</param>
        /// <returns>An IActionResult indicating the result of the operation. Returns 200 OK with a success message if the user
        /// is created successfully; otherwise, returns 400 Bad Request with an error message.</returns>
        [HttpPost("AddSystemAdminUser")]
        public async Task<IActionResult> AddSystemAdminUser([FromBody] CreateUserRequestDTO request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                Type = UserTypes.SystemAdmin,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = request.PhoneNumber
            };
            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Failed to create system admin user", Errors = result.Errors });
            }
            var systemAdminProfile = new SystemAdminProfile
            {
                UserId = user.Id
            };
            await unitOfWork.Repository<SystemAdminProfile>().AddAsync(systemAdminProfile);
          await  userManager.AddToRoleAsync(user, "SystemAdmin");
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "System admin user created successfully" });

        }

       /// <summary>
       /// Retrieves all system administrator user profiles.
       /// </summary>
       /// <returns>An <see cref="IActionResult"/> containing a collection of all system administrator profiles. The response has
       /// status code 200 (OK) with the list of profiles in the response body.</returns>
        [HttpGet("GetAllSystemAdminUsers")]
        public async Task<IActionResult> GetAllSystemAdminUsers()
        {
            var repo = unitOfWork.Repository<SystemAdminProfile>();
            var allSystemAdminProfiles = await repo.ListAllAsync(true);
            UserListDto allSystemAdminProfilesDTO = new Base.Shared.DTOs.UserListDto()
            {
                            Users = allSystemAdminProfiles.Select(profile => new UserDto
                {
                    Id = profile.UserId,
                    FullName = profile.User.FullName,
                    Email = profile.User.Email,
                    UserType = profile.User.Type,
                    IsActive = profile.User.IsActive,
                    ImagePath = profile.User.ImagePath,
                   PhoneNumber = profile.User.PhoneNumber
                }).ToList()
            };
            return Ok(allSystemAdminProfilesDTO);
        }

       /// <summary>
       /// Deletes the system administrator user and associated profile identified by the specified ID.
       /// </summary>
       /// <remarks>This operation removes both the system administrator profile and the associated user
       /// account, if present. If the specified ID does not correspond to an existing system administrator profile, a
       /// 404 Not Found response is returned.</remarks>
       /// <param name="id">The unique identifier of the system administrator profile to delete. Cannot be null or empty.</param>
       /// <returns>An <see cref="IActionResult"/> indicating the result of the delete operation. Returns <see
       /// cref="OkObjectResult"/> if the user was deleted successfully, <see cref="NotFoundObjectResult"/> if the user
       /// was not found, or <see cref="BadRequestObjectResult"/> if the deletion failed.</returns>
        [HttpDelete("DeleteSystemAdminUserById")]
        public async Task<IActionResult> DeleteSystemAdminUserById([FromQuery] string id)
        {
            var user =await userService.GetByIdAsync(id);
       
      
                var result = await userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    return BadRequest(new { Message = "Failed to delete system admin user", Errors = result.Errors });
                }
            //var repo = unitOfWork.Repository<SystemAdminProfile>();
            //var systemAdminProfile = await repo.GetByIdAsync(id);
            //await unitOfWork.Repository<SystemAdminProfile>().DeleteAsync(systemAdminProfile);
        
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "System admin user deleted successfully" });
        }

      /// <summary>
      /// Retrieves the system administrator user profile with the specified identifier.    
      /// </summary>
      /// <param name="id">The unique identifier of the system administrator user to retrieve. Cannot be null.</param>
      /// <returns>An <see cref="OkObjectResult"/> containing the system administrator user profile if found; otherwise, a <see
      /// cref="NotFoundObjectResult"/> indicating that the user was not found.</returns>
        [HttpGet("GetSystemAdminUserById")]
        public async Task<IActionResult> GetSystemAdminUserById([FromQuery] string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("System Admin User Not Found");
            UserDto userdto= new UserDto()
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
        /// Updates the details of a system administrator user identified by the specified ID.
        /// </summary>
        /// <param name="id">The unique identifier of the system administrator user to update. Cannot be null or empty.</param>
        /// <param name="request">An object containing the updated user information. Must not be null.</param>
        /// <returns>An IActionResult indicating the result of the update operation. Returns 200 OK if the update is successful, 404
        /// Not Found if the user or system admin profile does not exist, or 400 Bad Request if the update fails.</returns>
        [HttpPut("UpdateSystemAdmin")]
        public async Task<IActionResult> UpdateSystemAdmin([FromBody] UpdateUserRequestWithIdDTO request)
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
                return BadRequest(new { Message = "Failed to update system admin user", Errors = result.Errors });
            }
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "System admin user updated successfully" });
        }
    }
}
