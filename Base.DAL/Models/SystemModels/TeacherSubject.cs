using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels

{
    public class TeacherSubject : BaseEntity
{
    public TeacherSubject()
    {
        Lessons = new HashSet<TeacherSubjectLesson>();
    }


    public string TeacherId { get; set; }
    public string SubjectId { get; set; }


        public virtual Teacher Teacher { get; set; }
        public virtual Subject Subject { get; set; }
        public virtual ICollection<TeacherSubjectLesson> Lessons { get; set; }
}}