using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class ClassroomConfig : BaseEntityConfigurations<Classroom>
    {
        public override void Configure(EntityTypeBuilder<Classroom> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name).HasMaxLength(100);

            builder.HasOne(x => x.School)
                   .WithMany(x => x.Classrooms)
                   .HasForeignKey(x => x.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.EducationalStage)
                   .WithMany(x => x.Classrooms)
                   .HasForeignKey(x => x.EducationalStageId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}