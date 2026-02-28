using Base.DAL.Config.BaseConfig;
using Base.DAL.Models.SystemModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class StudentGradeConfig : BaseEntityConfigurations<StudentGrade>
{
    public override void Configure(EntityTypeBuilder<StudentGrade> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.GradeValue)
               .HasColumnType("decimal(5,2)");

        builder.Property(x => x.GradeType)
               .HasMaxLength(50);

        builder.HasOne(x => x.Student)
               .WithMany()
               .HasForeignKey(x => x.StudentId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Subject)
               .WithMany()
               .HasForeignKey(x => x.SubjectId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Teacher)
               .WithMany()
               .HasForeignKey(x => x.TeacherId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}
