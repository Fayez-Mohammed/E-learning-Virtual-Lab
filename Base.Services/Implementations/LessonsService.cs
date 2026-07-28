using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class LessonsService : ILessonsService
    {
        private readonly IUnitOfWork unitOfWork;

        public LessonsService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<SubjectRequestDTO>> GetTeacherSubjectsOfCurrentTeacherAsync(string? userId)
        {
            var teacher = await GetTeacherByUserIdAsync(userId);

            var spec = new BaseSpecification<TeacherSubject>(ts => ts.TeacherId == teacher.Id);
            spec.AddInclude(ts => ts.Subject);

            var teacherSubjects = await unitOfWork.Repository<TeacherSubject>().ListAsync(spec);

            return teacherSubjects.Select(ts => new SubjectRequestDTO
            {
                Id = ts.Subject.Id,
                Name = ts.Subject.Name,
                Description = ts.Subject.Description,
                TeacherSubjectId = ts.Id,
                EducationalStageId = ts.Subject.EducationalStageId
            }).ToList();
        }

        public async Task<List<TeacherSubjectLessonRequestWithtslIdDTO>> GetTeacherSubjectLessonsAttachmentsByCurrentTeacherAsync(
            string? userId, string teacherSubjectId)
        {
            var teacher = await GetTeacherByUserIdAsync(userId);

            var teacherSubjectSpec = new BaseSpecification<TeacherSubject>(
                ts => ts.Id == teacherSubjectId && ts.TeacherId == teacher.Id);
            var teacherSubject = await unitOfWork.Repository<TeacherSubject>().GetEntityWithSpecAsync(teacherSubjectSpec);
            if (teacherSubject == null)
                throw new NotFoundException("TeacherSubject not found or does not belong to the current teacher.");

            var lessonSpec = new BaseSpecification<TeacherSubjectLesson>(l => l.TeacherSubjectId == teacherSubjectId);
            lessonSpec.AddOrderBy(l => l.Sort);
            var lessons = await unitOfWork.Repository<TeacherSubjectLesson>().ListAsync(lessonSpec);
            if (lessons == null)
                throw new NotFoundException("No lessons found for the specified TeacherSubject.");

            return lessons.Select(lesson => new TeacherSubjectLessonRequestWithtslIdDTO
            {
                Id = lesson.Id,
                LessonTitle = lesson.LessonTitle,
                LessonDescription = lesson.LessonDescription,
                Sort = lesson.Sort,
                TeacherSubjectId = lesson.TeacherSubjectId,
                TeacherSubjectLessonId = lesson.Id,
                // Attachments = new List<TeacherSubjectLessonAttachmentDTO>()
            }).ToList();
        }

        public async Task<List<SubjectRequestDTO>> GetTeacherSubjectsByTeacherIdAsync(string teacherId)
        {
            var repo = unitOfWork.Repository<TeacherSubject>();
            var spec = new BaseSpecification<TeacherSubject>(ts => ts.TeacherId == teacherId);
            spec.AddInclude(ts => ts.Subject);
            var teacherSubjects = await repo.ListAsync(spec);

            return teacherSubjects.Select(ts => new SubjectRequestDTO
            {
                Id = ts.Subject.Id,
                Name = ts.Subject.Name,
                Description = ts.Subject.Description,
                TeacherSubjectId = ts.Id,
                EducationalStageId = ts.Subject.EducationalStageId
            }).ToList();
        }

        public async Task<string> CreateLessonAsync(TeacherSubjectLessonDTO lessonDTO)
        {
            var lesson = new TeacherSubjectLesson
            {
                LessonTitle = lessonDTO.LessonTitle,
                LessonDescription = lessonDTO.LessonDescription,
                Sort = lessonDTO.Sort,
                TeacherSubjectId = lessonDTO.TeacherSubjectId
            };

            await unitOfWork.Repository<TeacherSubjectLesson>().AddAsync(lesson);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0)
                throw new Exception("Failed to save lesson.");

            return lesson.Id;
        }

        public async Task UpdateLessonAsync(TeacherSubjectLessonRequestDTO lessonDTO)
        {
            var lesson = await unitOfWork.Repository<TeacherSubjectLesson>().GetByIdAsync(lessonDTO.Id);
            if (lesson == null)
                throw new NotFoundException("Lesson not found.");

            lesson.LessonTitle = lessonDTO.LessonTitle;
            lesson.LessonDescription = lessonDTO.LessonDescription;
            lesson.Sort = lessonDTO.Sort;
            lesson.TeacherSubjectId = lessonDTO.TeacherSubjectId;

            await unitOfWork.Repository<TeacherSubjectLesson>().UpdateAsync(lesson);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0)
                throw new Exception("Failed to update lesson.");
        }

        public async Task DeleteLessonAsync(string lessonId)
        {
            var lesson = await unitOfWork.Repository<TeacherSubjectLesson>().GetByIdAsync(lessonId);
            if (lesson == null)
                throw new NotFoundException("Lesson not found.");

            await unitOfWork.Repository<TeacherSubjectLesson>().DeleteAsync(lesson);
            var result = await unitOfWork.CompleteAsync();
            if (result <= 0)
                throw new Exception("Failed to delete lesson.");
        }

        private async Task<Teacher> GetTeacherByUserIdAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedException("User not found.");

            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                throw new NotFoundException("Teacher profile not found.");

            return teacher;
        }
    }
}
