using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class StudentStageConfig : BaseEntityConfigurations<StudentStage>
    {
        public override void Configure(EntityTypeBuilder<StudentStage> builder) // Added override
        {
            base.Configure(builder);
            builder.HasOne(x => x.Student)
                   .WithMany(x => x.StudentStages)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.EducationalStage)
                   .WithMany(x => x.StudentStages)
                   .HasForeignKey(x => x.EducationalStageId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Classroom)
                   .WithMany(x => x.StudentStages)
                   .HasForeignKey(x => x.ClassroomId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}