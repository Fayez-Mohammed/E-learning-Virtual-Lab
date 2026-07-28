using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class ParentAccountsController : ControllerBase
    {
        private readonly IParentAccountsService parentAccountsService;

        public ParentAccountsController(IParentAccountsService parentAccountsService)
        {
            this.parentAccountsService = parentAccountsService;
        }

        /// <summary>
        /// Creates a new parent account based on the provided request data.
        /// </summary>
        /// <param name="request"></param>
        [HttpPost("CreateParentAccount")]
        public async Task<IActionResult> CreateParentAccount([FromBody] CreateParentRequestDTO request)
        {
            var userId = await parentAccountsService.CreateParentAccountAsync(request);
            return Ok(new { Message = $" Parent user created successfully with ID: {userId}" });
        }

        /// <summary>
        /// Retrieves the parent with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        [HttpGet("GetParentById")]
        public async Task<IActionResult> GetParentByIdAsync([FromQuery] string id)
        {
            var result = await parentAccountsService.GetParentByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Deletes the parent with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        [HttpDelete("DeleteParentById")]
        public async Task<IActionResult> DeleteParentById([FromQuery] string id)
        {
            await parentAccountsService.DeleteParentByIdAsync(id);
            return Ok(new { Message = "Parent deleted successfully" });
        }
    }
}
