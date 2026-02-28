using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class TeacherSubjectConfig : BaseEntityConfigurations<TeacherSubject>
    {
        public override void Configure(EntityTypeBuilder<TeacherSubject> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.Teacher)
                   .WithMany(x => x.TeacherSubjects)
                   .HasForeignKey(x => x.TeacherId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Subject)
                   .WithMany(x => x.TeacherSubjects)
                   .HasForeignKey(x => x.SubjectId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}