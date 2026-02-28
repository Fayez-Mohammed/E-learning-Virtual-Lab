using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class TeacherSubjectLessonConfig : BaseEntityConfigurations<TeacherSubjectLesson>
    {
        public override void Configure(EntityTypeBuilder<TeacherSubjectLesson> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.TeacherSubject)
                   .WithMany(x => x.Lessons)
                   .HasForeignKey(x => x.TeacherSubjectId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}