namespace Base.API.DTOs
{
    internal class TeacherSubjectLessonAttachmentDTO
    {
        public string Id { get; set; }
        public string TeacherSubjectLessonId { get; set; }
        public string Attachment { get; set; }
        public string AttachmentURL { get; set; }
        public string AttachmentTitle { get; set; }
        public string AttachmentDescription { get; set; }
    }
}