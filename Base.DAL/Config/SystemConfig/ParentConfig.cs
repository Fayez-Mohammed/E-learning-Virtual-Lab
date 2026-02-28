using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class ParentConfig : BaseEntityConfigurations<Parent>
    {
        public override void Configure(EntityTypeBuilder<Parent> builder)
        {
            base.Configure(builder);

         

            builder.HasOne(x => x.Student)
                   .WithOne(s => s.Parent)
                   .HasForeignKey<Parent>(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}