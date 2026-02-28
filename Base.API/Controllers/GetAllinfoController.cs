
using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Base.Repo.Specifications;
using System.Diagnostics;
using RepositoryProject.Specifications;

namespace Base.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class GetAllinfoController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;

        public GetAllinfoController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
        }


        [HttpGet("Teachers")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTeachers()
        {
            var repo = unitOfWork.Repository<Teacher>();
            var teachers = await repo.ListAllAsync();
            var spec = new BaseSpecification<Teacher>();
            spec.Includes.Add(t => t.User);
            var teacherDTOs = teachers.Select(t => new
            {
                t.Id,
                t.UserId,
                FullName = t.User.FullName,
                Email = t.User.Email,
                Phone = t.User.PhoneNumber
            });
            return Ok(teacherDTOs);
        }


        [HttpGet("Subjects")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSubjects()
        {
            var repo = unitOfWork.Repository<Subject>();
            var result = await repo.ListAllAsync();
            var SubjectsDTOs = result.Select(s => new
            {
                s.Id,
                s.Name,
                s.Description
            });
            return Ok(SubjectsDTOs);
        }

    
        [HttpGet("Students")]
        [AllowAnonymous]
        public async Task<IActionResult> GetStudents()
        {
            var repo = unitOfWork.Repository<Student>();
            var students = await repo.ListAllAsync();

            var studentDTOs = students.Select(s => new
            {
                s.Id,
                s.UserId,
                FullName = s.User.FullName,
                Email = s.User.Email,
                Phone = s.User.PhoneNumber,
              //  s.GradeId,
                //s.ClassroomId
            });

            return Ok(studentDTOs);
        }



        [HttpGet("Classes")]
        [AllowAnonymous]
        public async Task<IActionResult> GetClasses()
        {
            var repo = unitOfWork.Repository<Classroom>();
            var result = await repo.ListAllAsync();
            var ClassesDTOs = result.Select(c => new
            {
                c.Id,
                c.Name,
               // c.GradeId,
             //   c.DepartmentId
            });
            return Ok(ClassesDTOs);
        }

  
        //[HttpGet("Grades")]
        //[AllowAnonymous]
        //public async Task<IActionResult> GetGrades()
        //{
        //    var repo = unitOfWork.Repository<Grade>();
        //    var result = await repo.ListAllAsync();
        //    return Ok(result);
        //}



        [HttpGet("Parents")]
        [AllowAnonymous]
        public async Task<IActionResult> GetParents()
        {
            var repo = unitOfWork.Repository<Parent>();
            var parents = await repo.ListAllAsync();

            var parentDTOs = parents.Select(p => new
            {
                p.Id,
                p.UserId,
                FullName = p.User.FullName,
                Email = p.User.Email,
                Phone = p.User.PhoneNumber
            });

            return Ok(parentDTOs);
        }
        /// <summary>
        /// GET ALL TEACHERS SUBJECTS WITH DETAILS
        /// </summary>
        /// <returns></returns>
        [HttpGet("TeacherSubjects")]
        [AllowAnonymous]
        public async Task<ActionResult<List<TeachersSubjectsDTO>>> GetAllTeacherSubjects()
        {
            var repo = unitOfWork.Repository<TeacherSubject>();

            var spec = new BaseSpecification<TeacherSubject>();
            spec.AddInclude(x => x.Subject);
            spec.AddInclude(x => x.Teacher);
            spec.AddInclude(x => x.Teacher.User);

            var teacherSubjects = await repo.ListAsync(spec);

            var result = teacherSubjects.Select(ts => new TeachersSubjectsDTO
            {
                TeacherSubjectId = ts.Id,
                TeacherId = ts.TeacherId,
                SubjectId = ts.SubjectId,
                UserId = ts.Teacher?.UserId,
                SubjectName = ts.Subject?.Name,
                TeacherName = ts.Teacher?.User?.FullName,
                TeacherEmail = ts.Teacher?.User?.Email
            }).ToList();

            return Ok(result);
        }
     
    }
}








//using Base.API.DTOs;
//using Base.DAL.Models.BaseModels;
//using Base.DAL.Models.SystemModels;
//using Base.Repo.Implementations;
//using Base.Repo.Interfaces;
//using Base.Services.Helpers;
//using Base.Services.Interfaces;
//using Base.Shared.DTOs;
//using Base.Shared.Enums;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.IdentityModel.Tokens;
//using Base.Repo.Specifications;
//using System.Security.Claims;
//using System.Threading.Tasks;
//using RepositoryProject.Specifications;

//namespace Base.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize(Roles = "SchoolTeacher")]
//    public class GetAllinfoController : ControllerBase
//    {
//        private readonly IUnitOfWork unitOfWork;
//        private readonly UserManager<ApplicationUser> userManager;
//        private readonly IEmailService emailService;
//        private readonly IUserService userService;
//        private readonly IUserProfileService userProfileService;
//        private readonly RoleManager<IdentityRole> roleManager;

//        public GetAllinfoController(IUnitOfWork unitOfWork,
//            UserManager<ApplicationUser> userManager,
//            IEmailService emailService, IUserService userService, IUserProfileService userProfileService,
//            RoleManager<IdentityRole> roleManager)
//        {
//            this.unitOfWork = unitOfWork;
//            this.userManager = userManager;
//            this.emailService = emailService;
//            this.userService = userService;
//            this.userProfileService = userProfileService;
//            this.roleManager = roleManager;
//        }
//        [HttpGet("GetAllInfoAboutTeachersSubjects")]
//        [AllowAnonymous]
//        public async Task<ActionResult<List<TeachersSubjectsDTO>>> GetAllInfoAboutTeachersSubjects()
//        {
//          var repo =unitOfWork.Repository<TeacherSubject>();

//            var spec = new BaseSpecification<TeacherSubject>();
//              spec.AddInclude(x => x.Subject);
//                spec.AddInclude(x => x.Teacher);
//            var teacherSubjects = await repo.ListAsync(spec);

//            var TeacherSubjectDTOs = teacherSubjects.Select(ts => new TeachersSubjectsDTO
//            {
//                TeacherSubjectId = ts.Id,
//                SubjectId = ts.SubjectId,
//                TeacherId = ts.TeacherId,
//                UserId = ts.Teacher.UserId,
//                SubjectName = ts.Subject != null ? ts.Subject.Name : null,
//                TeacherName = ts.Teacher != null ? ts.Teacher.User.FullName : null,
//                TeacherEmail = ts.Teacher != null ? ts.Teacher.User.Email : null




//            }).ToList();

//            return Ok(TeacherSubjectDTOs);
//        }
//    }
//}
