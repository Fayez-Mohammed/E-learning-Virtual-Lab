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
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class TeacherAccountService : ITeacherAccountService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserService userService;

        public TeacherAccountService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.userService = userService;
        }

        public async Task CreateTeacherAccountAsync(CreateTeacherRequestDTO request, string? schoolAdminUserId)
        {
            if (schoolAdminUserId == null)
                throw new UnauthorizedException("Cannot identify the logged-in user.");

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                Type = UserTypes.SchoolTeacher,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = request.PhoneNumber
            };

            var schoolAdminProfileSpec = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == schoolAdminUserId);
            var schoolAdminProfile = await unitOfWork.Repository<SchoolAdminProfile>()
                .GetEntityWithSpecAsync(schoolAdminProfileSpec, true);
            var schoolId = schoolAdminProfile?.SchoolId;

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to create school teacher user: {errors}");
            }

            var newTeacher = new Teacher
            {
                UserId = user.Id,
                SchoolId = schoolId
            };
            await unitOfWork.Repository<Teacher>().AddAsync(newTeacher);
            await userManager.AddToRoleAsync(user, UserTypes.SchoolTeacher.ToString());
            await unitOfWork.CompleteAsync();
        }

        public async Task<List<UserDto>> GetTeachersBySchoolIdAsync(string? schoolAdminUserId)
        {
            var useradmin = await userService.GetByIdAsync(schoolAdminUserId);
            if (useradmin == null)
                throw new UnauthorizedException("User admin not found");

            var repoadmin = unitOfWork.Repository<SchoolAdminProfile>();
            var specadmin = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == useradmin.Id);
            var schoolAdmin = await repoadmin.GetEntityWithSpecAsync(specadmin);

            if (schoolAdmin == null)
                throw new NotFoundException("School admin profile not found.");

            var repo = unitOfWork.Repository<Teacher>();
            var spec = new BaseSpecification<Teacher>(t => t.SchoolId == schoolAdmin.SchoolId);
            spec.AddInclude(t => t.User);
            spec.AddInclude(t => t.User.Profile);

            var teachers = await repo.ListAsync(spec);

            if (teachers == null || !teachers.Any())
                throw new NotFoundException("No teachers found for the specified school ID.");

            return teachers.Select(t => new UserDto
            {
                Id = t.User.Id,
                FullName = t.User.FullName,
                UserName = t.User.UserName,
                Email = t.User.Email,
                PhoneNumber = t.User.PhoneNumber,
                UserType = t.User.Type,
                IsActive = t.User.IsActive,
                ImagePath = t.User.ImagePath,
                DateOfCreation = t.User.Profile != null
                    ? t.User.Profile.DateOfCreattion
                    : DateTime.MinValue
            }).ToList();
        }

        public async Task<UserDto> GetTeacherByIdAsync(string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("School Teacher Not Found");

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

        public async Task UpdateTeacherByIdAsync(UpdateUserRequestWithIdDTO request)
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
                throw new BadRequestException($"Failed to update School Teacher user: {errors}");
            }

            await unitOfWork.CompleteAsync();
        }

        public async Task DeleteTeacherByIdAsync(string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("Teacher User Not Found");

            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to delete teacher user: {errors}");
            }

            await unitOfWork.CompleteAsync();
        }
    }
}
