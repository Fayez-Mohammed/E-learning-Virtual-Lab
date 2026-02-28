using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class TeacherSubjectLessonAttachmentConfig : BaseEntityConfigurations<TeacherSubjectLessonAttachment>
    {
        public override void Configure(EntityTypeBuilder<TeacherSubjectLessonAttachment> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.Lesson)
                   .WithMany(x => x.Attachments)
                   .HasForeignKey(x => x.TeacherSubjectLessonId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}