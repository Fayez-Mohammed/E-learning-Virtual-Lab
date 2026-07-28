using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IUnitOfWork unitOfWork;

        public ScheduleService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<ScheduleDTO>> GetMyScheduleAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedException("User not found");

            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                throw new NotFoundException("Teacher profile not found");

            var scheduleSpec = new BaseSpecification<Schedule>(s => s.TeacherId == teacher.Id);
            var schedules = await unitOfWork.Repository<Schedule>().ListAsync(scheduleSpec);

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
