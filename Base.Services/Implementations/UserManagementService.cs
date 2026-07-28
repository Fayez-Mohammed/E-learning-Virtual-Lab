using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.Repo.Interfaces;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Base.API.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;

        public UserManagementService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
        }

        public async Task ActivateUserAccountAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");

            user.IsActive = true;
            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Activation failed: {errors}");
            }

            await unitOfWork.CompleteAsync();
        }

        public async Task DeactivateUserAccountAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found");

            user.IsActive = false;
            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Deactivation failed: {errors}");
            }

            await unitOfWork.CompleteAsync();
        }
    }
}
