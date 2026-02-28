using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryProject.Specifications;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class LessonsController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public LessonsController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Get TeacherSubjects of Current Teacher
        /// </summary>
        /// <returns></returns>
        [HttpGet("TeacherSubjectsOfCurrentTeacher")]
        public async Task<IActionResult> GetTeacherSubjectsOfCurrentTeacher()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found");

            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                return NotFound("Teacher profile not found");
            var spec = new BaseSpecification<TeacherSubject>(ts => ts.TeacherId == teacher.Id);
            spec.AddInclude(ts => ts.Subject);

            var teacherSubjects = await unitOfWork.Repository<TeacherSubject>().ListAsync(spec);
            var subjectslist = teacherSubjects.Select(ts => new SubjectRequestDTO
            {
                Id = ts.Subject.Id,
                Name = ts.Subject.Name,
                Description = ts.Subject.Description,
                TeacherSubjectId = ts.Id,
                EducationalStageId = ts.Subject.EducationalStageId
            }).ToList();

            return Ok(subjectslist);
        }

        /// <summary>
        /// Get TeacherSubjectLessonsAttachments by TeacherSubjectId for Current Teacher
        /// </summary>
        /// <param name="teacherSubjectId"></param>
        /// <returns></returns>
        [HttpGet("TeacherSubjectLessonsAttachmentsByCurrentTeacher")]
        public async Task<IActionResult> GetTeacherSubjectLessonsAttachmentsByCurrentTeacher([FromQuery] string teacherSubjectId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found");
            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                return NotFound("Teacher profile not found");
            var teacherSubjectSpec = new BaseSpecification<TeacherSubject>(ts => ts.Id == teacherSubjectId && ts.TeacherId == teacher.Id);
            var teacherSubject = await unitOfWork.Repository<TeacherSubject>().GetEntityWithSpecAsync(teacherSubjectSpec);
            if (teacherSubject == null)
                return NotFound("TeacherSubject not found or does not belong to the current teacher");
            var lessonSpec = new BaseSpecification<TeacherSubjectLesson>(l => l.TeacherSubjectId == teacherSubjectId);
            lessonSpec.AddOrderBy(l => l.Sort);
            var lessons = await unitOfWork.Repository<TeacherSubjectLesson>().ListAsync(lessonSpec);
            if (lessons == null)
                return NotFound("No lessons found for the specified TeacherSubject");
            var TeacherSubjectLessonsWithAttachments = lessons.Select(lesson => new TeacherSubjectLessonRequestWithtslIdDTO
            {
                Id = lesson.Id,
                LessonTitle = lesson.LessonTitle,
                LessonDescription = lesson.LessonDescription,
                Sort = lesson.Sort,
                TeacherSubjectId = lesson.TeacherSubjectId,
                TeacherSubjectLessonId = lesson.Id,
                // Attachments = new List<TeacherSubjectLessonAttachmentDTO>()
            }).ToList();
            return Ok(TeacherSubjectLessonsWithAttachments);
        }

        /// <summary>
        /// Get TeacherSubjects by TeacherId
        /// </summary>
        /// <param name="teacherId"></param>
        /// <returns></returns>
        [HttpGet("TeacherSubjectsByTeacherId")]
        public async Task<IActionResult> GetTeacherSubjectsByTeacherId([FromQuery] string teacherId)
        {
            var repo = unitOfWork.Repository<TeacherSubject>();
            var spec = new BaseSpecification<TeacherSubject>(ts => ts.TeacherId == teacherId);
            spec.AddInclude(ts => ts.Subject);
            var teacherSubjects = await repo.ListAsync(spec);
            var subjectslist = teacherSubjects.Select(ts => new SubjectRequestDTO
            {
                Id = ts.Subject.Id,
                Name = ts.Subject.Name,
                Description = ts.Subject.Description,
                TeacherSubjectId = ts.Id,
                EducationalStageId = ts.Subject.EducationalStageId
            }).ToList();

          
            return Ok(subjectslist);
        }

        /// <summary>
        /// Create Lesson
        /// </summary>
        /// <param name="lessonDTO"></param>
        /// <returns></returns>
        [HttpPost("CreateLesson")]
        public async Task<IActionResult> CreateLesson([FromBody] TeacherSubjectLessonDTO lessonDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var lesson = new TeacherSubjectLesson
            {
                LessonTitle = lessonDTO.LessonTitle,
                LessonDescription = lessonDTO.LessonDescription,
                Sort = lessonDTO.Sort,
                TeacherSubjectId = lessonDTO.TeacherSubjectId
            };
            await unitOfWork.Repository<TeacherSubjectLesson>().AddAsync(lesson);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0) return StatusCode(500, "Failed to save lesson");
            return Ok(new { Message = "Lesson created successfully", LessonId = lesson.Id });
        }

        /// <summary>
        /// Update Lesson
        /// </summary>
        /// <param name="lessonDTO"></param>
        /// <returns></returns>
        [HttpPut("UpdateLesson")]
        public async Task<IActionResult> UpdateLesson([FromBody] TeacherSubjectLessonRequestDTO lessonDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var lesson = await unitOfWork.Repository<TeacherSubjectLesson>().GetByIdAsync(lessonDTO.Id);
            if (lesson == null)
                return NotFound("Lesson not found");
            lesson.LessonTitle = lessonDTO.LessonTitle;
            lesson.LessonDescription = lessonDTO.LessonDescription;
            lesson.Sort = lessonDTO.Sort;
            lesson.TeacherSubjectId = lessonDTO.TeacherSubjectId;
            await unitOfWork.Repository<TeacherSubjectLesson>().UpdateAsync(lesson);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0) return StatusCode(500, "Failed to update lesson");
            return Ok(new { Message = "Lesson updated successfully" });
        }

        /// <summary>
        /// Deletes the lesson with the specified identifier.
        /// </summary>
        /// <param name="lessonId">The unique identifier of the lesson to delete. Cannot be null or empty.</param>
        /// <returns>An IActionResult indicating the result of the delete operation. Returns 200 OK if the lesson was deleted
        /// successfully, 404 Not Found if the lesson does not exist, or 500 Internal Server Error if the deletion fails.</returns>
        [HttpDelete("DeleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] string lessonId)
        {
            var lesson = await unitOfWork.Repository<TeacherSubjectLesson>().GetByIdAsync(lessonId);
            if (lesson == null)
                return NotFound("Lesson not found");
            await unitOfWork.Repository<TeacherSubjectLesson>().DeleteAsync(lesson);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0) return StatusCode(500, "Failed to delete lesson");
            return Ok(new { Message = "Lesson deleted successfully" });
        }
    }
}
