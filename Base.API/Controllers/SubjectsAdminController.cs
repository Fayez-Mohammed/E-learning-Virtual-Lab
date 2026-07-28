using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class SubjectsAdminController : ControllerBase
    {
        private readonly ISubjectsAdminService subjectsAdminService;

        public SubjectsAdminController(ISubjectsAdminService subjectsAdminService)
        {
            this.subjectsAdminService = subjectsAdminService;
        }

        /// <summary>
        /// Adds multiple subjects to the system using the provided list of subject data.
        /// </summary>
        /// <param name="subjectsDTO"></param>
        /// <returns></returns>
        [HttpPost("AddSubjects")]
        public async Task<IActionResult> AddSubjects([FromBody] List<SubjectDTO> subjectsDTO)
        {
            if (subjectsDTO == null || !subjectsDTO.Any())
                return BadRequest("No subjects provided.");

            var subjects = await subjectsAdminService.AddSubjectsAsync(subjectsDTO);

            return Ok(new { Message = "Subjects added successfully", Subjects = subjects });
        }

        /// <summary>
        /// Retrieves a list of subjects associated with the specified educational stage ID.
        /// </summary>
        /// <param name="educationalStageId"></param>
        /// <returns></returns>
        [HttpGet("GetSubjectsByEducationalStageId")]
        public async Task<IActionResult> GetSubjectsByEducationalStageId([FromQuery] string educationalStageId)
        {
            if (string.IsNullOrEmpty(educationalStageId))
                return BadRequest("Invalid educational stage ID.");

            var subjectDTOs = await subjectsAdminService.GetSubjectsByEducationalStageIdAsync(educationalStageId);

            return Ok(subjectDTOs);
        }

        /// <summary>
        /// Updates the subject with the specified identifier using the provided data.
        /// </summary>
        /// <param name="subject"></param>
        /// <returns></returns>
        [HttpPut("UpdateSubjectById")]
        public async Task<IActionResult> UpdateSubjectById([FromBody] SubjectRequestDTO subject)
        {
            if (subject == null || string.IsNullOrEmpty(subject.Id))
                return BadRequest("Invalid subject data.");

            var subjectDto = await subjectsAdminService.UpdateSubjectByIdAsync(subject);

            return Ok(subjectDto);
        }

        /// <summary>
        /// Deletes the subject with the specified identifier.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("DeleteSubjectById")]
        public async Task<IActionResult> DeleteSubjectById([FromQuery] string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Invalid subject ID.");

            await subjectsAdminService.DeleteSubjectByIdAsync(id);

            return Ok(new { Message = "Subject deleted successfully." });
        }

        /// <summary>
        /// Assigns multiple subjects to a teacher based on the provided data.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("AddSubjectsToTeacher")]
        public async Task<IActionResult> AddSubjectsToTeacher([FromBody] TeacherSubjectsDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.TeacherId) || dto.SubjectIds == null || !dto.SubjectIds.Any())
                return BadRequest("Invalid data provided.");

            await subjectsAdminService.AddSubjectsToTeacherAsync(dto);

            return Ok(new { Message = "Subjects assigned to teacher successfully." });
        }

        /// <summary>
        /// Removes a subject from a teacher based on the provided teacher-subject association ID.
        /// </summary>
        /// <param name="teacherSubjectId"></param>
        /// <returns></returns>
        [HttpDelete("RemoveSubjectsFromTeacherByTeacherSubjectId")]
        public async Task<IActionResult> RemoveSubjectsFromTeacherByTeacherSubjectId([FromQuery] string teacherSubjectId)
        {
            if (string.IsNullOrEmpty(teacherSubjectId))
                return BadRequest("Invalid teacher-subject ID.");

            await subjectsAdminService.RemoveSubjectsFromTeacherByTeacherSubjectIdAsync(teacherSubjectId);

            return Ok(new { Message = "Subject removed from teacher successfully." });
        }

        /// <summary>
        /// Updates the subjects assigned to a teacher based on the provided data.
        /// </summary>
        /// <param name="teacherSubjectsDTO"></param>
        /// <returns></returns>
        [HttpPut("UpdateSubjectsForTeacher")]
        public async Task<IActionResult> UpdateSubjectsForTeacher([FromBody] TeacherSubjectsDTO teacherSubjectsDTO)
        {
            if (teacherSubjectsDTO == null || string.IsNullOrEmpty(teacherSubjectsDTO.TeacherId) || teacherSubjectsDTO.SubjectIds == null)
                return BadRequest("Invalid data provided.");

            await subjectsAdminService.UpdateSubjectsForTeacherAsync(teacherSubjectsDTO);

            return Ok(new { Message = "Teacher's subjects updated successfully." });
        }
    }
}
