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
    [Route("api/v1/student")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class StudentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        /// <summary>
        /// Get Student Dashboard
        /// </summary>
        /// <returns></returns>
        // --- Dashboard ---
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var studentId = await GetCurrentStudentProfileIdAsync();
            if (studentId == null) return Unauthorized("Student profile not found.");

            var spec = new BaseSpecification<StudentStage>(s => s.StudentId == studentId && s.Status == "Enrolled");
            spec.AddInclude(s => s.Classroom);
            spec.AddInclude(s => s.EducationalStage);

            var currentStage = await _unitOfWork.Repository<StudentStage>().GetEntityWithSpecAsync(spec);
            if (currentStage == null) return Ok(new { Message = "Not enrolled in any class." });

            return Ok(new
            {
                Classroom = currentStage.Classroom.Name,
                Stage = currentStage.EducationalStage.Name,
                Year = currentStage.Year,
                GradeSummary = "GPA Calculation Pending..."
            });
        }
        /// <summary>
        /// Retrieves the list of grades for the currently authenticated student.
        /// </summary>
        /// <remarks>Each grade entry includes the subject name, teacher's full name, grade value, grade
        /// type, and the date the grade was recorded. This endpoint requires the user to be authenticated as a
        /// student.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing a collection of grade details for the current student. Returns
        /// <see cref="UnauthorizedResult"/> if the user is not authenticated.</returns>
        // --- Grades ---
        [HttpGet("my-grades")]
        public async Task<IActionResult> GetMyGrades()
        {
            var studentId = await GetCurrentStudentProfileIdAsync();
            if (studentId == null) return Unauthorized();

            var spec = new BaseSpecification<StudentGrade>(g => g.StudentId == studentId);
            spec.AddInclude(g => g.Subject);
            spec.AddInclude(g => g.Teacher);

            var grades = await _unitOfWork.Repository<StudentGrade>().ListAsync(spec);

            var gradeDtos = grades.Select(g => new
            {
                Subject = g.Subject.Name,
                Teacher = g.Teacher?.User?.FullName,
                GradeValue = g.GradeValue,
                GradeType = g.GradeType,
                DateRecorded = g.DateRecorded
            });

            return Ok(gradeDtos);
        }
        /// <summary>
        /// Retrieves the attendance records for the currently authenticated student.
        /// </summary>
        /// <remarks>The returned attendance records include the date, subject name, teacher's full name,
        /// classroom name, attendance status, and any notes for each entry. This endpoint requires the user to be
        /// authenticated as a student.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing a collection of attendance records for the current student.
        /// Returns <see langword="Unauthorized"/> if the user is not authenticated.</returns>
        // --- Attendance ---
        [HttpGet("my-attendance")]
        public async Task<IActionResult> GetAttendance()
        {
            var studentId = await GetCurrentStudentProfileIdAsync();
            if (studentId == null) return Unauthorized();

            var spec = new BaseSpecification<Attendance>(a => a.StudentId == studentId);
            spec.AddInclude(a => a.Schedule);
            spec.AddInclude(a => a.Schedule.Subject);
            spec.AddInclude(a => a.Schedule.Teacher);
            spec.AddInclude(a => a.Schedule.Classroom);

            var attendanceRecords = await _unitOfWork.Repository<Attendance>().ListAsync(spec);

            var attendanceDtos = attendanceRecords.Select(a => new
            {
                Date = a.Date,
                Subject = a.Schedule.Subject.Name,
                Teacher = a.Schedule.Teacher.User.FullName,
                Classroom = a.Schedule.Classroom.Name,
                IsPresent = a.IsPresent,
                Notes = a.Notes
            });

            return Ok(attendanceDtos);
        }
        /// <summary>
        /// Retrieves the list of lessons available to the currently authenticated student.
        /// </summary>
        /// <remarks>Each lesson includes its subject name, title, description, and any associated
        /// attachments. This endpoint is accessible only to authenticated students.</remarks>
        /// <returns>An <see cref="IActionResult"/> containing a collection of lessons for the student. Returns <see langword="401
        /// Unauthorized"/> if the user is not authenticated, or <see langword="404 Not Found"/> if the student is not
        /// enrolled in a classroom.</returns>
        // --- Lessons ---
        [HttpGet("my-lessons")]
        public async Task<IActionResult> GetMyLessons()
        {
            var studentId = await GetCurrentStudentProfileIdAsync();
            if (studentId == null) return Unauthorized();

            var stageSpec = new BaseSpecification<StudentStage>(s => s.StudentId == studentId && s.Status == "Enrolled");
            var currentStage = await _unitOfWork.Repository<StudentStage>().GetEntityWithSpecAsync(stageSpec);

            if (currentStage == null) return NotFound("Student is not enrolled in a classroom.");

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
        /// <summary>
        /// Get Notifications
        /// </summary>
        /// <returns></returns>
        // --- Notifications ---
        [HttpGet("notifications")]
        public async Task<IActionResult> GetNotifications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // Replace with actual Notification repo
            return Ok(new List<string> { "Welcome to EduGate!", "Exam schedule released." });
        }

        // --- Profile ---
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            var studentSpec = new BaseSpecification<Student>(s => s.UserId == userId);
            var student = await _unitOfWork.Repository<Student>().GetEntityWithSpecAsync(studentSpec);

            if (user == null || student == null) return NotFound("Profile not found");

            var profileDto = new
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                SchoolId = student.SchoolId
            };

            return Ok(profileDto);
        }
        /// <summary>
        /// Updates the authenticated user's profile information with the provided data.
        /// </summary>
        /// <remarks>This method requires the user to be authenticated. Only the profile of the currently
        /// logged-in user can be updated.</remarks>
        /// <param name="model">An object containing the new profile details to apply, such as full name and phone number. Cannot be null.</param>
        /// <returns>An <see cref="OkObjectResult"/> containing a success message if the update is successful; otherwise, a <see
        /// cref="NotFoundResult"/> if the user does not exist.</returns>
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
        private async Task<string?> GetCurrentStudentProfileIdAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return null;

            var spec = new BaseSpecification<Student>(s => s.UserId == userId);
            var student = await _unitOfWork.Repository<Student>().GetEntityWithSpecAsync(spec);
            return student?.Id;
        }



        /// <summary>
        /// Retrieves the student's schedule for a specific day.
        /// </summary>
        /// <param name="day">The day of the week (e.g., 1 for Sunday, 2 for Monday, etc.).</param>
        /// <returns>A list of schedule entries for the specified day.</returns>
        [HttpGet("schedule-by-day")]
        public async Task<IActionResult> GetScheduleByDay([FromQuery] int day)
        {
            var studentId = await GetCurrentStudentProfileIdAsync();
            if (studentId == null) return Unauthorized("Student profile not found.");

            var stageSpec = new BaseSpecification<StudentStage>(s => s.StudentId == studentId && s.Status == "Enrolled");
            stageSpec.AddInclude(s => s.Classroom);
            var currentStage = await _unitOfWork.Repository<StudentStage>().GetEntityWithSpecAsync(stageSpec);

            if (currentStage?.ClassroomId == null)
                return NotFound("Student is not enrolled in a classroom.");
            
            var scheduleSpec = new BaseSpecification<Schedule>(s =>
                s.ClassroomId == currentStage.ClassroomId && s.Day == day);
            scheduleSpec.AddInclude(s => s.Subject);
            scheduleSpec.AddInclude(s => s.Teacher);

            var schedules = await _unitOfWork.Repository<Schedule>().ListAsync(scheduleSpec);

            var scheduleDtos = schedules.Select(s => new
            {
                SessionNumber = s.SessionNumber,
                Subject = s.Subject?.Name,
                Teacher = s.Teacher?.User?.FullName,
                ClassroomId = s.ClassroomId
            }).OrderBy(s => s.SessionNumber).ToList();

            return Ok(scheduleDtos);
        }

    }



    public class UpdateProfileDto
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
    }
}
