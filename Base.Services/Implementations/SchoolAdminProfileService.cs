using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.Responses.Exceptions;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class SchoolAdminProfileService : ISchoolAdminProfileService
    {
        private readonly IUnitOfWork unitOfWork;

        public SchoolAdminProfileService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<SchoolDTO>> GetAllSchoolsAsync()
        {
            var repo = unitOfWork.Repository<School>();
            var schools = await repo.ListAllAsync();

            return schools.Select(s => new SchoolDTO
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                AddressCountry = s.AddressCountry,
                AddressGovernRate = s.AddressGovernRate,
                AddressCity = s.AddressCity,
                AddressLocation = s.AddressLocation,
                Status = s.Status,
                Phone = s.Phone,
                LogoPath = s.LogoPath
            }).ToList();
        }

        public async Task<SchoolAdminDTO> GetSchoolAdminProfileAsync(string? userId)
        {
            if (userId == null)
                throw new UnauthorizedException("Cannot identify the logged-in user.");

            var repo = unitOfWork.Repository<SchoolAdminProfile>();
            var spec = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == userId);
            var profile = await repo.GetEntityWithSpecAsync(spec, true);

            if (profile == null)
                throw new NotFoundException("School admin profile not found.");

            return new SchoolAdminDTO
            {
                SchoolAdminId = profile.Id,
                UserId = profile.UserId,
                SchoolId = profile.SchoolId,
                SchoolName = profile.School?.Name
            };
        }
    }
}
