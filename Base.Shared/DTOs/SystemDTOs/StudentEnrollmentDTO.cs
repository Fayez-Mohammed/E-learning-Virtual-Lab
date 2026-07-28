namespace Base.API.DTOs
{
    public class StudentEnrollmentDTO
    {
        public string StudentId { get; set; }
        public string EducationalStageId { get; set; }
        public string ClassroomId { get; set; }
        public int Year { get; set; }
    }

    public class UpdateStudentStageStatusDTO
    {
        public string Status { get; set; } // PASS, FAILED, etc.
    }

    public class StudentStageHistoryDTO
    {
        public string Id { get; set; }
        public int Year { get; set; }
        public string Status { get; set; }
        public string EducationalStageId { get; set; }
        public string ClassroomId { get; set; }
    }
}
