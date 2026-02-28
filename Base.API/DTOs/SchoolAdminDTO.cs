using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.API.DTOs
{
    public class SchoolAdminDTO
    {

        public string? SchoolAdminId { get; set; }
        public string? UserId { get; set; }
        public string? SchoolId { get; set; }
        public string? SchoolName { get; set; }

    }
}
