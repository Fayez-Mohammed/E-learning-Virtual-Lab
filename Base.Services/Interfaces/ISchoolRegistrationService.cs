using Base.API.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface ISchoolRegistrationService
    {
        Task RegisterSchoolAsync(CreateSchoolRequestDTO schoolDTO);
    }
}
