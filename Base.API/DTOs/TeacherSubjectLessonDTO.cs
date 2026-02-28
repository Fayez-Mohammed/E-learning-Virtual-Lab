namespace Base.API.DTOs
{
    public class TeachersSubjectsDTO
    {
        public string? TeacherSubjectId { get; set; }
        public string? SubjectId { get; set; }  
        public string? TeacherId { get; set; }
        public string? UserId { get; set; }
        public string? SubjectName { get; set; }
        public string? TeacherName { get; set; }
        public string? TeacherEmail { get; set; }



        //  public List<TeacherSubjectLessonDTO>? Lessons { get; set; }
    }
    public class TeacherSubjectLessonDTO
    {

        public string? LessonTitle { get; set; }
        public string? LessonDescription { get; set; }
        public int Sort { get; set; }
        public string? TeacherSubjectId { get; set; }
    }
    public class TeacherSubjectLessonRequestDTO
    {
        public string? Id { get; set; }
        public string? LessonTitle { get; set; }
        public string? LessonDescription { get; set; }
        public int Sort { get; set; }
        public string? TeacherSubjectId { get; set; }
    }
    public class TeacherSubjectLessonRequestWithtslIdDTO
    {
        public string? Id { get; set; }
        public string? LessonTitle { get; set; }
        public string? LessonDescription { get; set; }
        public int Sort { get; set; }
        public string? TeacherSubjectId { get; set; }
        public string? TeacherSubjectLessonId { get; set; }
    }
}
