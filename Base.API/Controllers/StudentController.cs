using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/v1/student")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService studentService;

        public StudentController(IStudentService studentService)
        {
            this.studentService = studentService;
        }

        /// <summary>
        /// Get Student Dashboard
        /// </summary>
        /// <returns></returns>
        // --- Dashboard ---
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var dashboard = await studentService.GetDashboardAsync(userId);
            return Ok(dashboard);
        }

        /// <summary>
        /// Retrieves the list of grades for the currently authenticated student.
        /// </summary>
        /// <remarks>Each grade entry includes the subject name, teacher's full name, grade value, grade
        /// type, and the date the grade was recorded. This endpoint requires the user to be authenticated as a
        /// student.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing a collection of grade details for the current student. Returns
        /// <see cref="UnauthorizedResult"/> if the user is not authenticated.</returns>
        // --- Grades ---
        [HttpGet("my-grades")]
        public async Task<IActionResult> GetMyGrades()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var gradeDtos = await studentService.GetMyGradesAsync(userId);
            return Ok(gradeDtos);
        }

        /// <summary>
        /// Retrieves the attendance records for the currently authenticated student.
        /// </summary>
        /// <remarks>The returned attendance records include the date, subject name, teacher's full name,
        /// classroom name, attendance status, and any notes for each entry. This endpoint requires the user to be
        /// authenticated as a student.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing a collection of attendance records for the current student.
        /// Returns <see langword="Unauthorized"/> if the user is not authenticated.</returns>
        // --- Attendance ---
        [HttpGet("my-attendance")]
        public async Task<IActionResult> GetAttendance()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var attendanceDtos = await studentService.GetAttendanceAsync(userId);
            return Ok(attendanceDtos);
        }

        /// <summary>
        /// Retrieves the list of lessons available to the currently authenticated student.
        /// </summary>
        /// <remarks>Each lesson includes its subject name, title, description, and any associated
        /// attachments. This endpoint is accessible only to authenticated students.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing a collection of lessons for the student. Returns <see langword="401
        /// Unauthorized"/> if the user is not authenticated, or <see langword="404 Not Found"/> if the student is not
        /// enrolled in a classroom.</returns>
        // --- Lessons ---
        [HttpGet("my-lessons")]
        public async Task<IActionResult> GetMyLessons()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var lessonsList = await studentService.GetMyLessonsAsync(userId);
            return Ok(lessonsList);
        }

        /// <summary>
        /// Get Notifications
        /// </summary>
        /// <returns></returns>
        // --- Notifications ---
        [HttpGet("notifications")]
        public async Task<IActionResult> GetNotifications()
        {
            var notifications = await studentService.GetNotificationsAsync();
            return Ok(notifications);
        }

        // --- Profile ---
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var profileDto = await studentService.GetProfileAsync(userId);
            return Ok(profileDto);
        }

        /// <summary>
        /// Updates the authenticated user's profile information with the provided data.
        /// </summary>
        /// <remarks>This method requires the user to be authenticated. Only the profile of the currently
        /// logged-in user can be updated.</remarks>
        /// <param name="model">An object containing the new profile details to apply, such as full name and phone number. Cannot be null.</param>
        /// <returns>An <see cref="OkObjectResult"/> containing a success message if the update is successful; otherwise, a <see
        /// cref="NotFoundResult"/> if the user does not exist.</returns>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await studentService.UpdateProfileAsync(userId, model);

            return Ok(new { Message = "Profile updated successfully" });
        }

        /// <summary>
        /// Retrieves the student's schedule for a specific day.
        /// </summary>
        /// <param name="day">The day of the week (e.g., 1 for Sunday, 2 for Monday, etc.).</param>
        /// <returns>A list of schedule entries for the specified day.</returns>
        [HttpGet("schedule-by-day")]
        public async Task<IActionResult> GetScheduleByDay([FromQuery] int day)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var scheduleDtos = await studentService.GetScheduleByDayAsync(userId, day);
            return Ok(scheduleDtos);
        }
    }
}
