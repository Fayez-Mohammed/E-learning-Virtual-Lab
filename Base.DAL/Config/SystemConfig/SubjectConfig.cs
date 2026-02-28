using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class SubjectConfig : BaseEntityConfigurations<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.Name).IsRequired();

            builder.HasOne(x => x.EducationalStage)
                   .WithMany(x => x.Subjects)
                   .HasForeignKey(x => x.EducationalStageId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}