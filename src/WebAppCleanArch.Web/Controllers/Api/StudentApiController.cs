using Microsoft.AspNetCore.Mvc;
using WebAppCleanArch.Application.Services;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Web.Controllers.Api;

[ApiVersion("1.0")]
[Route("api/[controller]")]
[ApiController]
public class StudentApiController : ControllerBase
{
    private readonly StudentService _studentService;

    public StudentApiController(StudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents([FromQuery] string? searchString = null)
    {
        var students = await _studentService.GetAllAsync(searchString);
        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudentById(int id)
    {
        var student = await _studentService.GetByIdAsync(id);

        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> CreateStudent(Student student)
    {
        var newStudent = await _studentService.AddAsync(student);
        return CreatedAtAction(nameof(GetStudentById), new { id = newStudent.Id, version = "1.0" }, newStudent);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Student>> UpdateStudent(int id, Student student)
    {
        if (id != student.Id)
        {
            return BadRequest();
        }

        if (!await _studentService.ExistsAsync(id))
        {
            return NotFound();
        }

        await _studentService.UpdateAsync(student);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Student>> DeleteStudent(int id)
    {
        var student = await _studentService.GetByIdAsync(id);

        if (student == null)
        {
            return NotFound();
        }

        await _studentService.DeleteAsync(id);
        return NoContent();
    }
}