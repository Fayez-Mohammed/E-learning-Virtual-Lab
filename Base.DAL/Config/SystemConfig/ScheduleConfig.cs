using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class ScheduleConfig : BaseEntityConfigurations<Schedule>
    {
        public override void Configure(EntityTypeBuilder<Schedule> builder)
        {
            base.Configure(builder);

            // Relationship 1: Schedule -> Subject (Safe to Cascade)
            builder.HasOne(x => x.Subject)
                   .WithMany(x => x.Schedules)
                   .HasForeignKey(x => x.SubjectId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship 2: Schedule -> Teacher (MUST BE RESTRICT)
            // Prevents cycle: School -> Teacher -> Schedule vs School -> Classroom -> Schedule
            builder.HasOne(x => x.Teacher)
                   .WithMany(x => x.Schedules)
                   .HasForeignKey(x => x.TeacherId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship 3: Schedule -> Classroom (MUST BE RESTRICT)
            builder.HasOne(x => x.Classroom)
                   .WithMany(x => x.Schedules)
                   .HasForeignKey(x => x.ClassroomId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}