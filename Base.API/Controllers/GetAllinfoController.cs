using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SchoolTeacher")]
    public class GetAllinfoController : ControllerBase
    {
        private readonly IGetAllInfoService getAllInfoService;

        public GetAllinfoController(IGetAllInfoService getAllInfoService)
        {
            this.getAllInfoService = getAllInfoService;
        }

        /// <summary>
        ///  GET ALL TEACHERS WITH DETAILS
        /// </summary>
        [HttpGet("Teachers")]
        [AllowAnonymous]
        public async Task<ActionResult<List<TeacherDTO>>> GetTeachers()
        {
            var result = await getAllInfoService.GetTeachersAsync();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a collection of all available subjects, including their identifiers, names, and descriptions.
        /// </summary>
        [HttpGet("Subjects")]
        [AllowAnonymous]
        public async Task<ActionResult<List<SubjectDTO>>> GetSubjects()
        {
            var result = await getAllInfoService.GetSubjectsAsync();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a collection of all students, including their full name, email address, and phone number.
        /// </summary>
        [HttpGet("Students")]
        [AllowAnonymous]
        public async Task<ActionResult<List<StudentDTO>>> GetStudents()
        {
            var result = await getAllInfoService.GetStudentsAsync();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a collection of all classrooms available in the system.
        /// </summary>
        [HttpGet("Classes")]
        [AllowAnonymous]
        public async Task<ActionResult<List<ClassroomDTO>>> GetClasses()
        {
            var result = await getAllInfoService.GetClassesAsync();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a collection of all parents, including their associated user information such as full name, email,
        /// and phone number.
        /// </summary>
        [HttpGet("Parents")]
        [AllowAnonymous]
        public async Task<ActionResult<List<ParentDTO>>> GetParents()
        {
            var result = await getAllInfoService.GetParentsAsync();
            return Ok(result);
        }

        /// <summary>
        /// GET ALL TEACHERS SUBJECTS WITH DETAILS
        /// </summary>
        [HttpGet("TeacherSubjects")]
        [AllowAnonymous]
        public async Task<ActionResult<List<TeachersSubjectsDTO>>> GetAllTeacherSubjects()
        {
            var result = await getAllInfoService.GetAllTeacherSubjectsAsync();
            return Ok(result);
        }
    }
}
