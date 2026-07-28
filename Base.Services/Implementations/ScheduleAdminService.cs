using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;

namespace Base.API.Services
{
    public class ScheduleAdminService : IScheduleAdminService
    {
        private readonly IUnitOfWork unitOfWork;

        public ScheduleAdminService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task CreateScheduleAsync(ScheduleWithOutIdListDTO dto)
        {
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
        }

        public async Task UpdateScheduleAsync(ScheduleDTO dto)
        {
            var repo = unitOfWork.Repository<Schedule>();
            var existing = await repo.GetByIdAsync(dto.Id);
            if (existing == null)
                throw new NotFoundException("Schedule entry not found");

            existing.Day = dto.Day;
            existing.SessionNumber = dto.SessionNumber;
            existing.SubjectId = dto.SubjectId;
            existing.TeacherId = dto.TeacherId;
            existing.ClassroomId = dto.ClassroomId;

            await repo.UpdateAsync(existing);
            await unitOfWork.CompleteAsync();
        }

        public async Task DeleteScheduleAsync(string scheduleId)
        {
            var repo = unitOfWork.Repository<Schedule>();
            var existing = await repo.GetByIdAsync(scheduleId);
            if (existing == null)
                throw new NotFoundException("Schedule entry not found");

            await repo.DeleteAsync(existing);
            await unitOfWork.CompleteAsync();
        }

        public async Task<List<ScheduleDTO>> GetAllSchedulesAsync()
        {
            var repo = unitOfWork.Repository<Schedule>();
            var schedules = await repo.ListAllAsync();

            return schedules.Select(s => new ScheduleDTO
            {
                Id = s.Id,
                Day = s.Day,
                SessionNumber = s.SessionNumber,
                SubjectId = s.SubjectId,
                TeacherId = s.TeacherId,
                ClassroomId = s.ClassroomId
            }).ToList();
        }
    }
}
