using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels

{
    public class Subject : BaseEntity
{
    public Subject()
    {
        TeacherSubjects = new HashSet<TeacherSubject>();
        Schedules = new HashSet<Schedule>();
        StudentGrades = new HashSet<StudentGrade>();
        }


    public string Name { get; set; }
    public string Description { get; set; }
    public string EducationalStageId { get; set; }


        public virtual EducationalStage EducationalStage { get; set; }
        public virtual ICollection<TeacherSubject> TeacherSubjects { get; set; }
        public virtual ICollection<Schedule> Schedules { get; set; }
     
        public virtual ICollection<StudentGrade> StudentGrades { get; set; }
    }
}
