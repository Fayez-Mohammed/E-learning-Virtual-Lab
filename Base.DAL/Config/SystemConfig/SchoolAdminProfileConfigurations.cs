using Base.DAL.Config.BaseConfig;
using Base.DAL.Models.SystemModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Base.DAL.Config.SystemConfig
{
    public class SchoolAdminProfileConfigurations : BaseEntityConfigurations<SchoolAdminProfile>
    {
        public override void Configure(EntityTypeBuilder<SchoolAdminProfile> builder)
        {
            base.Configure(builder);

        

            // 2. Fix the SchoolId1 Duplicate Column Issue
            // Explicitly map the relationship to the existing SchoolId property
            builder.HasOne(x => x.School)
                   .WithMany(s => s.SchoolAdminProfiles) // Ensure 'School' entity has 'public virtual ICollection<SchoolAdminProfile> SchoolAdmins { get; set; }'
                   .HasForeignKey(x => x.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade); // Deleting a School deletes its admins
        }
    }
}