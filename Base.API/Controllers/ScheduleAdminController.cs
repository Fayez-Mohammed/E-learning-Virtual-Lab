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
    public class ScheduleAdminController : ControllerBase
    {
        private readonly IScheduleAdminService scheduleAdminService;

        public ScheduleAdminController(IScheduleAdminService scheduleAdminService)
        {
            this.scheduleAdminService = scheduleAdminService;
        }

        [HttpPost("schedule")]
        public async Task<IActionResult> CreateSchedule([FromBody] ScheduleWithOutIdListDTO dto)
        {
            if (dto == null || dto.Schedules == null || !dto.Schedules.Any())
                return BadRequest("Invalid schedule data.");

            await scheduleAdminService.CreateScheduleAsync(dto);

            return Ok(new { Message = "Schedules created successfully" });
        }

        [HttpPut("schedule")]
        public async Task<IActionResult> UpdateSchedule([FromBody] ScheduleDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await scheduleAdminService.UpdateScheduleAsync(dto);

            return Ok(new { Message = "Schedule updated successfully" });
        }

        [HttpDelete("schedule")]
        public async Task<IActionResult> DeleteSchedule([FromQuery] string scheduleId)
        {
            if (string.IsNullOrWhiteSpace(scheduleId))
                return BadRequest("Schedule id is required");

            await scheduleAdminService.DeleteScheduleAsync(scheduleId);

            return Ok(new { Message = "Schedule deleted successfully" });
        }

        [HttpGet("schedule")]
        public async Task<IActionResult> GetAllSchedules()
        {
            var scheduleDTOs = await scheduleAdminService.GetAllSchedulesAsync();
            return Ok(scheduleDTOs);
        }
    }
}
