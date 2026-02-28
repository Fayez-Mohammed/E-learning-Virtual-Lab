using Base.DAL.Models.SystemModels;
using Base.Shared.DTOs;
using Base.Shared.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.DAL.Models.BaseModels
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        //public string UserType { get; set; }
        public UserTypes Type { get; set; }
        public bool IsActive { get; set; } = true;
        public string? ImagePath { get; set; }
        public virtual UserProfile? Profile { get; set; }
        public virtual SystemAdminProfile? SystemAdminProfile { get; set; }
        public virtual SchoolAdminProfile? SchoolAdminProfile { get; set; }
    
        public virtual Teacher? Teacher { get; set; }
        public virtual Student? Student { get; set; }
        public virtual Parent? Parent { get; set; }
    }
}
