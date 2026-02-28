using Base.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace Base.API.DTOs
{
    public class StudentDto
    {
        public string Id { get; set; }       // The Student Profile ID (PK of Student table)
        public string UserId { get; set; }   // The Identity User ID
        public string FullName { get; set; } // From AspNetUsers
        public string? Email { get; set; }   // From AspNetUsers
        public string Status { get; set; }   // E.g., "Enrolled", "Graduated"
        public int EnrollmentYear { get; set; }
    }
    public class CreateStudentRequestDTO
    {
        
            [Required]
            public required string FullName { get; set; } = string.Empty;
       //     [Required]
            //public required string SchoolId { get; set; } = string.Empty;
            [Required]
            
        public required string Email { get; set; } = string.Empty;
            [Required]
            public required string Password { get; set; } = string.Empty;
            public UserTypes UserType { get; set; } = UserTypes.SystemAdmin; // default
            public string? PhoneNumber { get; set; }
        
    }
    public class CreateParentRequestDTO
    {
        
            [Required]
            public required string FullName { get; set; } = string.Empty;
       //     [Required]
            //public required string SchoolId { get; set; } = string.Empty;
            [Required]
            
        public required string Email { get; set; } = string.Empty;
            [Required]
            public required string Password { get; set; } = string.Empty;
            public UserTypes UserType { get; set; } = UserTypes.SystemAdmin; // default
           public string StudentId { get; set; } = string.Empty;
           public string? PhoneNumber { get; set; }
        
    }
}
