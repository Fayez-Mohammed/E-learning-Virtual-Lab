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
    public class ScheduleController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public ScheduleController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Retrieves the current teacher's personal schedule.
        /// </summary>
        /// <returns>A list of ScheduleDTO representing the teacher's schedule.</returns>
        [HttpGet("my-schedule")]
        public async Task<IActionResult> GetMySchedule()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found");

            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                return NotFound("Teacher profile not found");

            var scheduleSpec = new BaseSpecification<Schedule>(s => s.TeacherId == teacher.Id);
            var schedules = await unitOfWork.Repository<Schedule>().ListAsync(scheduleSpec);

            var scheduleDtos = schedules.Select(s => new ScheduleDTO
            {
                Id = s.Id,
                Day = s.Day,
                SessionNumber = s.SessionNumber,
                SubjectId = s.SubjectId,
                TeacherId = s.TeacherId,
                ClassroomId = s.ClassroomId
            }).ToList();

            return Ok(scheduleDtos);
        }
    }
}
