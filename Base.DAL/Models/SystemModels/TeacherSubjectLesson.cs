using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels

{
    public class TeacherSubjectLesson : BaseEntity
{
    public TeacherSubjectLesson()
    {
        Attachments = new HashSet<TeacherSubjectLessonAttachment>();
    }


    public string LessonTitle { get; set; }
    public string LessonDescription { get; set; }
    public int Sort { get; set; }
    public string TeacherSubjectId { get; set; }


        public virtual TeacherSubject TeacherSubject { get; set; }
        public virtual ICollection<TeacherSubjectLessonAttachment> Attachments { get; set; }
}}