using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Identity;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;

        public ProfileService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
        }

        public async Task<TeacherProfileDTO> GetProfileAsync(string? userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found.");

            var teacherSpec = new BaseSpecification<Teacher>(t => t.UserId == userId);
            var teacher = await unitOfWork.Repository<Teacher>().GetEntityWithSpecAsync(teacherSpec);
            if (teacher == null)
                throw new NotFoundException("Teacher profile not found.");

            return new TeacherProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                SchoolId = teacher.SchoolId
            };
        }
    }
}
