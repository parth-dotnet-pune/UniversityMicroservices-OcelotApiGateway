using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using StudentService.DTOs;

namespace StudentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    // ---------------------------------------------
    // Initial static enrollment data (similar to courses)
    // ---------------------------------------------
    private static readonly List<Enrollment> Enrollments = new()
    {
        new Enrollment
        {
            Id = 1,
            StudentId = 101,
            StudentName = "Anita Sharma",
            CourseId = 1,
            CourseTitle = "Microservices Architecture"
        },
        new Enrollment
        {
            Id = 2,
            StudentId = 102,
            StudentName = "Rohit Verma",
            CourseId = 2,
            CourseTitle = "Cloud Computing"
        },
        new Enrollment
        {
            Id = 3,
            StudentId = 103,
            StudentName = "Sneha Patil",
            CourseId = 3,
            CourseTitle = "Data Structures"
        }
    };

    private static int _nextId = 4; // Since we already used IDs 1,2,3

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<EnrollmentsController> _logger;

    public EnrollmentsController(IHttpClientFactory httpClientFactory, ILogger<EnrollmentsController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Enrollment>> Get()
    {
        return Ok(Enrollments);
    }

    [HttpPost]
    public async Task<ActionResult<Enrollment>> Enroll([FromBody] EnrollmentRequest req)
    {
        if (req == null || req.StudentId == 0 || string.IsNullOrWhiteSpace(req.StudentName))
            return BadRequest("Invalid request");

        // Call Course Service via HttpClientFactory
        var client = _httpClientFactory.CreateClient("CourseService");

        var response = await client.GetAsync($"/api/courses/{req.CourseId}");
        if (!response.IsSuccessStatusCode)
        {
            return BadRequest($"Course {req.CourseId} not found");
        }

        var courseJson = await response.Content.ReadFromJsonAsync<CourseDto>();
        if (courseJson is null)
            return BadRequest("Unable to read course");

        var enrollment = new Enrollment
        {
            Id = _nextId++,
            StudentId = req.StudentId,
            StudentName = req.StudentName!,
            CourseId = courseJson.Id,
            CourseTitle = courseJson.Title
        };

        Enrollments.Add(enrollment);

        return CreatedAtAction(nameof(Get), new { id = enrollment.Id }, enrollment);
    }

    private record CourseDto(int Id, string Title, string Instructor, int Credits);
}
