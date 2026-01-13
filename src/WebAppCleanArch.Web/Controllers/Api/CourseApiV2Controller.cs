using Microsoft.AspNetCore.Mvc;
using WebAppCleanArch.Application.Services;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Web.Controllers.Api;

[ApiVersion("2.0")]
[Route("api/[controller]")]
[ApiController]
public class CourseApiV2Controller : ControllerBase
{
    private readonly CourseService _courseService;

    public CourseApiV2Controller(CourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses([FromQuery] string? searchString = null)
    {
        var courses = await _courseService.GetAllAsync(searchString);

        var response = new
        {
            Status = "Success",
            Data = courses,
            TotalCount = courses.Count(),
            ServerTime = DateTime.Now
        };

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Course>> GetCourseByIdV2(int id)
    {
        var course = await _courseService.GetByIdAsync(id);

        if (course == null)
        {
            return NotFound(new
            {
                Status = "Failed",
                Message = $"Course with ID {id} not found"
            });
        }

        return Ok(new
        {
            Status = "Success",
            Message = "Course retrieved successfully",
            Data = course
        });
    }

    [HttpPost]
    public async Task<ActionResult<Course>> CreateCourseV2(Course course)
    {
        var newCourse = await _courseService.AddAsync(course);
        return CreatedAtAction(nameof(GetCourseByIdV2), new { id = newCourse.Id, version = "2.0" }, new
        {
            Status = "Success",
            Message = "Course created successfully",
            Data = newCourse
        });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Course>> UpdateCourseV2(int id, Course course)
    {
        if (id != course.Id)
        {
            return BadRequest(new
            {
                Status = "Failed",
                Message = "ID mismatch"
            });
        }

        if (!await _courseService.ExistsAsync(id))
        {
            return NotFound(new
            {
                Status = "Failed",
                Message = $"Course with ID {id} not found"
            });
        }

        await _courseService.UpdateAsync(course);
        return Ok(new
        {
            Status = "Success",
            Message = "Course updated successfully",
            Data = course
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Course>> DeleteCourseV2(int id)
    {
        var course = await _courseService.GetByIdAsync(id);

        if (course == null)
        {
            return NotFound(new
            {
                Status = "Failed",
                Message = $"Course with ID {id} not found"
            });
        }

        await _courseService.DeleteAsync(id);
        return Ok(new
        {
            Status = "Success",
            Message = "Course Deleted successfully"
        });
    }
}