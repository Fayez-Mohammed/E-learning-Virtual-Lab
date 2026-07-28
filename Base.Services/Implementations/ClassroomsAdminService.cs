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
    public class ClassroomsAdminService : IClassroomsAdminService
    {
        private readonly IUnitOfWork unitOfWork;

        public ClassroomsAdminService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<ClassroomResponseDTO>> GetClassroomsAsync(string educationalStageId)
        {
            var spec = new BaseSpecification<Classroom>(c => c.EducationalStageId == educationalStageId);
            var classrooms = await unitOfWork.Repository<Classroom>().ListAsync(spec);

            if (classrooms == null || !classrooms.Any())
                return new List<ClassroomResponseDTO>();

            return classrooms.Select(c => new ClassroomResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
                Capacity = c.Capacity,
                SchoolId = c.SchoolId,
                EducationalStageId = c.EducationalStageId,
                EducationalStageName = c.EducationalStage?.Name
            }).ToList();
        }

        public async Task<Classroom> AddClassroomAsync(string schoolAdminUserId, CreateClassroomDTO classroomDto)
        {
            var schoolAdminProfileSpec = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == schoolAdminUserId);
            var schoolAdminProfile = await unitOfWork.Repository<SchoolAdminProfile>()
                .GetEntityWithSpecAsync(schoolAdminProfileSpec, true);
            var schoolId = schoolAdminProfile?.SchoolId;

            if (string.IsNullOrEmpty(schoolId))
                throw new BadRequestException("School ID not found for this admin.");

            var classroom = new Classroom
            {
                Name = classroomDto.Name,
                Capacity = classroomDto.Capacity,
                SchoolId = schoolId,
                EducationalStageId = classroomDto.EducationalStageId
            };

            await unitOfWork.Repository<Classroom>().AddAsync(classroom);
            await unitOfWork.CompleteAsync();

            return classroom;
        }

        public async Task<Classroom> UpdateClassroomAsync(ClassroomForUpdateDTO classroomDto)
        {
            var repo = unitOfWork.Repository<Classroom>();
            var classroom = await repo.GetByIdAsync(classroomDto.Id);

            if (classroom == null)
                throw new NotFoundException("Classroom not found.");

            classroom.Name = classroomDto.Name;
            classroom.Capacity = classroomDto.Capacity;
            classroom.EducationalStageId = classroomDto.EducationalStageId;

            await repo.UpdateAsync(classroom);
            await unitOfWork.CompleteAsync();

            return classroom;
        }

        public async Task DeleteClassroomAsync(string id)
        {
            var repo = unitOfWork.Repository<Classroom>();
            var classroom = await repo.GetByIdAsync(id);

            if (classroom == null)
                throw new NotFoundException("Classroom not found.");

            await repo.DeleteAsync(classroom);
            await unitOfWork.CompleteAsync();
        }

        public async Task<StudentStage> EnrollStudentAsync(EnrollStudentDTO enrollmentDto)
        {
            var studentSpec = new BaseSpecification<Student>(s => s.Id == enrollmentDto.StudentId);
            var student = await unitOfWork.Repository<Student>().GetEntityWithSpecAsync(studentSpec, true);
            if (student == null)
                throw new NotFoundException("Student not found.");

            var classroom = await unitOfWork.Repository<Classroom>().GetByIdAsync(enrollmentDto.ClassroomId);
            if (classroom == null)
                throw new NotFoundException("Classroom not found.");

            var stage = await unitOfWork.Repository<EducationalStage>().GetByIdAsync(enrollmentDto.EducationalStageId);
            if (stage == null)
                throw new NotFoundException("Educational stage not found.");

            var studentStage = new StudentStage
            {
                StudentId = enrollmentDto.StudentId,
                ClassroomId = enrollmentDto.ClassroomId,
                EducationalStageId = enrollmentDto.EducationalStageId,
                Year = enrollmentDto.Year,
                Status = enrollmentDto.Status
            };

            await unitOfWork.Repository<StudentStage>().AddAsync(studentStage);
            await unitOfWork.CompleteAsync();

            return studentStage;
        }
    }
}
