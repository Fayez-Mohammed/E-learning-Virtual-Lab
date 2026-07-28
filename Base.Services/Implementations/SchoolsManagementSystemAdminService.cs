using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Services.Interfaces;
using Base.Shared.Enums;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Identity;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class SchoolsManagementSystemAdminService : ISchoolsManagementSystemAdminService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IEmailService emailService;

        public SchoolsManagementSystemAdminService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IEmailService emailService)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.emailService = emailService;
        }

        public async Task<List<SchoolDTO>> GetPendingSchoolsAsync()
        {
            var repo = unitOfWork.Repository<School>();
            var spec = new BaseSpecification<School>(s => s.Status != null && s.Status.ToLower() == "pending");
            var allPendingSchools = await repo.ListAsync(spec, true);

            return allPendingSchools.Select(school => new SchoolDTO
            {
                Id = school.Id,
                Name = school.Name,
                Email = school.Email,
                AddressCountry = school.AddressCountry,
                AddressGovernRate = school.AddressGovernRate,
                AddressCity = school.AddressCity,
                AddressLocation = school.AddressLocation,
                Status = school.Status,
                Phone = school.Phone,
                LogoPath = school.LogoPath
            }).ToList();
        }

        public async Task<string> ApprovePendingSchoolAsync(string id)
        {
            var spec = new BaseSpecification<School>(s => s.Id == id && s.Status != null && s.Status.ToLower() == "pending");
            var school = await unitOfWork.Repository<School>().GetEntityWithSpecAsync(spec);
            if (school == null)
                throw new NotFoundException("School Not Found");

            school.Status = "active";
            await unitOfWork.Repository<School>().UpdateAsync(school);

            var user = await userManager.FindByEmailAsync(school.Email);
            if (user != null)
            {
                user.IsActive = true;
                await userManager.UpdateAsync(user);
                await unitOfWork.CompleteAsync();
                return $"{school.Name} approved successfully and existing user activated.";
            }

            string createPassword = GenerateRandomPassword();
            var newAdminUser = new ApplicationUser
            {
                UserName = school.Email,
                Email = school.Email,
                FullName = $"{school.Name} Admin",
                Type = UserTypes.SchoolAdmin,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = school.Phone
            };
            var createResult = await userManager.CreateAsync(newAdminUser, createPassword);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to create school admin user: {errors}");
            }

            var schoolAdminProfile = new SchoolAdminProfile
            {
                UserId = newAdminUser.Id,
                SchoolId = school.Id
            };
            await unitOfWork.Repository<SchoolAdminProfile>().AddAsync(schoolAdminProfile);
            await userManager.AddToRoleAsync(newAdminUser, "SchoolAdmin");

            await unitOfWork.CompleteAsync();
            await emailService.SendSchoolAdminCredentialsAsync(school.Email, school.Name, school.Email, createPassword);

            return $"{school.Name} approved and admin user created successfully.";
        }

        private string GenerateRandomPassword()
        {
            return "Admin@" + Guid.NewGuid().ToString().Substring(0, 8) + "!";
        }

        public async Task<string> RejectPendingSchoolAsync(string id)
        {
            var spec = new BaseSpecification<School>(s => s.Id == id && s.Status != null && s.Status.ToLower() == "pending");
            var school = await unitOfWork.Repository<School>().GetEntityWithSpecAsync(spec);
            if (school == null)
                throw new NotFoundException("School Not Found");

            school.Status = "Rejected";
            await unitOfWork.Repository<School>().UpdateAsync(school);
            await unitOfWork.CompleteAsync();

            return school.Name;
        }

        public async Task<List<SchoolDTO>> GetAllActiveSchoolsAsync()
        {
            var spec = new BaseSpecification<School>(s => s.Status != null && s.Status.ToLower() == "active");
            var allActiveSchools = await unitOfWork.Repository<School>().ListAsync(spec);

            return allActiveSchools.Select(school => new SchoolDTO
            {
                Id = school.Id,
                Name = school.Name,
                Email = school.Email,
                AddressCountry = school.AddressCountry,
                AddressGovernRate = school.AddressGovernRate,
                AddressCity = school.AddressCity,
                AddressLocation = school.AddressLocation,
                Status = school.Status,
                Phone = school.Phone,
                LogoPath = school.LogoPath
            }).ToList();
        }

        public async Task AddNewSchoolAsync(SchoolDTO schoolDTO)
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
                LogoPath = schoolDTO.LogoPath
            };

            await unitOfWork.Repository<School>().AddAsync(school);
            await unitOfWork.CompleteAsync();
        }

        public async Task<School> GetSchoolByIdAsync(string id)
        {
            return await unitOfWork.Repository<School>().GetByIdAsync(id);
        }

        public async Task<string> UpdateSchoolByIdAsync(string id, SchoolDTO schoolDTO)
        {
            var school = await unitOfWork.Repository<School>().GetByIdAsync(id);
            if (school == null)
                throw new NotFoundException("School Not Found");

            school.Name = schoolDTO.Name;
            school.Email = schoolDTO.Email;
            school.AddressCountry = schoolDTO.AddressCountry;
            school.AddressGovernRate = schoolDTO.AddressGovernRate;
            school.AddressCity = schoolDTO.AddressCity;
            school.AddressLocation = schoolDTO.AddressLocation;
            school.Phone = schoolDTO.Phone;
            school.LogoPath = schoolDTO.LogoPath;

            await unitOfWork.Repository<School>().UpdateAsync(school);
            await unitOfWork.CompleteAsync();

            return school.Name;
        }

        public async Task<string> DeleteSchoolByIdAsync(string id)
        {
            var school = await unitOfWork.Repository<School>().GetByIdAsync(id);
            if (school == null)
                throw new NotFoundException("School Not Found");

            await unitOfWork.Repository<School>().DeleteAsync(school);
            await unitOfWork.CompleteAsync();

            return school.Name;
        }
    }
}
