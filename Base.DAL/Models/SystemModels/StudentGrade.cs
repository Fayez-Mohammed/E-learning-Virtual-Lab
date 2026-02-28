using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels
{
    public class StudentGrade : BaseEntity
    {
        public string StudentId { get; set; }
        public string SubjectId { get; set; }
        public string? TeacherId { get; set; }
        public decimal GradeValue { get; set; }
        public string? GradeType { get; set; } // project ,exam or final  
        public DateTime DateRecorded { get; set; }

        // Navigation properties
        public virtual Student Student { get; set; }
        public virtual Subject Subject { get; set; }
        public virtual Teacher? Teacher { get; set; }
    }
}
