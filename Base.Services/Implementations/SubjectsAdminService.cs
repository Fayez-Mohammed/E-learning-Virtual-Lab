using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class SubjectsAdminService : ISubjectsAdminService
    {
        private readonly IUnitOfWork unitOfWork;

        public SubjectsAdminService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<Subject>> AddSubjectsAsync(List<SubjectDTO> subjectsDTO)
        {
            var subjects = subjectsDTO.Select(dto => new Subject
            {
                Name = dto.Name,
                EducationalStageId = dto.EducationalStageId,
                Description = dto.Description
            }).ToList();

            var repo = unitOfWork.Repository<Subject>();
            foreach (var subject in subjects)
            {
                await repo.AddAsync(subject);
            }
            await unitOfWork.CompleteAsync();

            return subjects;
        }

        public async Task<List<SubjectRequestDTO>> GetSubjectsByEducationalStageIdAsync(string educationalStageId)
        {
            var repo = unitOfWork.Repository<Subject>();
            var spec = new BaseSpecification<Subject>(s => s.EducationalStageId == educationalStageId);
            var subjects = await repo.ListAsync(spec);

            if (subjects == null || !subjects.Any())
                return new List<SubjectRequestDTO>();

            return subjects.Select(s => new SubjectRequestDTO
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                EducationalStageId = s.EducationalStageId
            }).ToList();
        }

        public async Task<SubjectRequestDTO> UpdateSubjectByIdAsync(SubjectRequestDTO subject)
        {
            var repo = unitOfWork.Repository<Subject>();
            var existingSubject = await repo.GetByIdAsync(subject.Id);
            if (existingSubject == null)
                throw new NotFoundException("Subject not found.");

            existingSubject.Name = subject.Name;
            existingSubject.Description = subject.Description;
            existingSubject.EducationalStageId = subject.EducationalStageId;

            await repo.UpdateAsync(existingSubject);
            await unitOfWork.CompleteAsync();

            return new SubjectRequestDTO
            {
                Id = existingSubject.Id,
                Name = existingSubject.Name,
                Description = existingSubject.Description,
                EducationalStageId = existingSubject.EducationalStageId
            };
        }

        public async Task DeleteSubjectByIdAsync(string id)
        {
            var repo = unitOfWork.Repository<Subject>();
            var existingSubject = await repo.GetByIdAsync(id);
            if (existingSubject == null)
                throw new NotFoundException("Subject not found.");

            await repo.DeleteAsync(existingSubject);
            await unitOfWork.CompleteAsync();
        }

        public async Task AddSubjectsToTeacherAsync(TeacherSubjectsDTO dto)
        {
            var teacherRepo = unitOfWork.Repository<Teacher>();
            var subjectRepo = unitOfWork.Repository<Subject>();
            var tsRepo = unitOfWork.Repository<TeacherSubject>();
            var spec = new BaseSpecification<Teacher>(t => t.Id == dto.TeacherId);
            var teacher = await teacherRepo.GetEntityWithSpecAsync(spec, true);

            // تأكد أن المدرس موجود
            if (teacher == null)
                throw new BadRequestException("Teacher does not exist.");

            foreach (var subjectId in dto.SubjectIds)
            {
                var specs = new BaseSpecification<Subject>(s => s.Id == subjectId);
                var subject = await subjectRepo.GetEntityWithSpecAsync(specs, true);

                // تأكد أن المادة موجودة
                if (subject == null)
                    throw new BadRequestException($"Subject with ID {subjectId} does not exist.");

                // إضافة الربط
                var teacherSubject = new TeacherSubject
                {
                    TeacherId = dto.TeacherId,
                    SubjectId = subjectId
                };

                await tsRepo.AddAsync(teacherSubject);
            }

            await unitOfWork.CompleteAsync();
        }

        public async Task RemoveSubjectsFromTeacherByTeacherSubjectIdAsync(string teacherSubjectId)
        {
            var repo = unitOfWork.Repository<TeacherSubject>();
            var existingTeacherSubject = await repo.GetByIdAsync(teacherSubjectId);
            if (existingTeacherSubject == null)
                throw new NotFoundException("Teacher-subject association not found.");

            await repo.DeleteAsync(existingTeacherSubject);
            await unitOfWork.CompleteAsync();
        }

        public async Task UpdateSubjectsForTeacherAsync(TeacherSubjectsDTO teacherSubjectsDTO)
        {
            var repo = unitOfWork.Repository<TeacherSubject>();
            var spec = new BaseSpecification<TeacherSubject>(ts => ts.TeacherId == teacherSubjectsDTO.TeacherId);
            var existingTeacherSubjects = await repo.ListAsync(spec);
            if (existingTeacherSubjects == null)
                throw new NotFoundException("No subjects found for the specified teacher.");

            await repo.RemoveRangeAsync(existingTeacherSubjects);
            foreach (var subjectId in teacherSubjectsDTO.SubjectIds)
            {
                var teacherSubject = new TeacherSubject
                {
                    TeacherId = teacherSubjectsDTO.TeacherId,
                    SubjectId = subjectId
                };
                await repo.AddAsync(teacherSubject);
            }
            await unitOfWork.CompleteAsync();
        }
    }
}
