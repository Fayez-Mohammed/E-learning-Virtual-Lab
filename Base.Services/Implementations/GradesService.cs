using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.Responses.Exceptions;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class GradesService : IGradesService
    {
        private readonly IUnitOfWork unitOfWork;

        public GradesService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task SaveOrUpdateGradesBatchAsync(string? userId, List<StudentGradeDTO> gradeDtos)
        {
            var teacherId = await GetCurrentTeacherProfileIdAsync(userId);

            foreach (var dto in gradeDtos)
            {
                var spec = new BaseSpecification<StudentGrade>(g =>
                    g.StudentId == dto.StudentId &&
                    g.SubjectId == dto.SubjectId &&
                    g.TeacherId == teacherId);

                var existing = await unitOfWork.Repository<StudentGrade>().GetEntityWithSpecAsync(spec);

                if (existing != null)
                {
                    existing.GradeValue = dto.GradeValue;
                    existing.GradeType = dto.GradeType;
                    existing.DateRecorded = DateTime.UtcNow;
                    await unitOfWork.Repository<StudentGrade>().UpdateAsync(existing);
                }
                else
                {
                    var grade = new StudentGrade
                    {
                        StudentId = dto.StudentId,
                        SubjectId = dto.SubjectId,
                        TeacherId = teacherId,
                        GradeValue = dto.GradeValue,
                        GradeType = dto.GradeType,
                        DateRecorded = DateTime.UtcNow
                    };
                    await unitOfWork.Repository<StudentGrade>().AddAsync(grade);
                }
            }

            await unitOfWork.CompleteAsync();
        }

        private async Task<string> GetCurrentTeacherProfileIdAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedException("User not found.");

            var spec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(spec);
            if (teacher == null)
                throw new NotFoundException("Teacher profile not found.");

            return teacher.Id;
        }
    }
}
