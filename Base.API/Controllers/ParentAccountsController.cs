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
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class ParentAccountsController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserService userService;

        public ParentAccountsController(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager, IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.userService = userService;
        }

        /// <summary>
        /// Creates a new parent account based on the provided request data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("CreateParentAccount")]
        public async Task<IActionResult> CreateParentAccount([FromBody] CreateParentRequestDTO request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,

                FullName = request.FullName,
                Type = UserTypes.Parent,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = request.PhoneNumber
            };


            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Failed to create Parent user ", Errors = result.Errors });
            }
            var NewParent = new Parent
            {
                UserId = user.Id,
                StudentId = request.StudentId

            };

            await unitOfWork.Repository<Parent>().AddAsync(NewParent);
            await userManager.AddToRoleAsync(user, UserTypes.Parent.ToString());
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = $" Parent user created successfully with ID: {user.Id}" });

        }


        /// <summary>
        /// Retrieves the parent with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetParentById")]
        public async Task<IActionResult> GetParentByIdAsync([FromQuery] string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("Parent Not Found");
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

        ///// <summary>
        ///// Updates the teacher with the specified identifier using the provided request data.
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost("UpdateParentById")]
        //public async Task<IActionResult> UpdateParentById([FromBody] UpdateUserRequestWithIdDTO request)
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
        //        return BadRequest(new { Message = "Failed to update Parent", Errors = result.Errors });
        //    }
        //    await unitOfWork.CompleteAsync();
        //    return Ok(new { Message = "Parent updated successfully" });
        //}
        ///// <summary>
        /// Deletes the parent with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("DeleteParentById")]
        public async Task<IActionResult> DeleteParentById([FromQuery] string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("Parent Not Found");


            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Failed to delete Parent", Errors = result.Errors });
            }

            //var repo = unitOfWork.Repository<SystemAdminProfile>();
            //var systemAdminProfile = await repo.GetByIdAsync(id);
            //await unitOfWork.Repository<SystemAdminProfile>().DeleteAsync(systemAdminProfile);

            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "Parent deleted successfully" });
        }
    }
}
