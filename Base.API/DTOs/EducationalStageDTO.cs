using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;

namespace Base.API.DTOs
{
    public class EducationalStageDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string SchoolId { get; set; }
        [Required]
        public int NumberOfSessionsPerDay { get; set; }
    }
    public class EducationalStageForUpdateDTO
    {
        [Required]
        public string Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string SchoolId { get; set; }
        [Required]
        public int NumberOfSessionsPerDay { get; set; }
    }

}