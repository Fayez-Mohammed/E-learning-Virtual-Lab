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
    public class StudentAccountService : IStudentAccountService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserService userService;

        public StudentAccountService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IUserService userService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.userService = userService;
        }

        public async Task<string> CreateStudentAccountAsync(CreateStudentRequestDTO request, string? schoolAdminUserId)
        {
            if (schoolAdminUserId == null)
                throw new UnauthorizedException("Cannot identify the logged-in user.");

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                Type = UserTypes.Student,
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
                throw new BadRequestException($"Failed to create Student user: {errors}");
            }

            var newStudent = new Student
            {
                UserId = user.Id,
                SchoolId = schoolId
            };
            await unitOfWork.Repository<Student>().AddAsync(newStudent);
            await userManager.AddToRoleAsync(user, UserTypes.Student.ToString());

            await unitOfWork.CompleteAsync();

            return user.Id;
        }

        public async Task<List<UserDto>> GetStudentsBySchoolIdAsync(string? schoolAdminUserId)
        {
            var useradmin = await userService.GetByIdAsync(schoolAdminUserId);
            if (useradmin == null)
                throw new UnauthorizedException("user admin not found");

            var repoadmin = unitOfWork.Repository<SchoolAdminProfile>();
            var specadmin = new BaseSpecification<SchoolAdminProfile>(sap => sap.UserId == useradmin.Id);
            var schoolAdmin = await repoadmin.GetEntityWithSpecAsync(specadmin);

            if (schoolAdmin == null)
                throw new NotFoundException("School admin profile not found.");

            var repo = unitOfWork.Repository<Student>();
            var spec = new BaseSpecification<Student>(s => s.SchoolId == schoolAdmin.SchoolId);
            spec.AddInclude(s => s.User);
            spec.AddInclude(s => s.User.Profile);

            var students = await repo.ListAsync(spec);

            if (students == null || !students.Any())
                throw new NotFoundException("No Students found for the specified school ID.");

            return students.Select(s => new UserDto
            {
                Id = s.User.Id,
                FullName = s.User.FullName,
                UserName = s.User.UserName,
                Email = s.User.Email,
                PhoneNumber = s.User.PhoneNumber,
                UserType = s.User.Type,
                IsActive = s.User.IsActive,
                ImagePath = s.User.ImagePath,
                DateOfCreation = s.User.Profile != null
                    ? s.User.Profile.DateOfCreattion
                    : DateTime.MinValue
            }).ToList();
        }

        public async Task<UserDto> GetStudentByIdAsync(string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("Student Not Found");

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

        public async Task DeleteStudentByIdAsync(string id)
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null)
                throw new NotFoundException("Student Not Found");

            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to delete Student: {errors}");
            }

            await unitOfWork.CompleteAsync();
        }
    }
}
