using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/SchoolAdmin")]
    [ApiController]
    [Authorize(Roles = "SchoolAdmin")]
    public class ScheduleAdminController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public ScheduleAdminController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        ///////////// Schedule/////////////////////////////
        ///
        [HttpPost("schedule")]
        public async Task<IActionResult> CreateSchedule([FromBody] ScheduleWithOutIdListDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid schedule data.");

            var schedules = dto.Schedules.Select(s => new Schedule
            {
                Day = s.Day,
                SessionNumber = s.SessionNumber,
                SubjectId = s.SubjectId,
                TeacherId = s.TeacherId,
                ClassroomId = s.ClassroomId
            });

            var repo = unitOfWork.Repository<Schedule>();
            await repo.AddRangeAsync(schedules);
            await unitOfWork.CompleteAsync();

            return Ok(new { Message = "Schedules created successfully" });
        }

        //        ClassroomId = dto.ClassroomId
        //    };

        //    var repo = unitOfWork.Repository<Schedule>();
        //    await repo.AddAsync(schedule);
        //    await unitOfWork.CompleteAsync();

        //    return Ok(new { Message = "Schedule created successfully", ScheduleId = schedule.Id });
        //}

        [HttpPut("schedule")]
        public async Task<IActionResult> UpdateSchedule( [FromBody] ScheduleDTO dto)
        {
            var repo = unitOfWork.Repository<Schedule>();
            var existing = await repo.GetByIdAsync(dto.Id);
            if (existing == null)
                return NotFound("Schedule entry not found.");

            existing.Day = dto.Day;
            existing.SessionNumber = dto.SessionNumber;
            existing.SubjectId = dto.SubjectId;
            existing.TeacherId = dto.TeacherId;
            existing.ClassroomId = dto.ClassroomId;

            await repo.UpdateAsync(existing);
            await unitOfWork.CompleteAsync();

            return Ok(new { Message = "Schedule updated successfully" });
        }


        [HttpDelete("schedule")]
        public async Task<IActionResult> DeleteSchedule([FromQuery]string scheduleId)
        {
            var repo = unitOfWork.Repository<Schedule>();
            var existing = await repo.GetByIdAsync(scheduleId);
            if (existing == null)
                return NotFound("Schedule entry not found.");

            await repo.DeleteAsync(existing);
            await unitOfWork.CompleteAsync();

            return Ok(new { Message = "Schedule deleted successfully" });
        }


        [HttpGet("schedule")]
        public async Task<IActionResult> GetAllSchedules()
        {
            var repo = unitOfWork.Repository<Schedule>();
            var schedules = await repo.ListAllAsync();

            var scheduleDTOs = schedules.Select(s => new ScheduleDTO
            {
                Id = s.Id,
                Day = s.Day,
                SessionNumber = s.SessionNumber,
                SubjectId = s.SubjectId,
                TeacherId = s.TeacherId,
                ClassroomId = s.ClassroomId
            }).ToList();

            return Ok(scheduleDTOs);
        }
    }
}
