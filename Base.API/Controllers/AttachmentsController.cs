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
    public class AttachmentsController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public AttachmentsController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Creates a new attachment for a lesson.
        /// </summary>
        /// <param name="attatchment">The attachment data to create.</param>
        /// <returns>An IActionResult indicating the result of the create operation.</returns>
        [HttpPost("CreateAttachment")]
        public async Task<IActionResult> CreateAttachment([FromBody] AttatchmentDTO attatchment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var attachment = new TeacherSubjectLessonAttachment
            {
                TeacherSubjectLessonId = attatchment.TeacherSubjectLessonId,
                Attachment = attatchment.Attachment,
                AttachmentURL = attatchment.AttachmentURL,
                AttachmentTitle = attatchment.AttachmentTitle,
                AttachmentDescription = attatchment.AttachmentDescription
            };
            await unitOfWork.Repository<TeacherSubjectLessonAttachment>().AddAsync(attachment);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0) return StatusCode(500, "Failed to save attachment");
            return Ok(new { Message = "Attachment created successfully", AttachmentId = attachment.Id });
        }

        /// <summary>
        /// Deletes the attachment with the specified identifier.
        /// </summary>
        /// <param name="attachmentId">The unique identifier of the attachment to delete. Cannot be null or empty.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation. Returns <see cref="OkObjectResult"/> if
        /// the attachment was deleted successfully, <see cref="NotFoundObjectResult"/> if the attachment does not exist, or
        /// <see cref="StatusCodeResult"/> with status code 500 if the deletion fails.</returns>
        [HttpDelete("DeleteAttachment")]
        public async Task<IActionResult> DeleteAttachment([FromQuery] string attachmentId)
        {
            var attachment = await unitOfWork.Repository<TeacherSubjectLessonAttachment>().GetByIdAsync(attachmentId);
            if (attachment == null)
                return NotFound("Attachment not found");
            await unitOfWork.Repository<TeacherSubjectLessonAttachment>().DeleteAsync(attachment);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0) return StatusCode(500, "Failed to delete attachment");
            return Ok(new { Message = "Attachment deleted successfully" });
        }

        /// <summary>
        /// Updates an existing attachment.
        /// </summary>
        /// <param name="attatchment"></param>
        /// <returns></returns>
        [HttpPut("UpdateAttatchment")]
        public async Task<IActionResult> UpdateAttatchment([FromBody] AttatchmentWithIdDTO attatchment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var attachment = await unitOfWork.Repository<TeacherSubjectLessonAttachment>().GetByIdAsync(attatchment.Id);
            if (attachment == null)
                return NotFound("Attachment not found");

            attachment.AttachmentURL = attatchment.AttachmentURL;
            attachment.AttachmentTitle = attatchment.AttachmentTitle;
            attachment.AttachmentDescription = attatchment.AttachmentDescription;

            await unitOfWork.Repository<TeacherSubjectLessonAttachment>().UpdateAsync(attachment);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0) return StatusCode(500, "Failed to update attachment");
            return Ok(new { Message = "Attachment updated successfully" });
        }
        /// <summary>
        ///  Retrieves a list of attachments associated with a specific lesson.
        /// </summary>
        /// <param name="lessonId">The unique identifier of the lesson for which to retrieve attachments.</param>
        /// <returns>An <see cref="IActionResult"/> containing a list of attachments associated with the specified lesson.</returns>

        [HttpGet("GetAttachmentsByLessonId")]
        public async Task<IActionResult> GetAttachmentsByLessonId([FromQuery] string lessonId)
        {
            var spec = new BaseSpecification<TeacherSubjectLessonAttachment>(a => a.TeacherSubjectLessonId == lessonId);
            var attachments = await unitOfWork.Repository<TeacherSubjectLessonAttachment>().ListAsync(spec);
            var attachmentDtos = attachments.Select(a => new AttatchmentWithId2DTO
            {
                Id = a.Id,
                TeacherSubjectLessonId = a.TeacherSubjectLessonId,
                AttachmentURL = a.AttachmentURL,
                AttachmentTitle = a.AttachmentTitle,
                AttachmentDescription = a.AttachmentDescription
            }).ToList();
            return Ok(attachmentDtos);
        }
        /// <summary>
        /// Retrieves all lesson attachments associated with the currently authenticated teacher.
        /// </summary>
        /// <remarks>This method requires the user to be authenticated. If the user is not found or the
        /// teacher profile does not exist, the method returns an appropriate error response. The attachments are
        /// gathered from all lessons associated with the teacher's subjects.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing a list of <see cref="TeacherSubjectLessonAttachmentDTO"/> objects
        /// representing the attachments for the lessons taught by the current teacher. Returns an empty list if no
        /// attachments are found, or an error response if the user is not authenticated or the teacher profile does not
        /// exist.</returns>
        [HttpGet("GetAllAttachmentsOfCurrentTeacher")]
        public async Task<IActionResult> GetAllAttachmentsOfCurrentTeacher()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found");

            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                return NotFound("Teacher profile not found");

            var teacherSubjectSpec = new BaseSpecification<TeacherSubject>(ts => ts.TeacherId == teacher.Id);
            var teacherSubjects = await unitOfWork.Repository<TeacherSubject>().ListAsync(teacherSubjectSpec);
            var subjectIds = teacherSubjects.Select(ts => ts.Id).ToList();

         
            var lessonSpec = new BaseSpecification<TeacherSubjectLesson>(
                l => subjectIds.Contains(l.TeacherSubjectId));
            lessonSpec.AddInclude(l => l.Attachments);

            var allLessons = await unitOfWork.Repository<TeacherSubjectLesson>().ListAsync(lessonSpec);

            var allAttachments = allLessons
                .SelectMany(lesson => lesson.Attachments.Select(attachment =>
                    new TeacherSubjectLessonAttachmentDTO
                    {
                        Id = attachment.Id,
                        TeacherSubjectLessonId = attachment.TeacherSubjectLessonId,
                        Attachment = attachment.Attachment,
                        AttachmentURL = attachment.AttachmentURL,
                        AttachmentTitle = attachment.AttachmentTitle,
                        AttachmentDescription = attachment.AttachmentDescription
                    }))
                .ToList();

            return Ok(allAttachments);
        }
    }
}
