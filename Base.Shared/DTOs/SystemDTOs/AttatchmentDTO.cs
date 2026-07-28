using System.ComponentModel.DataAnnotations;

namespace Base.API.DTOs
{
    public class AttatchmentDTO
    {
        public string TeacherSubjectLessonId { get; set; }
        public string? Attachment { get; set; }
        [DataType(DataType.Url)]
        public string? AttachmentURL { get; set; }
        public string? AttachmentTitle { get; set; }
        public string? AttachmentDescription { get; set; }
    }
    public class AttatchmentWithIdDTO
    {
        public required string Id { get; set; }

        [DataType(DataType.Url)]
        public string? AttachmentURL { get; set; }
        public string? AttachmentTitle { get; set; }
        public string? AttachmentDescription { get; set; }
    }
    public class AttatchmentWithId2DTO
    {
        public required string Id { get; set; }

        [DataType(DataType.Url)]
        public string? AttachmentURL { get; set; }
        public string? TeacherSubjectLessonId { get;set; }
        public string? AttachmentTitle { get; set; }
        public string? AttachmentDescription { get; set; }
    }
}
