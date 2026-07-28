namespace Base.API.DTOs
{
    public class CreateClassroomDTO
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string EducationalStageId { get; set; }
    }

    public class ClassroomForUpdateDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string EducationalStageId { get; set; }
    }

    public class ClassroomResponseDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string SchoolId { get; set; }
        public string EducationalStageId { get; set; }
        public string EducationalStageName { get; set; }
    }

}
