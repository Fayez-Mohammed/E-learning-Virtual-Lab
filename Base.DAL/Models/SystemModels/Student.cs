using Base.DAL.Models.BaseModels;

namespace Base.DAL.Models.SystemModels
{
    public class Student : BaseEntity
    {
        public Student()
        {
            StudentStages = new HashSet<StudentStage>();
            StudentGrades = new HashSet<StudentGrade>();
            Attendances = new HashSet<Attendance>();
        }

        public string UserId { get; set; }
        public string SchoolId { get; set; }

        public virtual ApplicationUser? User { get; set; }
        public virtual School School { get; set; }
        public virtual Parent Parent { get; set; }

        public virtual ICollection<StudentStage> StudentStages { get; set; }

        public virtual ICollection<StudentGrade> StudentGrades { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }

    }
}
