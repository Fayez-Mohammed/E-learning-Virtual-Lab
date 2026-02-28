using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class UserManagementController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;

        public UserManagementController(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
        }

        /// <summary>
        /// Activates a user account.
        /// </summary>
        /// <param name="userId">The ID of the user to activate.</param>
        /// <returns>An IActionResult indicating success or failure.</returns>
        [HttpPut("users/{userId}/activate")]
        public async Task<IActionResult> ActivateUserAccount(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found");

            user.IsActive = true;
            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(new { Message = "Activation failed", Errors = result.Errors });

            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "User account activated successfully" });
        }

        /// <summary>
        /// Deactivates a user account.
        /// </summary>
        /// <param name="userId">The ID of the user to deactivate.</param>
        /// <returns>An IActionResult indicating success or failure.</returns>
        [HttpPut("users/{userId}/deactivate")]
        public async Task<IActionResult> DeactivateUserAccount(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found");

            user.IsActive = false;
            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(new { Message = "Deactivation failed", Errors = result.Errors });

            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "User account deactivated successfully" });
        }
    }
}
