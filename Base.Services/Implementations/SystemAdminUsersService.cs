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
    public class SystemAdminUsersService : ISystemAdminUsersService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserService userService;

        public SystemAdminUsersService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.userService = userService;
        }

        public async Task AddSystemAdminUserAsync(CreateUserRequestDTO request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                Type = UserTypes.SystemAdmin,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = request.PhoneNumber
            };

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to create system admin user: {errors}");
            }

            var systemAdminProfile = new SystemAdminProfile
            {
                UserId = user.Id
            };
            await unitOfWork.Repository<SystemAdminProfile>().AddAsync(systemAdminProfile);
            await userManager.AddToRoleAsync(user, "SystemAdmin");
            await unitOfWork.CompleteAsync();
        }

        public async Task<UserListDto> GetAllSystemAdminUsersAsync()
        {
            var repo = unitOfWork.Repository<SystemAdminProfile>();
            var allSystemAdminProfiles = await repo.ListAllAsync(true);

            return new UserListDto
            {
                Users = allSystemAdminProfiles.Select(profile => new UserDto
                {
                    Id = profile.UserId,
                    FullName = profile.User.FullName,
                    Email = profile.User.Email,
                    UserType = profile.User.Type,
                    IsActive = profile.User.IsActive,
                    ImagePath = profile.User.ImagePath,
                    PhoneNumber = profile.User.PhoneNumber
                }).ToList()
            };
        }

        public async Task DeleteSystemAdminUserByIdAsync(string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("System Admin User Not Found");

            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to delete system admin user: {errors}");
            }

            await unitOfWork.CompleteAsync();
        }

        public async Task<UserDto> GetSystemAdminUserByIdAsync(string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("System Admin User Not Found");

            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                UserType = user.Type,
                IsActive = user.IsActive,
                ImagePath = user.ImagePath,
            };
        }

        public async Task UpdateSystemAdminAsync(UpdateUserRequestWithIdDTO request)
        {
            var user = await userService.GetByIdAsync(request.Id);
            if (user == null)
                throw new NotFoundException("User Not Found");

            user.ImagePath = request.ImagePath;
            user.FullName = request.FullName;
            user.IsActive = (bool)request.IsActive;
            user.Type = (UserTypes)request.UserType;

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to update system admin user: {errors}");
            }

            await unitOfWork.CompleteAsync();
        }
    }
}
