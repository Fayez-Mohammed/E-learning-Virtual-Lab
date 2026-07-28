using Base.API.DTOs;
using Base.API.Services.Interfaces;
using Base.DAL.Models.BaseModels;
using Base.DAL.Models.SystemModels;
using Base.Repo.Interfaces;
using Base.Shared.DTOs;
using Base.Shared.Responses.Exceptions;
using Microsoft.AspNetCore.Identity;
using RepositoryProject.Specifications;

namespace Base.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;

        public StudentService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
        }

        public async Task<object> GetDashboardAsync(string? userId)
        {
            var studentId = await GetStudentIdAsync(userId);
            if (studentId == null)
                throw new UnauthorizedException("Student profile not found.");

            var spec = new BaseSpecification<StudentStage>(s => s.StudentId == studentId && s.Status == "Enrolled");
            spec.AddInclude(s => s.Classroom);
            spec.AddInclude(s => s.EducationalStage);

            var currentStage = await unitOfWork.Repository<StudentStage>().GetEntityWithSpecAsync(spec);
            if (currentStage == null)
                return new { Message = "Not enrolled in any class." };

            return new
            {
                Classroom = currentStage.Classroom.Name,
                Stage = currentStage.EducationalStage.Name,
                Year = currentStage.Year,
                GradeSummary = "GPA Calculation Pending..."
            };
        }

        public async Task<object> GetMyGradesAsync(string? userId)
        {
            var studentId = await GetStudentIdAsync(userId);
            if (studentId == null)
                throw new UnauthorizedException("Student profile not found.");

            var spec = new BaseSpecification<StudentGrade>(g => g.StudentId == studentId);
            spec.AddInclude(g => g.Subject);
            spec.AddInclude(g => g.Teacher);

            var grades = await unitOfWork.Repository<StudentGrade>().ListAsync(spec);

            return grades.Select(g => new
            {
                Subject = g.Subject.Name,
                Teacher = g.Teacher?.User?.FullName,
                GradeValue = g.GradeValue,
                GradeType = g.GradeType,
                DateRecorded = g.DateRecorded
            });
        }

        public async Task<object> GetAttendanceAsync(string? userId)
        {
            var studentId = await GetStudentIdAsync(userId);
            if (studentId == null)
                throw new UnauthorizedException("Student profile not found.");

            var spec = new BaseSpecification<Attendance>(a => a.StudentId == studentId);
            spec.AddInclude(a => a.Schedule);
            spec.AddInclude(a => a.Schedule.Subject);
            spec.AddInclude(a => a.Schedule.Teacher);
            spec.AddInclude(a => a.Schedule.Classroom);

            var attendanceRecords = await unitOfWork.Repository<Attendance>().ListAsync(spec);

            return attendanceRecords.Select(a => new
            {
                Date = a.Date,
                Subject = a.Schedule.Subject.Name,
                Teacher = a.Schedule.Teacher.User.FullName,
                Classroom = a.Schedule.Classroom.Name,
                IsPresent = a.IsPresent,
                Notes = a.Notes
            });
        }

        public async Task<object> GetMyLessonsAsync(string? userId)
        {
            var studentId = await GetStudentIdAsync(userId);
            if (studentId == null)
                throw new UnauthorizedException("Student profile not found.");

            var stageSpec = new BaseSpecification<StudentStage>(s => s.StudentId == studentId && s.Status == "Enrolled");
            var currentStage = await unitOfWork.Repository<StudentStage>().GetEntityWithSpecAsync(stageSpec);

            if (currentStage == null)
                throw new NotFoundException("Student is not enrolled in a classroom.");

            var subjectSpec = new BaseSpecification<Subject>(s => s.EducationalStageId == currentStage.EducationalStageId);
            var subjects = await unitOfWork.Repository<Subject>().ListAsync(subjectSpec);

            var lessonsList = new List<object>();

            foreach (var subject in subjects)
            {
                var tsSpec = new BaseSpecification<TeacherSubject>(ts => ts.SubjectId == subject.Id);
                tsSpec.AddInclude(ts => ts.Lessons);
                tsSpec.AddInclude("Lessons.Attachments");

                var teacherSubjects = await unitOfWork.Repository<TeacherSubject>().ListAsync(tsSpec);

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

            return lessonsList;
        }

        public Task<List<string>> GetNotificationsAsync()
        {
            // Replace with actual Notification repo
            return Task.FromResult(new List<string> { "Welcome to EduGate!", "Exam schedule released." });
        }

        public async Task<object> GetProfileAsync(string? userId)
        {
            var user = await userManager.FindByIdAsync(userId);

            var studentSpec = new BaseSpecification<Student>(s => s.UserId == userId);
            var student = await unitOfWork.Repository<Student>().GetEntityWithSpecAsync(studentSpec);

            if (user == null || student == null)
                throw new NotFoundException("Profile not found");

            return new
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                SchoolId = student.SchoolId
            };
        }

        public async Task UpdateProfileAsync(string? userId, UpdateProfileDto model)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found.");

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            await userManager.UpdateAsync(user);
        }

        public async Task<object> GetScheduleByDayAsync(string? userId, int day)
        {
            var studentId = await GetStudentIdAsync(userId);
            if (studentId == null)
                throw new UnauthorizedException("Student profile not found.");

            var stageSpec = new BaseSpecification<StudentStage>(s => s.StudentId == studentId && s.Status == "Enrolled");
            stageSpec.AddInclude(s => s.Classroom);
            var currentStage = await unitOfWork.Repository<StudentStage>().GetEntityWithSpecAsync(stageSpec);

            if (currentStage?.ClassroomId == null)
                throw new NotFoundException("Student is not enrolled in a classroom.");

            var scheduleSpec = new BaseSpecification<Schedule>(s =>
                s.ClassroomId == currentStage.ClassroomId && s.Day == day);
            scheduleSpec.AddInclude(s => s.Subject);
            scheduleSpec.AddInclude(s => s.Teacher);

            var schedules = await unitOfWork.Repository<Schedule>().ListAsync(scheduleSpec);

            return schedules.Select(s => new
            {
                SessionNumber = s.SessionNumber,
                Subject = s.Subject?.Name,
                Teacher = s.Teacher?.User?.FullName,
                ClassroomId = s.ClassroomId
            }).OrderBy(s => s.SessionNumber).ToList();
        }

        private async Task<string?> GetStudentIdAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId))
                return null;

            var spec = new BaseSpecification<Student>(s => s.UserId == userId);
            var student = await unitOfWork.Repository<Student>().GetEntityWithSpecAsync(spec);
            return student?.Id;
        }
    }
}
