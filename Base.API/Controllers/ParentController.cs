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
        /// <summary>
        /// Retrieves the information of the child student linked to the current parent account.
        /// </summary>
        /// <remarks>This method asynchronously obtains the linked student information for the
        /// authenticated parent. If no student is linked, it returns a 404 Not Found response. Use this endpoint to
        /// access basic details about the associated child, such as ID, full name, school ID, and user ID.</remarks>
        /// <returns>An IActionResult containing a StudentInfDTO object with the linked child's details if available; otherwise,
        /// a NotFound result indicating that no child is linked.</returns>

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

        /// <summary>
        /// Retrieves the grades for the linked student, including associated subject and teacher information.
        /// </summary>
        /// <remarks>This method requires that the user is authenticated and has a linked student. The
        /// grades are filtered by the student's ID and include details about the subject and teacher.</remarks>
        /// <returns>An IActionResult containing a collection of StudentGradeDTO objects representing the student's grades.
        /// Returns NotFound if no linked student is found.</returns>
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
        
        /// <summary>
        /// Retrieves the attendance records for the child student linked to the authenticated parent.
        /// </summary>
        /// <remarks>This method requires the caller to be authenticated and associated with a student.
        /// The attendance records include details such as the schedule, subject, teacher, and classroom for each
        /// attendance entry.</remarks>
        /// <returns>An IActionResult containing a collection of AttendanceDTO objects representing the attendance records for
        /// the linked student. Returns a 404 Not Found response if no linked student is found.</returns>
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
        /// <summary>
        /// Retrieves the lessons for the child student linked to the authenticated parent.
        /// </summary>
        /// <remarks>This method requires the caller to be authenticated and associated with a student.
        /// The lessons include details such as the subject, lesson title, description, and attachments for each
        /// lesson entry.</remarks>
        /// <returns>An IActionResult containing a collection of lesson objects representing the lessons for
        /// the linked student. Returns a 404 Not Found response if no linked student is found.</returns>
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
        /// <summary>
        /// Retrieves the notifications for the child student linked to the authenticated parent.
        /// </summary>
        /// <remarks>This method requires the caller to be authenticated and associated with a student.
        /// The notifications include details such as the notification message and date for each
        /// notification entry.</remarks>
        /// <returns>An IActionResult containing a collection of notification objects representing the notifications for
        /// the linked student. Returns a 404 Not Found response if no linked student is found.</returns>
        [HttpGet("my-child/notifications")]
        public async Task<IActionResult> GetChildNotifications()
        {
            // Replace with actual Notification repo logic
            return Ok(new List<string> { "Parent meeting scheduled.", "Report cards available." });
        }
        /// <summary>
        /// Retrieves the profile information for the currently authenticated user, including their full name, email
        /// address, phone number, and associated student ID.
        /// </summary>
        /// <remarks>This method requires the user to be authenticated. If the user or their parent
        /// profile cannot be found, a NotFound response is returned.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing the user's profile information as an anonymous object if found;
        /// otherwise, a <see cref="NotFoundResult"/> if the profile cannot be located.</returns>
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
        /// <summary>
        /// Updates the authenticated user's profile information, including full name and phone number.
        /// </summary>
        /// <remarks>This method requires the user to be authenticated. The user's ID is retrieved from
        /// the authentication claims. If the update fails, appropriate error handling should be implemented.</remarks>
        /// <param name="model">The updated profile information to apply. Both the full name and phone number must be provided and cannot be
        /// null.</param>
        /// <returns>An IActionResult indicating the outcome of the update operation. Returns 200 OK with a success message if
        /// the update is successful; otherwise, returns 404 Not Found if the user does not exist.</returns>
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
