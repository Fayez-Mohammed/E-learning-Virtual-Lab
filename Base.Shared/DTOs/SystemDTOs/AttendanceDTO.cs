 
namespace Base.API.DTOs 
{public class AttendanceDTO
    {
        public string StudentId { get; set; }
        public string ScheduleId { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        public string? Notes { get; set; }
    }
}
