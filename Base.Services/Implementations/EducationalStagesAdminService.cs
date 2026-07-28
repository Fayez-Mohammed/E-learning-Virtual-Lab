using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Services.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class EducationalStagesAdminService : IEducationalStagesAdminService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IUserService userService;

        public EducationalStagesAdminService(IUnitOfWork unitOfWork, IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userService = userService;
        }

        public async Task<List<EducationalStageForUpdateDTO>> GetEducationalStagesAsync(string userId)
        {
            var user = await userService.GetByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found.");

            var adminRepo = unitOfWork.Repository<SchoolAdminProfile>();
            var adminSpec = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == user.Id);
            var schoolAdmin = await adminRepo.GetEntityWithSpecAsync(adminSpec);
            if (schoolAdmin == null)
                throw new NotFoundException("School admin profile not found for the current user.");

            var repo = unitOfWork.Repository<EducationalStage>();
            var spec = new BaseSpecification<EducationalStage>(es => es.SchoolId == schoolAdmin.SchoolId);
            var educationalStages = await repo.ListAsync(spec);

            if (educationalStages == null || !educationalStages.Any())
                return new List<EducationalStageForUpdateDTO>();

            return educationalStages.Select(es => new EducationalStageForUpdateDTO
            {
                Id = es.Id,
                Name = es.Name,
                SchoolId = es.SchoolId,
                NumberOfSessionsPerDay = es.NumberOfSessionsPerDay
            }).ToList();
        }

        public async Task<EducationalStage> AddEducationalStageAsync(EducationalStageDTO educationalStageDTO)
        {
            var educationalStage = new EducationalStage
            {
                Name = educationalStageDTO.Name,
                SchoolId = educationalStageDTO.SchoolId,
                NumberOfSessionsPerDay = educationalStageDTO.NumberOfSessionsPerDay
            };

            var repo = unitOfWork.Repository<EducationalStage>();
            await repo.AddAsync(educationalStage);
            await unitOfWork.CompleteAsync();

            return educationalStage;
        }

        public async Task DeleteEducationalStageAsync(string id)
        {
            var repo = unitOfWork.Repository<EducationalStage>();
            var educationalStage = await repo.GetByIdAsync(id);
            if (educationalStage == null)
                throw new NotFoundException("Educational stage not found.");

            await repo.DeleteAsync(educationalStage);
            await unitOfWork.CompleteAsync();
        }

        public async Task<EducationalStageForUpdateDTO> UpdateEducationalStageAsync(EducationalStageForUpdateDTO educationalStageDTO)
        {
            var repo = unitOfWork.Repository<EducationalStage>();
            var educationalStage = await repo.GetByIdAsync(educationalStageDTO.Id);
            if (educationalStage == null)
                throw new NotFoundException("Educational stage not found.");

            educationalStage.Name = educationalStageDTO.Name;
            educationalStage.NumberOfSessionsPerDay = educationalStageDTO.NumberOfSessionsPerDay;
            await repo.UpdateAsync(educationalStage);
            await unitOfWork.CompleteAsync();

            return educationalStageDTO;
        }
    }
}
