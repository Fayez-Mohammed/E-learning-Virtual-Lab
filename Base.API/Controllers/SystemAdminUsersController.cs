using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/SystemAdmin")]
    [ApiController]
    [Authorize(Roles = "SystemAdmin")]
    public class SystemAdminUsersController : ControllerBase
    {
        private readonly ISystemAdminUsersService systemAdminUsersService;

        public SystemAdminUsersController(ISystemAdminUsersService systemAdminUsersService)
        {
            this.systemAdminUsersService = systemAdminUsersService;
        }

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
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await systemAdminUsersService.AddSystemAdminUserAsync(request);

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
            var allSystemAdminProfilesDTO = await systemAdminUsersService.GetAllSystemAdminUsersAsync();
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
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("System admin user id is required");

            await systemAdminUsersService.DeleteSystemAdminUserByIdAsync(id);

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
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("System admin user id is required");

            var userdto = await systemAdminUsersService.GetSystemAdminUserByIdAsync(id);

            return Ok(userdto);
        }

        /// <summary>
        /// Updates the details of a system administrator user identified by the specified ID.
        /// </summary>
        /// <param name="request">An object containing the updated user information. Must not be null.</param>
        /// <returns>An IActionResult indicating the result of the update operation. Returns 200 OK if the update is successful, 404
        /// Not Found if the user or system admin profile does not exist, or 400 Bad Request if the update fails.</returns>
        [HttpPut("UpdateSystemAdmin")]
        public async Task<IActionResult> UpdateSystemAdmin([FromBody] UpdateUserRequestWithIdDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await systemAdminUsersService.UpdateSystemAdminAsync(request);

            return Ok(new { Message = "System admin user updated successfully" });
        }
    }
}
