using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class AttachmentsController : ControllerBase
    {
        private readonly IAttachmentService attachmentService;

        public AttachmentsController(IAttachmentService attachmentService)
        {
            this.attachmentService = attachmentService;
        }

        /// <summary>
        /// Creates a new attachment for a lesson.
        /// </summary>
        [HttpPost("CreateAttachment")]
        public async Task<IActionResult> CreateAttachment([FromBody] AttatchmentDTO attatchment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var attachmentId = await attachmentService.CreateAttachmentAsync(attatchment);

            return Ok(new { Message = "Attachment created successfully", AttachmentId = attachmentId });
        }

        /// <summary>
        /// Deletes the attachment with the specified identifier.
        /// </summary>
        [HttpDelete("DeleteAttachment")]
        public async Task<IActionResult> DeleteAttachment([FromQuery] string attachmentId)
        {
            await attachmentService.DeleteAttachmentAsync(attachmentId);
            return Ok(new { Message = "Attachment deleted successfully" });
        }

        /// <summary>
        /// Updates an existing attachment.
        /// </summary>
        [HttpPut("UpdateAttatchment")]
        public async Task<IActionResult> UpdateAttatchment([FromBody] AttatchmentWithIdDTO attatchment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await attachmentService.UpdateAttachmentAsync(attatchment);

            return Ok(new { Message = "Attachment updated successfully" });
        }

        /// <summary>
        /// Retrieves a list of attachments associated with a specific lesson.
        /// </summary>
        [HttpGet("GetAttachmentsByLessonId")]
        public async Task<IActionResult> GetAttachmentsByLessonId([FromQuery] string lessonId)
        {
            var attachmentDtos = await attachmentService.GetAttachmentsByLessonIdAsync(lessonId);
            return Ok(attachmentDtos);
        }

        /// <summary>
        /// Retrieves all lesson attachments associated with the currently authenticated teacher.
        /// </summary>
        [HttpGet("GetAllAttachmentsOfCurrentTeacher")]
        public async Task<IActionResult> GetAllAttachmentsOfCurrentTeacher()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var attachments = await attachmentService.GetAllAttachmentsOfCurrentTeacherAsync(userId);
            return Ok(attachments);
        }
    }
}
