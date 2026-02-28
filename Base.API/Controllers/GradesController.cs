using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryProject.Specifications;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class GradesController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public GradesController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        // --- Helper Method ---
        private async Task<string?> GetCurrentTeacherProfileId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return null;

            // Synchronous lookup for simplicity (Consider async in production service)
            var spec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher =await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(spec);

            return teacher?.Id;
        }

        /////////////// for grades end point////////////////////////////////////////////
        ///

        [HttpPost("grades/batch")]
        public async Task<IActionResult> SaveOrUpdateGradesBatch([FromBody] List<StudentGradeDTO> gradeDtos)
        {
            if (gradeDtos == null || !gradeDtos.Any())
                return BadRequest("No grades provided.");

            var teacherId =await GetCurrentTeacherProfileId();
            if (teacherId == null) return Unauthorized("Teacher profile not found.");

            foreach (var dto in gradeDtos)
            {
                var spec = new BaseSpecification<StudentGrade>(g =>
                    g.StudentId == dto.StudentId &&
                    g.SubjectId == dto.SubjectId &&
                    g.TeacherId == teacherId);

                var existing = await unitOfWork.Repository<StudentGrade>().GetEntityWithSpecAsync(spec);

                if (existing != null)
                {
                    existing.GradeValue = dto.GradeValue;
                    existing.GradeType = dto.GradeType;
                    existing.DateRecorded = DateTime.UtcNow;
                    await unitOfWork.Repository<StudentGrade>().UpdateAsync(existing);
                }
                else
                {
                    var grade = new StudentGrade
                    {
                        StudentId = dto.StudentId,
                        SubjectId = dto.SubjectId,
                        TeacherId = teacherId ,
                        GradeValue = dto.GradeValue,
                        GradeType = dto.GradeType,
                        DateRecorded = DateTime.UtcNow
                    };
                    await unitOfWork.Repository<StudentGrade>().AddAsync(grade);
                }
            }

            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "Grades saved/updated successfully." });
        }
    }
}
