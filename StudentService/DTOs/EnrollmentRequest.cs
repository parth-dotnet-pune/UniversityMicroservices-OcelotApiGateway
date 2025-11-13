namespace StudentService.DTOs;

public class EnrollmentRequest
{
    public int StudentId { get; set; }
    public string? StudentName { get; set; }
    public int CourseId { get; set; }
}
