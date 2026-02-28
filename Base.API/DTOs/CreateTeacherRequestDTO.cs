using Base.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace Base.API.DTOs
{
    public class CreateTeacherRequestDTO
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
}
