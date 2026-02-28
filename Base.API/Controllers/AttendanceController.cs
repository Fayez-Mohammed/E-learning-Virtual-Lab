using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryProject.Specifications;

namespace Base.API.Controllers
{
    [Route("api/Teachers")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class AttendanceController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public AttendanceController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        ///////////////// for attendace end point///////////////////////////////////////

        [HttpPost("attendance/batch")]
        public async Task<IActionResult> SaveOrUpdateAttendanceBatch([FromBody] List<AttendanceDTO> attendanceDtos)
        {
            if (attendanceDtos == null || !attendanceDtos.Any())
                return BadRequest("No attendance records provided.");

            foreach (var dto in attendanceDtos)
            {
                var spec = new BaseSpecification<Attendance>(a =>
                    a.StudentId == dto.StudentId &&
                    a.ScheduleId == dto.ScheduleId &&
                    a.Date.Date == dto.Date.Date);

                var existing = await unitOfWork.Repository<Attendance>().GetEntityWithSpecAsync(spec);

                if (existing != null)
                {
                    existing.IsPresent = dto.IsPresent;
                    existing.Notes = dto.Notes;
                    await unitOfWork.Repository<Attendance>().UpdateAsync(existing);
                }
                else
                {
                    var attendance = new Attendance
                    {
                        StudentId = dto.StudentId,
                        ScheduleId = dto.ScheduleId,
                        Date = dto.Date,
                        IsPresent = dto.IsPresent,
                        Notes = dto.Notes
                    };
                    await unitOfWork.Repository<Attendance>().AddAsync(attendance);
                }
            }

            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "Attendance records saved/updated successfully." });
        }
    }
}
