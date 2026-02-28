using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels

{
    public class Schedule : BaseEntity
{
        public Schedule()
        {
            Attendances = new HashSet<Attendance>();
        }
        public int SessionNumber { get; set; }
    public int Day { get; set; }
    public string SubjectId { get; set; }
    public string TeacherId { get; set; }
    public string ClassroomId { get; set; }


        public virtual Subject Subject { get; set; }
        public virtual Teacher Teacher { get; set; }
        public virtual Classroom Classroom { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }
    }
}
