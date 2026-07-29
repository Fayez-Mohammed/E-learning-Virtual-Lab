
using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Services.Implementations;
using Base.Services.Interfaces;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Base.API.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] 
    public class AdminController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProfileService _userProfileService;
        public AdminController(UserManager<ApplicationUser> userManager,IUnitOfWork unitOfWork, IUserProfileService userProfileService)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _userProfileService = userProfileService; 
        }
        /// <summary>
        /// Get All Users
        /// </summary>
        /// <returns>قائمة المستخدمين</returns>
        /// <response code="200">All Users</response>
        /// <response code="401">you are not authorized</response>
        /// <response code="403">Forbidden to access this end point</response>
        /// <response code="404">No users found in the system.</response>
        /// <response code="500">Internal Server Error</response>
        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
          
            var users = _userManager.Users.ToList();

            if (users == null || !users.Any())
            {
                throw new NotFoundException("No users found in the system.");
            }

           
            var userRolesMap = new Dictionary<string, IList<string>>();

            foreach (var user in users)
            {
               
                var roles = await _userManager.GetRolesAsync(user);
                userRolesMap.Add(user.Id, roles.ToList());
            }

            var result = users.Select(user => new
            {
                user.Id,
                user.Email,
                Roles = userRolesMap.ContainsKey(user.Id) ? userRolesMap[user.Id] : new List<string>()
            });

            return Ok(new ApiResponseDTO(200, "All Users", result) );
        }

        // <summary>
        /// ✅ Get the current user's info using the JWT token (no need for email)
        /// </summary>
        [HttpGet("GetCurrentUser")]
        [Authorize] // Requires valid JWT token
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var profileRepository = _unitOfWork.Repository<UserProfile>();
           
                if (User.Identity == null || !User.Identity.IsAuthenticated)
                {
                    throw new UnauthorizedException("The user is not authenticated.");
                }

        
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    throw new NotFoundException("User account no longer exists in the system.");
                }

                var roles = await _userManager.GetRolesAsync(user);

                var profile = await profileRepository.GetByIdAsync(user.Id);

                var result = new
                {
                    user.Id,
                    user.Email,
                    user.UserName,
                    IsEmailConfirmed = user.EmailConfirmed,
                    Roles = roles,
                    Profile = new
                    {
                        //FullName = profile?.FullName,
                        //PhoneNumber = profile?.PhoneNumber,
                    }
                };
                return Ok(new ApiResponseDTO(200, "Current User", result));
            }
            catch (Exception ex)
            {
                throw new InternalServerException("Internal server error while processing request.");
            }
        }

        [HttpDelete("deleteUser")]
        public async Task<IActionResult> DeleteUserByUserID(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
               throw new BadRequestException("User ID is required.");

            var success = await _userProfileService.DeleteAsync(userID);

            if (!success)
            {
                throw new NotFoundException($"Failed to delete profile or user with ID '{userID}'.");
            }

            return Ok(new ApiResponseDTO(200,$"Profile and linked user (if exists) deleted successfully."));
        }
    }
}
