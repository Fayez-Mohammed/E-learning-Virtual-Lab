using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class GetAllInfoService : IGetAllInfoService
    {
        private readonly IUnitOfWork unitOfWork;

        public GetAllInfoService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<TeacherDTO>> GetTeachersAsync()
        {
            var repo = unitOfWork.Repository<Teacher>();
            var spec = new BaseSpecification<Teacher>();
            spec.Includes.Add(t => t.User);

            // Bug fix: original code built this spec but called ListAllAsync() instead of
            // ListAsync(spec), so the User include was never actually applied.
            var teachers = await repo.ListAsync(spec);

            return teachers.Select(t => new TeacherDTO
            {
                Id = t.Id,
                UserId = t.UserId,
                FullName = t.User.FullName,
                Email = t.User.Email,
                Phone = t.User.PhoneNumber
            }).ToList();
        }

        public async Task<List<SubjectDTO>> GetSubjectsAsync()
        {
            var repo = unitOfWork.Repository<Subject>();
            var result = await repo.ListAllAsync();

            return result.Select(s => new SubjectDTO
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                EducationalStageId=s.EducationalStageId
                
            }).ToList();
        }

        public async Task<List<StudentDTO>> GetStudentsAsync()
        {
            var repo = unitOfWork.Repository<Student>();
            var spec = new BaseSpecification<Student>();
            spec.Includes.Add(s => s.User);

            // Bug fix: original query had no include for User despite projecting s.User.FullName/Email/Phone.
            var students = await repo.ListAsync(spec);

            return students.Select(s => new StudentDTO
            {
                Id = s.Id,
                UserId = s.UserId,
                FullName = s.User.FullName,
                Email = s.User.Email,
                Phone = s.User.PhoneNumber
            }).ToList();
        }

        public async Task<List<ClassroomDTO>> GetClassesAsync()
        {
            var repo = unitOfWork.Repository<Classroom>();
            var result = await repo.ListAllAsync();

            return result.Select(c => new ClassroomDTO
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();
        }

        public async Task<List<ParentDTO>> GetParentsAsync()
        {
            var repo = unitOfWork.Repository<Parent>();
            var spec = new BaseSpecification<Parent>();
            spec.Includes.Add(p => p.User);

            // Bug fix: original query had no include for User despite projecting p.User.FullName/Email/Phone.
            var parents = await repo.ListAsync(spec);

            return parents.Select(p => new ParentDTO
            {
                Id = p.Id,
                UserId = p.UserId,
                FullName = p.User.FullName,
                Email = p.User.Email,
                Phone = p.User.PhoneNumber
            }).ToList();
        }

        public async Task<List<TeachersSubjectsDTO>> GetAllTeacherSubjectsAsync()
        {
            var repo = unitOfWork.Repository<TeacherSubject>();

            var spec = new BaseSpecification<TeacherSubject>();
            spec.AddInclude(x => x.Subject);
            spec.AddInclude(x => x.Teacher);
            spec.AddInclude(x => x.Teacher.User);

            var teacherSubjects = await repo.ListAsync(spec);

            return teacherSubjects.Select(ts => new TeachersSubjectsDTO
            {
                TeacherSubjectId = ts.Id,
                TeacherId = ts.TeacherId,
                SubjectId = ts.SubjectId,
                UserId = ts.Teacher?.UserId,
                SubjectName = ts.Subject?.Name,
                TeacherName = ts.Teacher?.User?.FullName,
                TeacherEmail = ts.Teacher?.User?.Email
            }).ToList();
        }
    }
}
