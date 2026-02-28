using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryProject.Specifications;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class SubjectsAdminController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public SubjectsAdminController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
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
            {
                return BadRequest("No subjects provided.");
            }

            var subjects = subjectsDTO.Select(dto => new Subject
            {
                Name = dto.Name,
                EducationalStageId = dto.EducationalStageId,
                Description = dto.Description

            }).ToList();
            var repo = unitOfWork.Repository<Subject>();
            foreach (var subject in subjects)
            {
                await repo.AddAsync(subject);
            }
            await unitOfWork.CompleteAsync();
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
            {
                return BadRequest("Invalid educational stage ID.");
            }
            var repo = unitOfWork.Repository<Subject>();
            var spec = new BaseSpecification<Subject>(s => s.EducationalStageId == educationalStageId);
            var subjects = await repo.ListAsync(spec);
            if (subjects == null || !subjects.Any())
            {
                return Ok(new List<SubjectRequestDTO>());
            }
            List<SubjectRequestDTO> subjectDTOs = subjects.Select(s => new SubjectRequestDTO
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                EducationalStageId = s.EducationalStageId
            }).ToList();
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
            {
                return BadRequest("Invalid subject data.");
            }
            var repo = unitOfWork.Repository<Subject>();
            var existingSubject = await repo.GetByIdAsync(subject.Id);
            if (existingSubject == null)
            {
                return NotFound("Subject not found.");
            }
            existingSubject.Name = subject.Name;
            existingSubject.Description = subject.Description;
            existingSubject.EducationalStageId = subject.EducationalStageId;
            await repo.UpdateAsync(existingSubject);
            await unitOfWork.CompleteAsync();
            Subject subjectdto = new Subject
            {
                Id = existingSubject.Id,
                Name = existingSubject.Name,
                Description = existingSubject.Description,
                EducationalStageId = existingSubject.EducationalStageId
            };
            return Ok(subjectdto);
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
            {
                return BadRequest("Invalid subject ID.");
            }
            var repo = unitOfWork.Repository<Subject>();
            var existingSubject = await repo.GetByIdAsync(id);
            if (existingSubject == null)
            {
                return NotFound("Subject not found.");
            }
            await repo.DeleteAsync(existingSubject);
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "Subject deleted successfully." });
        }

        /// <summary>
        /// Assigns multiple subjects to a teacher based on the provided data.
        /// </summary>
        /// <param name="teacherSubjectsDTO"></param>
        /// <returns></returns>

        [HttpPost("AddSubjectsToTeacher")]
        public async Task<IActionResult> AddSubjectsToTeacher([FromBody] TeacherSubjectsDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.TeacherId) || dto.SubjectIds == null || !dto.SubjectIds.Any())
                return BadRequest("Invalid data provided.");

            var teacherRepo = unitOfWork.Repository<Teacher>();
            var subjectRepo = unitOfWork.Repository<Subject>();
            var tsRepo = unitOfWork.Repository<TeacherSubject>();
            var spec = new BaseSpecification<Teacher>(t => t.Id == dto.TeacherId);
            var teacher = await teacherRepo.GetEntityWithSpecAsync(spec, true);



            // تأكد أن المدرس موجود
            if (teacher == null)
                return BadRequest("Teacher does not exist.");

            foreach (var subjectId in dto.SubjectIds)
            {
                var specs = new BaseSpecification<Subject>(s => s.Id == subjectId);
                var subject = await subjectRepo.GetEntityWithSpecAsync(specs, true);

                // تأكد أن المادة موجودة
                if (subject == null)
                    return BadRequest($"Subject with ID {subjectId} does not exist.");

                //// تأكد أنه مش موجود مسبقًا
                //var exists = await tsRepo.AnyAsync(ts =>
                //    ts.TeacherId == dto.TeacherId &&
                //    ts.SubjectId == subjectId);

                //if (exists)
                //    continue;

                // إضافة الربط
                var teacherSubject = new TeacherSubject
                {
                    TeacherId = dto.TeacherId,
                    SubjectId = subjectId
                };

                await tsRepo.AddAsync(teacherSubject);
            }

            await unitOfWork.CompleteAsync();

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
            {
                return BadRequest("Invalid teacher-subject ID.");
            }
            var repo = unitOfWork.Repository<TeacherSubject>();
            var existingTeacherSubject = await repo.GetByIdAsync(teacherSubjectId);
            if (existingTeacherSubject == null)
            {
                return NotFound("Teacher-subject association not found.");
            }
            await repo.DeleteAsync(existingTeacherSubject);
            await unitOfWork.CompleteAsync();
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
            {
                return BadRequest("Invalid data provided.");
            }
            var repo = unitOfWork.Repository<TeacherSubject>();
            var spec = new BaseSpecification<TeacherSubject>(ts => ts.TeacherId == teacherSubjectsDTO.TeacherId);
            var existingTeacherSubjects = await repo.ListAsync(spec);
            if (existingTeacherSubjects == null)
            {
                return NotFound("No subjects found for the specified teacher.");
            }

            await repo.RemoveRangeAsync(existingTeacherSubjects);
            foreach (var subjectId in teacherSubjectsDTO.SubjectIds)
            {
                var teacherSubject = new TeacherSubject
                {
                    TeacherId = teacherSubjectsDTO.TeacherId,
                    SubjectId = subjectId
                };
                await repo.AddAsync(teacherSubject);
            }
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "Teacher's subjects updated successfully." });

        }
    }
}
