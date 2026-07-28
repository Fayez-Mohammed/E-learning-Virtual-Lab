namespace Base.API.DTOs
{
    public class SubjectDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string EducationalStageId { get; set; }

    }
    public class SubjectRequestDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string TeacherSubjectId { get; set; }
        public string EducationalStageId { get; set; }

    }
}
