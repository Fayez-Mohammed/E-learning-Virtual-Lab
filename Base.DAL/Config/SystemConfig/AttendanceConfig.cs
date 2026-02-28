using Base.DAL.Config.BaseConfig;
using Base.DAL.Models.SystemModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AttendanceConfig : BaseEntityConfigurations<Attendance>
{
    public override void Configure(EntityTypeBuilder<Attendance> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Notes).HasMaxLength(500);

        builder.HasOne(x => x.Student)
               .WithMany(s => s.Attendances)
               .HasForeignKey(x => x.StudentId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Schedule)
               .WithMany(s => s.Attendances)
               .HasForeignKey(x => x.ScheduleId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}
