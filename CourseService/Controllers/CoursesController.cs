using Microsoft.AspNetCore.Mvc;
using CourseService.Models;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private static readonly List<Course> Courses = new()
    {
        new Course { Id = 1, Title = ".Net", Instructor = "Bob", Credits = 4 },
        new Course { Id = 2, Title = "Java", Instructor = "Alice", Credits = 3 },
    };

    [HttpGet]
    public ActionResult<IEnumerable<Course>> Get()
    {
        return Ok(Courses);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Course?> GetById(int id)
    {
        var course = Courses.FirstOrDefault(c => c.Id == id);
        if (course is null) return NotFound();
        return Ok(course);
    }
}
