using Base.DAL.Config.BaseConfig;
using Base.DAL.Models.SystemModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Base.DAL.Config.SystemConfig
{
    public class SchoolConfiguration : BaseEntityConfigurations<School>
    {
        public override void Configure(EntityTypeBuilder<School> builder)
        {
            base.Configure(builder);

            builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Email).HasMaxLength(100);
            builder.Property(c => c.Status).HasMaxLength(50).HasDefaultValue("pending");

            // The relationship is already configured in SchoolAdminProfileConfigurations.cs
            // Remove the conflicting lines below to avoid errors:
            /* builder.HasMany(c => c.SchoolAdmin)
                   .WithOne(a => a.School)
                   .HasForeignKey(a => a.SchoolId)
                   .OnDelete(DeleteBehavior.SetNull);
            */
        }
    }
}