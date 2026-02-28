using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels
{
    public class Attendance : BaseEntity
    {
        public string StudentId { get; set; }
        public string ScheduleId { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        public string? Notes { get; set; }

        // Navigation properties
        public virtual Student Student { get; set; }
        public virtual Schedule Schedule { get; set; }
    }
}
