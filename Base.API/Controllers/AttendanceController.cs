using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            this.attendanceService = attendanceService;
        }

        ///////////////// for attendace end point///////////////////////////////////////

        [HttpPost("attendance/batch")]
        public async Task<IActionResult> SaveOrUpdateAttendanceBatch([FromBody] List<AttendanceDTO> attendanceDtos)
        {
            if (attendanceDtos == null || !attendanceDtos.Any())
                return BadRequest("No attendance records provided.");

            await attendanceService.SaveOrUpdateAttendanceBatchAsync(attendanceDtos);

            return Ok(new { Message = "Attendance records saved/updated successfully." });
        }
    }
}
