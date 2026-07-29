namespace Base.API.DTOs
{
    /// <summary>
    /// The authenticated teacher's profile, as returned by GET api/Teachers/profile.
    /// </summary>
    public class TeacherProfileDTO
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string SchoolId { get; set; }
    }
}
