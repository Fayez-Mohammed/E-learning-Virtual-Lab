using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IUnitOfWork unitOfWork;

        public AttendanceService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task SaveOrUpdateAttendanceBatchAsync(List<AttendanceDTO> attendanceDtos)
        {
            // NOTE: this loops one DB round-trip per record (N+1 pattern).
            // Kept as-is to match original behavior; worth batching into a single
            // query (e.g. fetch all matching records up front) if this list can get large.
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
        }
    }
}
