using Base.API.DTOs;
using Base.DAL.Models.SystemModels;
using Base.Shared.DTOs;

namespace Base.API.Services.Interfaces
{
    public interface IEducationalStagesAdminService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user or their school admin profile cannot be found.
        /// </exception>
        Task<List<EducationalStageForUpdateDTO>> GetEducationalStagesAsync(string userId);

        Task<EducationalStage> AddEducationalStageAsync(EducationalStageDTO educationalStageDTO);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the educational stage does not exist.
        /// </exception>
        Task DeleteEducationalStageAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the educational stage does not exist.
        /// </exception>
        Task<EducationalStageForUpdateDTO> UpdateEducationalStageAsync(EducationalStageForUpdateDTO educationalStageDTO);
    }
}
