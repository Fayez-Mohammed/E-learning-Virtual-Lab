using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class RolesController : ControllerBase
    {
        private readonly IRolesService rolesService;

        public RolesController(IRolesService rolesService)
        {
            this.rolesService = rolesService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
            {
                throw new BadRequestException("Role Name is Required");
            }

            await rolesService.CreateRoleAsync(roleName);

            return Ok(new ApiResponseDTO(201, $"Role '{roleName}' created successfully."));
        }

        [HttpGet("list")]
        public IActionResult GetRoles()
        {
            var result = rolesService.GetRoles();
            return Ok(new ApiResponseDTO(200, "All Roles", result));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                throw new BadRequestException("Role name is required.");
            }

            await rolesService.DeleteRoleAsync(roleName);

            return Ok(new ApiResponseDTO(200, $"Role '{roleName}' deleted successfully."));
        }
    }
}
