using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels
{
    public class Classroom : BaseEntity
{
    public Classroom()
    {
        StudentStages = new HashSet<StudentStage>();
        Schedules = new HashSet<Schedule>();
    }


    public string Name { get; set; }
    public int Capacity { get; set; }
    public string SchoolId { get; set; }
    public string EducationalStageId { get; set; }


        public virtual School School { get; set; }
        public virtual EducationalStage EducationalStage { get; set; }
        public virtual ICollection<StudentStage> StudentStages { get; set; }
        public virtual ICollection<Schedule> Schedules { get; set; }
}}