using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class TeacherConfig : BaseEntityConfigurations<Teacher>
    {
        public override void Configure(EntityTypeBuilder<Teacher> builder)
        {
            base.Configure(builder); // Sets up IDs and Audit dates

     

            // Link to School (CRITICAL: RESTRICT)
            // Prevents "Multiple Cascade Paths" error in SQL Server
            builder.HasOne(x => x.School)
                   .WithMany(x => x.Teachers)
                   .HasForeignKey(x => x.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}