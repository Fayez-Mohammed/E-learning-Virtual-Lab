using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Shared.DTOs;
using Base.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Base.DAL.Config.BaseConfig
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            // 1. Primary Key
            builder.HasKey(u => u.Id);

            // 2. Properties
            builder.Property(u => u.FullName)
                    .IsRequired()
                    .HasMaxLength(150);

            // Convert Enum to String for database readability
            builder.Property(u => u.Type)
                    .HasConversion(
                        v => v.ToString(),
                        v => (UserTypes)Enum.Parse(typeof(UserTypes), v)
                    );

            // 3. Relationships (1-to-1)
            // These configurations ensure the Foreign Key is placed in the *Profile* tables,
            // NOT in the AspNetUsers table.

            // User -> UserProfile
            builder.HasOne(u => u.Profile)
                    .WithOne(p => p.User)
                    .HasForeignKey<UserProfile>(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

            // User -> SystemAdminProfile
            builder.HasOne(u => u.SystemAdminProfile)
                    .WithOne(p => p.User)
                    .HasForeignKey<SystemAdminProfile>(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

            // User -> SchoolAdminProfile
            builder.HasOne(u => u.SchoolAdminProfile)
                    .WithOne(p => p.User)
                    .HasForeignKey<SchoolAdminProfile>(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

            // User -> Teacher
            builder.HasOne(u => u.Teacher)
                    .WithOne(t => t.User)
                    .HasForeignKey<Teacher>(t => t.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

            // User -> Student
            builder.HasOne(u => u.Student)
                    .WithOne(s => s.User)
                    .HasForeignKey<Student>(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

            // User -> Parent
            builder.HasOne(u => u.Parent)
                    .WithOne(p => p.User)
                    .HasForeignKey<Parent>(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

//using Base.DAL.Models.BaseModels;
//using Base.DAL.Models.SystemModels;
//using Base.Shared.DTOs;
//using Base.Shared.Enums;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using System;

//namespace Base.DAL.Config.BaseConfig
//{
//    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
//    {
//        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
//        {
//            // 1. Primary Key
//            builder.HasKey(u => u.Id);

//            // 2. Properties
//            builder.Property(u => u.FullName)
//                   .IsRequired()
//                   .HasMaxLength(150);

//            // Convert Enum to String for database readability
//            builder.Property(u => u.Type)
//                   .HasConversion(
//                       v => v.ToString(),
//                       v => (UserTypes)Enum.Parse(typeof(UserTypes), v)
//                   );

//            // 3. Relationships (1-to-1)
//            // These configurations ensure the Foreign Key is placed in the *Profile* tables,
//            // NOT in the AspNetUsers table.

//            // User -> UserProfile
//            builder.HasOne(u => u.Profile)
//                   .WithOne(p => p.User)
//                   .HasForeignKey<UserProfile>(p => p.UserId)
//                   .OnDelete(DeleteBehavior.Cascade);

//            // User -> SystemAdminProfile
//            builder.HasOne(u => u.SystemAdminProfile)
//                   .WithOne(p => p.User)
//                   .HasForeignKey<SystemAdminProfile>(p => p.UserId)
//                   .OnDelete(DeleteBehavior.Cascade);

//            // User -> SchoolAdminProfile
//            builder.HasOne(u => u.SchoolAdminProfile)
//                   .WithOne(p => p.User)
//                   .HasForeignKey<SchoolAdminProfile>(p => p.UserId)
//                   .OnDelete(DeleteBehavior.Cascade);




//        }
//    }
//}

//using Base.DAL.Models.BaseModels;
//using Base.DAL.Models.SystemModels;
//using Base.Shared.DTOs;
//using Base.Shared.Enums;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection.Emit;
//using System.Text;
//using System.Threading.Tasks;

//namespace Base.DAL.Config.BaseConfig
//{
//    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
//    {
//        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
//        {
//            builder.HasKey(u => u.Id);
//            builder.Property(u => u.FullName).IsRequired().HasMaxLength(150);
//            //builder.Property(u => u.UserType).IsRequired().HasMaxLength(50);

//            builder.Property(u => u.Type).HasConversion(v => v.ToString(),
//            v => (UserTypes)Enum.Parse(typeof(UserTypes), v));

//            builder.HasOne(u => u.Profile)
//                   .WithOne(p => p.User)
//                   .HasForeignKey<UserProfile>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);

//            builder.HasOne(u => u.SystemAdminProfile)
//                   .WithOne(p => p.User)
//                   .HasForeignKey<SystemAdminProfile>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);

//            builder.HasOne(u => u.SchoolAdminProfile)
//                   .WithOne(p => p.User)
//                   .HasForeignKey<SchoolAdminProfile>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);

//        }
//    }
//}
