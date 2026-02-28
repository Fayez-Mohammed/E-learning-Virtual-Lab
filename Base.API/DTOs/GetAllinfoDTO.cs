namespace Base.API.DTOs
{
    public class GetAllinfoDTO
    {
    }
    // -----------------------------------------------------------
    // 🔵 TEACHERS DTO
    // -----------------------------------------------------------
    public class TeacherDTO
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    // -----------------------------------------------------------
    // 🔵 SUBJECTS DTO
    // -----------------------------------------------------------
    public class Subject2DTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int MaxMark { get; set; }
        public int MinMark { get; set; }
        public string Description { get; set; }
    }

    // -----------------------------------------------------------
    // 🔵 STUDENTS DTO
    // -----------------------------------------------------------
    public class StudentDTO
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public int GradeId { get; set; }
        public int ClassroomId { get; set; }
    }

    // -----------------------------------------------------------
    // 🔵 CLASSROOM DTO
    // -----------------------------------------------------------
    public class ClassroomDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? GradeId { get; set; }
        public string? EducationalStageId { get; set; }
        public string? SchoolId { get; set; }
        public int MaxStudents { get; set; }
    }

    // -----------------------------------------------------------
    // 🔵 GRADE DTO
    // -----------------------------------------------------------
    public class GradeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
    }

    // -----------------------------------------------------------
    // 🔵 DEPARTMENT DTO
    // -----------------------------------------------------------
    public class DepartmentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    // -----------------------------------------------------------
    // 🔵 PARENTS DTO
    // -----------------------------------------------------------
    public class ParentDTO
    {
        public string Id { get; set; }
        public string UserId { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    // -----------------------------------------------------------
    // 🔵 TEACHER — SUBJECT (Relationship) DTO
    // -----------------------------------------------------------
    public class TeachersSubjects2DTO
    {
        public int TeacherSubjectId { get; set; }

        public string TeacherId { get; set; }
        public string SubjectId { get; set; }

        public string UserId { get; set; }

        public string TeacherName { get; set; }
        public string TeacherEmail { get; set; }

        public string SubjectName { get; set; }
    }

    // -----------------------------------------------------------
    // 🔵 OPTIONAL AGGREGATED DTO (Useful for dashboards)
    // -----------------------------------------------------------
    public class SchoolDataDTO
    {
        public List<TeacherDTO> Teachers { get; set; }
        public List<StudentDTO> Students { get; set; }
        public List<SubjectDTO> Subjects { get; set; }
        public List<ClassroomDTO> Classes { get; set; }
        public List<GradeDTO> Grades { get; set; }
        public List<DepartmentDTO> Departments { get; set; }
        public List<ParentDTO> Parents { get; set; }
        public List<TeachersSubjectsDTO> TeacherSubjects { get; set; }
    }
}
