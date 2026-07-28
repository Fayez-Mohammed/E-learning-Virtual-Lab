using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class UserManagementController : ControllerBase
    {
        private readonly IUserManagementService userManagementService;

        public UserManagementController(IUserManagementService userManagementService)
        {
            this.userManagementService = userManagementService;
        }

        /// <summary>
        /// Activates a user account.
        /// </summary>
        /// <param name="userId">The ID of the user to activate.</param>
        /// <returns>An IActionResult indicating success or failure.</returns>
        [HttpPut("users/{userId}/activate")]
        public async Task<IActionResult> ActivateUserAccount(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest("User id is required");

            await userManagementService.ActivateUserAccountAsync(userId);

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
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest("User id is required");

            await userManagementService.DeactivateUserAccountAsync(userId);

            return Ok(new { Message = "User account deactivated successfully" });
        }
    }
}
