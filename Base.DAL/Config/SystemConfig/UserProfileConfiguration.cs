using Base.DAL.Config.BaseConfig;
using Base.DAL.Models.SystemModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Base.DAL.Config.SystemConfig
{
    public class UserProfileConfigurations : BaseEntityConfigurations<UserProfile>
    {
        public override void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            base.Configure(builder);

            //// Explicitly map the User relationship
            //builder.HasOne(p => p.User)
            //       .WithOne() // One User has One UserProfile
            //       .HasForeignKey<UserProfile>(p => p.UserId)
            //       .OnDelete(DeleteBehavior.Cascade); // If User is deleted, Profile is deleted
        }
    }
}