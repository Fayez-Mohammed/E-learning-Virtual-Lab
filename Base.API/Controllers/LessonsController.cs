using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class LessonsController : ControllerBase
    {
        private readonly ILessonsService lessonsService;

        public LessonsController(ILessonsService lessonsService)
        {
            this.lessonsService = lessonsService;
        }

        /// <summary>
        /// Get TeacherSubjects of Current Teacher
        /// </summary>
        [HttpGet("TeacherSubjectsOfCurrentTeacher")]
        public async Task<IActionResult> GetTeacherSubjectsOfCurrentTeacher()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await lessonsService.GetTeacherSubjectsOfCurrentTeacherAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Get TeacherSubjectLessonsAttachments by TeacherSubjectId for Current Teacher
        /// </summary>
        /// <param name="teacherSubjectId"></param>
        [HttpGet("TeacherSubjectLessonsAttachmentsByCurrentTeacher")]
        public async Task<IActionResult> GetTeacherSubjectLessonsAttachmentsByCurrentTeacher([FromQuery] string teacherSubjectId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await lessonsService.GetTeacherSubjectLessonsAttachmentsByCurrentTeacherAsync(userId, teacherSubjectId);
            return Ok(result);
        }

        /// <summary>
        /// Get TeacherSubjects by TeacherId
        /// </summary>
        /// <param name="teacherId"></param>
        [HttpGet("TeacherSubjectsByTeacherId")]
        public async Task<IActionResult> GetTeacherSubjectsByTeacherId([FromQuery] string teacherId)
        {
            var result = await lessonsService.GetTeacherSubjectsByTeacherIdAsync(teacherId);
            return Ok(result);
        }

        /// <summary>
        /// Create Lesson
        /// </summary>
        /// <param name="lessonDTO"></param>
        [HttpPost("CreateLesson")]
        public async Task<IActionResult> CreateLesson([FromBody] TeacherSubjectLessonDTO lessonDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var lessonId = await lessonsService.CreateLessonAsync(lessonDTO);
            return Ok(new { Message = "Lesson created successfully", LessonId = lessonId });
        }

        /// <summary>
        /// Update Lesson
        /// </summary>
        /// <param name="lessonDTO"></param>
        [HttpPut("UpdateLesson")]
        public async Task<IActionResult> UpdateLesson([FromBody] TeacherSubjectLessonRequestDTO lessonDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await lessonsService.UpdateLessonAsync(lessonDTO);
            return Ok(new { Message = "Lesson updated successfully" });
        }

        /// <summary>
        /// Deletes the lesson with the specified identifier.
        /// </summary>
        /// <param name="lessonId">The unique identifier of the lesson to delete. Cannot be null or empty.</param>
        [HttpDelete("DeleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] string lessonId)
        {
            await lessonsService.DeleteLessonAsync(lessonId);
            return Ok(new { Message = "Lesson deleted successfully" });
        }
    }
}
