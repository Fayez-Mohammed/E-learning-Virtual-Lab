using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels

{
    public class StudentStage : BaseEntity
{
    public int Year { get; set; }
    public string StudentId { get; set; }
    public string EducationalStageId { get; set; }
    public string ClassroomId { get; set; }
    public string Status { get; set; }


        public virtual Student Student { get; set; }
        public virtual EducationalStage EducationalStage { get; set; }
        public virtual Classroom Classroom { get; set; }
}}