using Base.API.DTOs;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RepositoryProject.Specifications;
using System.Security.Claims;

namespace Base.API.Controllers
{
    [Route("api/v1/parent")]
    [ApiController]
    [Authorize(Roles = "Parent")]
    public class ParentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public ParentController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        // --- Child Info ---
        [HttpGet("my-child-info")]
        public async Task<IActionResult> GetChildInfo()
        {
            var student = await GetLinkedStudentAsync();
            if (student == null) return NotFound("Child not linked.");

            var studentDto = new StudentInfDTO
            {
                Id = student.Id,
                FullName = student.User.FullName,
                SchoolId = student.SchoolId,
                UserId = student.UserId
            };

            return Ok(studentDto);
        }


        // --- Grades ---
        [HttpGet("my-child/grades")]
        public async Task<IActionResult> GetChildGrades()
        {
            var student = await GetLinkedStudentAsync();
            if (student == null) return NotFound();

            var spec = new BaseSpecification<StudentGrade>(g => g.StudentId == student.Id);
            spec.AddInclude(g => g.Subject);
            spec.AddInclude(g => g.Teacher);

            var grades = await _unitOfWork.Repository<StudentGrade>().ListAsync(spec);

            var gradeDtos = grades.Select(g => new StudentGradeDTO
            {
                StudentId = g.StudentId,
                SubjectId = g.SubjectId,
                //SubjectName = g.Subject.Name,
                //TeacherName = g.Teacher?.User?.FullName,
                GradeValue = g.GradeValue,
                GradeType = g.GradeType,
               // DateRecorded = g.DateRecorded
            });

            return Ok(gradeDtos);
        }


        // --- Attendance ---
        [HttpGet("my-child/attendance")]
        public async Task<IActionResult> GetChildAttendance()
        {
            var student = await GetLinkedStudentAsync();
            if (student == null) return NotFound();

            var spec = new BaseSpecification<Attendance>(a => a.StudentId == student.Id);
            spec.AddInclude(a => a.Schedule);
            spec.AddInclude(a => a.Schedule.Subject);
            spec.AddInclude(a => a.Schedule.Teacher);
            spec.AddInclude(a => a.Schedule.Classroom);

            var attendanceRecords = await _unitOfWork.Repository<Attendance>().ListAsync(spec);

            var attendanceDtos = attendanceRecords.Select(a => new AttendanceDTO
            {
                StudentId = a.StudentId,
                ScheduleId = a.ScheduleId,
                Date = a.Date,
                IsPresent = a.IsPresent,
                Notes = a.Notes
            });

            return Ok(attendanceDtos);
        }


        // --- Lessons ---
        [HttpGet("my-child/lessons")]
        public async Task<IActionResult> GetChildLessons()
        {
            var student = await GetLinkedStudentAsync();
            if (student == null) return NotFound();

            var stageSpec = new BaseSpecification<StudentStage>(s => s.StudentId == student.Id && s.Status == "Enrolled");
            var currentStage = await _unitOfWork.Repository<StudentStage>().GetEntityWithSpecAsync(stageSpec);
            if (currentStage == null) return NotFound("Child is not enrolled.");

            var subjectSpec = new BaseSpecification<Subject>(s => s.EducationalStageId == currentStage.EducationalStageId);
            var subjects = await _unitOfWork.Repository<Subject>().ListAsync(subjectSpec);

            var lessonsList = new List<object>();

            foreach (var subject in subjects)
            {
                var tsSpec = new BaseSpecification<TeacherSubject>(ts => ts.SubjectId == subject.Id);
                tsSpec.AddInclude(ts => ts.Lessons);
                tsSpec.AddInclude("Lessons.Attachments");

                var teacherSubjects = await _unitOfWork.Repository<TeacherSubject>().ListAsync(tsSpec);

                foreach (var ts in teacherSubjects)
                {
                    if (ts.Lessons != null)
                    {
                        lessonsList.AddRange(ts.Lessons.Select(l => new
                        {
                            Subject = subject.Name,
                            LessonTitle = l.LessonTitle,
                            Description = l.LessonDescription,
                            Attachments = l.Attachments.Select(a => new
                            {
                                a.AttachmentTitle,
                                a.AttachmentDescription,
                                a.AttachmentURL
                            })
                        }));
                    }
                }
            }

            return Ok(lessonsList);
        }

        // --- Notifications ---
        [HttpGet("my-child/notifications")]
        public async Task<IActionResult> GetChildNotifications()
        {
            // Replace with actual Notification repo logic
            return Ok(new List<string> { "Parent meeting scheduled.", "Report cards available." });
        }

        // --- Profile ---
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            var parentSpec = new BaseSpecification<Parent>(p => p.UserId == userId);
            var parent = await _unitOfWork.Repository<Parent>().GetEntityWithSpecAsync(parentSpec);

            if (user == null || parent == null) return NotFound("Profile not found");

            var profileDto = new
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                LinkedStudentId = parent.StudentId
            };

            return Ok(profileDto);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            await _userManager.UpdateAsync(user);
            return Ok(new { Message = "Profile updated successfully" });
        }

        // --- Helper ---
        private async Task<Student?> GetLinkedStudentAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var parentSpec = new BaseSpecification<Parent>(p => p.UserId == userId);
            parentSpec.AddInclude(p => p.Student);

            var parent = await _unitOfWork.Repository<Parent>().GetEntityWithSpecAsync(parentSpec);
            return parent?.Student;
        }
    }
}
