namespace Base.API.Services.Interfaces
{
    public interface IUserManagementService
    {
        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when activation fails.
        /// </exception>
        Task ActivateUserAccountAsync(string userId);

        /// <exception cref="Base.Shared.Responses.Exceptions.NotFoundException">
        /// Thrown when the user does not exist.
        /// </exception>
        /// <exception cref="Base.Shared.Responses.Exceptions.BadRequestException">
        /// Thrown when deactivation fails.
        /// </exception>
        Task DeactivateUserAccountAsync(string userId);
    }
}
