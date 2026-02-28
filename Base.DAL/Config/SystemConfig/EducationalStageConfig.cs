using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class EducationalStageConfig : BaseEntityConfigurations<EducationalStage>
    {
        public void Configure(EntityTypeBuilder<EducationalStage> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name).HasMaxLength(100);

            builder.HasOne(x => x.School)
                   .WithMany(x => x.EducationalStages)
                   .HasForeignKey(x => x.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}