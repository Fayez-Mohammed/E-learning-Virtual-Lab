using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;

namespace Base.API.Services
{
    public class SchoolRegistrationService : ISchoolRegistrationService
    {
        private readonly IUnitOfWork unitOfWork;

        public SchoolRegistrationService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task RegisterSchoolAsync(CreateSchoolRequestDTO schoolDTO)
        {
            var school = new School
            {
                Name = schoolDTO.Name,
                Email = schoolDTO.Email,
                AddressCountry = schoolDTO.AddressCountry,
                AddressGovernRate = schoolDTO.AddressGovernRate,
                AddressCity = schoolDTO.AddressCity,
                AddressLocation = schoolDTO.AddressLocation,
                Phone = schoolDTO.Phone,
            };

            await unitOfWork.Repository<School>().AddAsync(school);
            await unitOfWork.CompleteAsync();
        }
    }
}
