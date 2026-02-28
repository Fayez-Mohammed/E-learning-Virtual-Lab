using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels

{
    public class Teacher : BaseEntity
{
    public Teacher()
    {
        TeacherSubjects = new HashSet<TeacherSubject>();
        Schedules = new HashSet<Schedule>();
        StudentGrades = new HashSet<StudentGrade>();
        }


    public string UserId { get; set; }
    public string SchoolId { get; set; }


        public virtual ApplicationUser? User { get; set; }
        public virtual School School { get; set; }
        public virtual ICollection<TeacherSubject> TeacherSubjects { get; set; }
        public virtual ICollection<Schedule> Schedules { get; set; }
        public virtual ICollection<StudentGrade> StudentGrades { get; set; }
    }
}
