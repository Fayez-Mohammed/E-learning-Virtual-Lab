using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Services.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Enums;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Base.API.Services
{
    public class ParentAccountsService : IParentAccountsService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserService userService;

        public ParentAccountsService(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager, IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.userService = userService;
        }

        public async Task<string> CreateParentAccountAsync(CreateParentRequestDTO request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                Type = UserTypes.Parent,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = request.PhoneNumber
            };

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to create Parent user: {errors}");
            }

            var newParent = new Parent
            {
                UserId = user.Id,
                StudentId = request.StudentId
            };

            await unitOfWork.Repository<Parent>().AddAsync(newParent);
            await userManager.AddToRoleAsync(user, UserTypes.Parent.ToString());
            await unitOfWork.CompleteAsync();

            return user.Id;
        }

        public async Task<UserDto> GetParentByIdAsync(string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("Parent not found.");

            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                UserType = user.Type,
                IsActive = user.IsActive,
                ImagePath = user.ImagePath
            };
        }

        public async Task DeleteParentByIdAsync(string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("Parent not found.");

            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to delete Parent: {errors}");
            }

            await unitOfWork.CompleteAsync();
        }
    }
}
