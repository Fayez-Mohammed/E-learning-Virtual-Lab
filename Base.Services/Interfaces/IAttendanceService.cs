using Base.API.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task SaveOrUpdateAttendanceBatchAsync(List<AttendanceDTO> attendanceDtos);
    }
}
