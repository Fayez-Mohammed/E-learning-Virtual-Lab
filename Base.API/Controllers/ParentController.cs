using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/v1/parent")]
    [ApiController]
    [Authorize(Roles = "Parent")]
    public class ParentController : ControllerBase
    {
        private readonly IParentService parentService;

        public ParentController(IParentService parentService)
        {
            this.parentService = parentService;
        }

        /// <summary>
        /// Retrieves the information of the child student linked to the current parent account.
        /// </summary>
        // --- Child Info ---
        [HttpGet("my-child-info")]
        public async Task<IActionResult> GetChildInfo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await parentService.GetChildInfoAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the grades for the linked student, including associated subject and teacher information.
        /// </summary>
        // --- Grades ---
        [HttpGet("my-child/grades")]
        public async Task<IActionResult> GetChildGrades()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await parentService.GetChildGradesAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the attendance records for the child student linked to the authenticated parent.
        /// </summary>
        [HttpGet("my-child/attendance")]
        public async Task<IActionResult> GetChildAttendance()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await parentService.GetChildAttendanceAsync(userId);
            return Ok(result);
        }

        // --- Lessons ---
        /// <summary>
        /// Retrieves the lessons for the child student linked to the authenticated parent.
        /// </summary>
        [HttpGet("my-child/lessons")]
        public async Task<IActionResult> GetChildLessons()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await parentService.GetChildLessonsAsync(userId);
            return Ok(result);
        }

        // --- Notifications ---
        /// <summary>
        /// Retrieves the notifications for the child student linked to the authenticated parent.
        /// </summary>
        [HttpGet("my-child/notifications")]
        public async Task<IActionResult> GetChildNotifications()
        {
            var result = await parentService.GetChildNotificationsAsync();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the profile information for the currently authenticated user, including their full name, email
        /// address, phone number, and associated student ID.
        /// </summary>
        // --- Profile ---
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await parentService.GetProfileAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Updates the authenticated user's profile information, including full name and phone number.
        /// </summary>
        /// <param name="model">The updated profile information to apply. Both the full name and phone number must be provided and cannot be
        /// null.</param>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await parentService.UpdateProfileAsync(userId, model);
            return Ok(new { Message = "Profile updated successfully" });
        }
    }
}
