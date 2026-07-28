using Base.API.DTOs;
using Base.DAL.Models.SystemModels;

namespace Base.API.Services.Interfaces
{
    public interface ISchoolsManagementSystemAdminService
    {
        Task<List<SchoolDTO>> GetPendingSchoolsAsync();

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no pending school with the given id exists.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when creating the new school admin user fails.
        /// </exception>
        /// <returns>A message describing the outcome of the approval.</returns>
        Task<string> ApprovePendingSchoolAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when no pending school with the given id exists.
        /// </exception>
        /// <returns>The name of the rejected school.</returns>
        Task<string> RejectPendingSchoolAsync(string id);

        Task<List<SchoolDTO>> GetAllActiveSchoolsAsync();

        Task AddNewSchoolAsync(SchoolDTO schoolDTO);

        Task<School> GetSchoolByIdAsync(string id);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the school does not exist.
        /// </exception>
        /// <returns>The name of the updated school.</returns>
        Task<string> UpdateSchoolByIdAsync(string id, SchoolDTO schoolDTO);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the school does not exist.
        /// </exception>
        /// <returns>The name of the deleted school.</returns>
        Task<string> DeleteSchoolByIdAsync(string id);
    }
}
