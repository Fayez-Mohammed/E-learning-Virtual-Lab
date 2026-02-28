namespace Base.API.DTOs
{
    public class StudentGradeDTO
{
    public string StudentId { get; set; }
    public string SubjectId { get; set; }
    public decimal GradeValue { get; set; }
    public string? GradeType { get; set; }
}}
