using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels
{
    public class EducationalStage : BaseEntity
{
    public EducationalStage()
    {
        Subjects = new HashSet<Subject>();
        Classrooms = new HashSet<Classroom>();
        StudentStages = new HashSet<StudentStage>();
    }


    public string Name { get; set; }
    public string SchoolId { get; set; }
    public int NumberOfSessionsPerDay { get; set; }


        public virtual School School { get; set; }
        public virtual ICollection<Subject> Subjects { get; set; }
        public virtual ICollection<Classroom> Classrooms { get; set; }
        public virtual ICollection<StudentStage> StudentStages { get; set; }
}}