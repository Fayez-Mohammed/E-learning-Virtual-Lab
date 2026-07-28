using Base.API.DTOs;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IScheduleAdminService
    {
        Task CreateScheduleAsync(ScheduleWithOutIdListDTO dto);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the schedule entry does not exist.
        /// </exception>
        Task UpdateScheduleAsync(ScheduleDTO dto);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the schedule entry does not exist.
        /// </exception>
        Task DeleteScheduleAsync(string scheduleId);

        Task<List<ScheduleDTO>> GetAllSchedulesAsync();
    }
}
