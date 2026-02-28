using Base.DAL.Models.BaseModels;

namespace Base.DAL.Models.SystemModels
{
    public class School : BaseEntity
    {
        public School()
        {
            Teachers = new HashSet<Teacher>();
            Students = new HashSet<Student>();
            SchoolAdminProfiles = new HashSet<SchoolAdminProfile>();
            EducationalStages = new HashSet<EducationalStage>();
            Classrooms = new HashSet<Classroom>();
        }

        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AddressCountry { get; set; }
        public string? AddressGovernRate { get; set; }
        public string? AddressCity { get; set; }
        public string? AddressLocation { get; set; }
        public string? Phone { get; set; }
        public string Status { get; set; } = "pending";
        public string? LogoPath { get; set; }

       
        public virtual ICollection<SchoolAdminProfile> SchoolAdminProfiles { get; set; }

        public virtual ICollection<Teacher> Teachers { get; set; }
        public virtual ICollection<Student> Students { get; set; }
        public virtual ICollection<EducationalStage> EducationalStages { get; set; }
        public virtual ICollection<Classroom> Classrooms { get; set; }
    }
}