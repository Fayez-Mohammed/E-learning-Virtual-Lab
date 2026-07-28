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
    public class ParentService : IParentService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<ApplicationUser> userManager;

        public ParentService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
        }

        public async Task<StudentInfDTO> GetChildInfoAsync(string? userId)
        {
            var student = await GetLinkedStudentAsync(userId);

            return new StudentInfDTO
            {
                Id = student.Id,
                FullName = student.User.FullName,
                SchoolId = student.SchoolId,
                UserId = student.UserId
            };
        }

        public async Task<List<StudentGradeDTO>> GetChildGradesAsync(string? userId)
        {
            var student = await GetLinkedStudentAsync(userId);

            var spec = new BaseSpecification<StudentGrade>(g => g.StudentId == student.Id);
            spec.AddInclude(g => g.Subject);
            spec.AddInclude(g => g.Teacher);

            var grades = await unitOfWork.Repository<StudentGrade>().ListAsync(spec);

            return grades.Select(g => new StudentGradeDTO
            {
                StudentId = g.StudentId,
                SubjectId = g.SubjectId,
                //SubjectName = g.Subject.Name,
                //TeacherName = g.Teacher?.User?.FullName,
                GradeValue = g.GradeValue,
                GradeType = g.GradeType,
                // DateRecorded = g.DateRecorded
            }).ToList();
        }

        public async Task<List<AttendanceDTO>> GetChildAttendanceAsync(string? userId)
        {
            var student = await GetLinkedStudentAsync(userId);

            var spec = new BaseSpecification<Attendance>(a => a.StudentId == student.Id);
            spec.AddInclude(a => a.Schedule);
            spec.AddInclude(a => a.Schedule.Subject);
            spec.AddInclude(a => a.Schedule.Teacher);
            spec.AddInclude(a => a.Schedule.Classroom);

            var attendanceRecords = await unitOfWork.Repository<Attendance>().ListAsync(spec);

            return attendanceRecords.Select(a => new AttendanceDTO
            {
                StudentId = a.StudentId,
                ScheduleId = a.ScheduleId,
                Date = a.Date,
                IsPresent = a.IsPresent,
                Notes = a.Notes
            }).ToList();
        }

        public async Task<List<ChildLessonDTO>> GetChildLessonsAsync(string? userId)
        {
            var student = await GetLinkedStudentAsync(userId);

            var stageSpec = new BaseSpecification<StudentStage>(s => s.StudentId == student.Id && s.Status == "Enrolled");
            var currentStage = await unitOfWork.Repository<StudentStage>().GetEntityWithSpecAsync(stageSpec);
            if (currentStage == null)
                throw new NotFoundException("Child is not enrolled.");

            var subjectSpec = new BaseSpecification<Subject>(s => s.EducationalStageId == currentStage.EducationalStageId);
            var subjects = await unitOfWork.Repository<Subject>().ListAsync(subjectSpec);

            var lessonsList = new List<ChildLessonDTO>();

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
                        lessonsList.AddRange(ts.Lessons.Select(l => new ChildLessonDTO
                        {
                            Subject = subject.Name,
                            LessonTitle = l.LessonTitle,
                            Description = l.LessonDescription,
                            Attachments = l.Attachments.Select(a => new ChildLessonAttachmentDTO
                            {
                                AttachmentTitle = a.AttachmentTitle,
                                AttachmentDescription = a.AttachmentDescription,
                                AttachmentURL = a.AttachmentURL
                            }).ToList()
                        }));
                    }
                }
            }

            return lessonsList;
        }

        public Task<List<string>> GetChildNotificationsAsync()
        {
            // Replace with actual Notification repo logic
            return Task.FromResult(new List<string> { "Parent meeting scheduled.", "Report cards available." });
        }

        public async Task<ParentProfileDTO> GetProfileAsync(string? userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            var parentSpec = new BaseSpecification<Parent>(p => p.UserId == userId);
            var parent = await unitOfWork.Repository<Parent>().GetEntityWithSpecAsync(parentSpec);

            if (user == null || parent == null)
                throw new NotFoundException("Profile not found.");

            return new ParentProfileDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                LinkedStudentId = parent.StudentId
            };
        }

        public async Task UpdateProfileAsync(string? userId, UpdateProfileDto model)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found.");

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to update profile: {errors}");
            }
        }

        private async Task<Student> GetLinkedStudentAsync(string? userId)
        {
            var parentSpec = new BaseSpecification<Parent>(p => p.UserId == userId);
            parentSpec.AddInclude(p => p.Student);

            var parent = await unitOfWork.Repository<Parent>().GetEntityWithSpecAsync(parentSpec);
            if (parent?.Student == null)
                throw new NotFoundException("Child not linked.");

            return parent.Student;
        }
    }
}
