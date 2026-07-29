using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.Services.Implementations;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Base.API.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UserRolesController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserRolesController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddUserToRole([FromBody] UserRoleDTO model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                throw new BadRequestException(errors);
            }

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null)
            {
                throw new NotFoundException($"User with email '{model.Email}' not found.");
            }

            var roleExists = await _roleManager.RoleExistsAsync(model.Role.Trim());
            if (!roleExists)
            {
                throw new NotFoundException($"Role '{model.Role}' does not exist.");
            }

            if (await _userManager.IsInRoleAsync(user, model.Role.Trim()))
            {
                return Ok(new ApiResponseDTO(201, $"User '{model.Email}' is already in role '{model.Role}'."));

            }


            var result = await _userManager.AddToRoleAsync(user, model.Role.Trim());

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new BadRequestException(errors);
            }
            return Ok(new ApiResponseDTO(200, $"User '{model.Email}' added to role '{model.Role}' successfully."));

        }

        [HttpPost("remove")]
        public async Task<IActionResult> RemoveUserFromRole([FromBody] UserRoleDTO model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                throw new BadRequestException(errors);
            }

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null)
            {
                throw new NotFoundException($"User with email '{model.Email}' not found.");
            }

            var roleExists = await _roleManager.RoleExistsAsync(model.Role.Trim());
            if (!roleExists)
            {
                throw new NotFoundException($"Role '{model.Role}' does not exist.");
            }

            if (!await _userManager.IsInRoleAsync(user, model.Role.Trim()))
            {
                throw new NotFoundException($"User '{model.Email}' is not currently in role '{model.Role}'.");
            }


            var result = await _userManager.RemoveFromRoleAsync(user, model.Role.Trim());

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new BadRequestException(errors);
            }
            return Ok(new ApiResponseDTO(200, $"User '{model.Email}' removed from role '{model.Role}' successfully."));
        }
      
        [HttpGet("getUserRoles")]
        public async Task<IActionResult> GetUserRoles(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new BadRequestException("Email parameter is required.");
            }

            var user = await _userManager.FindByEmailAsync(email.Trim());
            if (user == null)
            {
                throw new NotFoundException($"User with email '{email}' not found.");
            }

            var roles = await _userManager.GetRolesAsync(user);

            return Ok(new ApiResponseDTO(200, $"List of Roles to User '{user.Id}'", roles.ToList()));
        }
    }
}
