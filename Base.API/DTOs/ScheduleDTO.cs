namespace Base.API.DTOs
{
    public class ScheduleDTO
{
    public string? Id { get; set; }
    public int Day { get; set; }
    public int SessionNumber { get; set; }
    public string SubjectId { get; set; }
    public string TeacherId { get; set; }
    public string ClassroomId { get; set; }
}
    public class ScheduleWithOutIdDTO
    {
      
        public int Day { get; set; }
        public int SessionNumber { get; set; }
        public string SubjectId { get; set; }
        public string TeacherId { get; set; }
        public string ClassroomId { get; set; }
    }
    public class ScheduleWithOutIdListDTO
    {

      public List<ScheduleWithOutIdDTO> Schedules { get; set; } = new();
    }
}