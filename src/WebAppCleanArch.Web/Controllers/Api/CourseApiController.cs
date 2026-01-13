using Microsoft.AspNetCore.Mvc;
using WebAppCleanArch.Application.Services;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Web.Controllers.Api;

[ApiVersion("1.0")]
[Route("api/[controller]")]
[ApiController]
public class CourseApiController : ControllerBase
{
    private readonly CourseService _courseService;

    public CourseApiController(CourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses([FromQuery] string? searchString = null)
    {
        var courses = await _courseService.GetAllAsync(searchString);
        return Ok(courses);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Course>> GetCourseById(int id)
    {
        var course = await _courseService.GetByIdAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        return Ok(course);
    }

    [HttpPost]
    public async Task<ActionResult<Course>> CreateCourse(Course course)
    {
        var newCourse = await _courseService.AddAsync(course);
        return CreatedAtAction(nameof(GetCourseById), new { id = newCourse.Id, version = "1.0" }, newCourse);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Course>> UpdateCourse(int id, Course course)
    {
        if (id != course.Id)
        {
            return BadRequest();
        }

        if (!await _courseService.ExistsAsync(id))
        {
            return NotFound();
        }

        await _courseService.UpdateAsync(course);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Course>> DeleteCourse(int id)
    {
        var course = await _courseService.GetByIdAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        await _courseService.DeleteAsync(id);
        return NoContent();
    }
}