using Base.DAL.Config.BaseConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Base.DAL.Models.SystemModels;

namespace Base.DAL.Config.SystemConfig
{
    public class StudentConfig : BaseEntityConfigurations<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            base.Configure(builder);
         

            builder.HasOne(x => x.School)
                   .WithMany(x => x.Students)
                   .HasForeignKey(x => x.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}