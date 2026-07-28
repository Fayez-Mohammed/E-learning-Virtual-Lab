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
    public class AttachmentService : IAttachmentService
    {
        private readonly IUnitOfWork unitOfWork;

        public AttachmentService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<string> CreateAttachmentAsync(AttatchmentDTO attachmentDto)
        {
            var attachment = new TeacherSubjectLessonAttachment
            {
                TeacherSubjectLessonId = attachmentDto.TeacherSubjectLessonId,
                Attachment = attachmentDto.Attachment,
                AttachmentURL = attachmentDto.AttachmentURL,
                AttachmentTitle = attachmentDto.AttachmentTitle,
                AttachmentDescription = attachmentDto.AttachmentDescription
            };

            await unitOfWork.Repository<TeacherSubjectLessonAttachment>().AddAsync(attachment);
            await unitOfWork.CompleteAsync();

            return attachment.Id;
        }

        public async Task DeleteAttachmentAsync(string attachmentId)
        {
            var attachment = await unitOfWork.Repository<TeacherSubjectLessonAttachment>().GetByIdAsync(attachmentId);
            if (attachment == null)
                throw new NotFoundException("Attachment not found");

            await unitOfWork.Repository<TeacherSubjectLessonAttachment>().DeleteAsync(attachment);
            await unitOfWork.CompleteAsync();
        }

        public async Task UpdateAttachmentAsync(AttatchmentWithIdDTO attachmentDto)
        {
            var attachment = await unitOfWork.Repository<TeacherSubjectLessonAttachment>().GetByIdAsync(attachmentDto.Id);
            if (attachment == null)
                throw new NotFoundException("Attachment not found");

            attachment.AttachmentURL = attachmentDto.AttachmentURL;
            attachment.AttachmentTitle = attachmentDto.AttachmentTitle;
            attachment.AttachmentDescription = attachmentDto.AttachmentDescription;

            await unitOfWork.Repository<TeacherSubjectLessonAttachment>().UpdateAsync(attachment);
            await unitOfWork.CompleteAsync();
        }

        public async Task<List<AttatchmentWithId2DTO>> GetAttachmentsByLessonIdAsync(string lessonId)
        {
            var spec = new BaseSpecification<TeacherSubjectLessonAttachment>(a => a.TeacherSubjectLessonId == lessonId);
            var attachments = await unitOfWork.Repository<TeacherSubjectLessonAttachment>().ListAsync(spec);

            return attachments.Select(a => new AttatchmentWithId2DTO
            {
                Id = a.Id,
                TeacherSubjectLessonId = a.TeacherSubjectLessonId,
                AttachmentURL = a.AttachmentURL,
                AttachmentTitle = a.AttachmentTitle,
                AttachmentDescription = a.AttachmentDescription
            }).ToList();
        }

        public async Task<List<TeacherSubjectLessonAttachmentDTO>> GetAllAttachmentsOfCurrentTeacherAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedException("User not found");

            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                throw new NotFoundException("Teacher profile not found");

            var teacherSubjectSpec = new BaseSpecification<TeacherSubject>(ts => ts.TeacherId == teacher.Id);
            var teacherSubjects = await unitOfWork.Repository<TeacherSubject>().ListAsync(teacherSubjectSpec);
            var subjectIds = teacherSubjects.Select(ts => ts.Id).ToList();

            var lessonSpec = new BaseSpecification<TeacherSubjectLesson>(
                l => subjectIds.Contains(l.TeacherSubjectId));
            lessonSpec.AddInclude(l => l.Attachments);

            var allLessons = await unitOfWork.Repository<TeacherSubjectLesson>().ListAsync(lessonSpec);

            return allLessons
                .SelectMany(lesson => lesson.Attachments.Select(attachment =>
                    new TeacherSubjectLessonAttachmentDTO
                    {
                        Id = attachment.Id,
                        TeacherSubjectLessonId = attachment.TeacherSubjectLessonId,
                        Attachment = attachment.Attachment,
                        AttachmentURL = attachment.AttachmentURL,
                        AttachmentTitle = attachment.AttachmentTitle,
                        AttachmentDescription = attachment.AttachmentDescription
                    }))
                .ToList();
        }
    }
}
