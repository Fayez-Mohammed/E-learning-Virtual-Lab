namespace Base.API.DTOs
{
    /// <summary>
    /// Represents a single lesson (with its attachments) belonging to one of the child's subjects,
    /// as returned by GET api/v1/parent/my-child/lessons.
    /// </summary>
    public class ChildLessonDTO
    {
        public string Subject { get; set; }
        public string LessonTitle { get; set; }
        public string Description { get; set; }
        public List<ChildLessonAttachmentDTO> Attachments { get; set; } = new();
    }

    /// <summary>
    /// A single attachment nested under a <see cref="ChildLessonDTO"/>.
    /// </summary>
    public class ChildLessonAttachmentDTO
    {
        public string AttachmentTitle { get; set; }
        public string AttachmentDescription { get; set; }
        public string AttachmentURL { get; set; }
    }

    /// <summary>
    /// The authenticated parent's profile, as returned by GET api/v1/parent/profile.
    /// </summary>
    public class ParentProfileDTO
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string LinkedStudentId { get; set; }
    }

    /// <summary>
    /// Request body for PUT api/v1/parent/profile.
    /// </summary>
    public class UpdateProfileDto
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
    }
}
