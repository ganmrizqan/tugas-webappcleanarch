using Microsoft.AspNetCore.Mvc;
using WebAppCleanArch.Application.Services;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Web.Controllers.Api;

[ApiVersion("2.0")]
[Route("api/[controller]")]
[ApiController]
public class StudentApiV2Controller : ControllerBase
{
    private readonly StudentService _studentService;

    public StudentApiV2Controller(StudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents([FromQuery] string? searchString = null)
    {
        var students = await _studentService.GetAllAsync(searchString);

        var response = new
        {
            Status = "Success",
            Data = students,
            TotalCount = students.Count(),
            ServerTime = DateTime.Now
        };
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudentByIdV2(int id)
    {
        var student = await _studentService.GetByIdAsync(id);

        if (student == null)
        {
            return NotFound(new
            {
                Status = "Failed",
                Message = $"Student with ID {id} not found"
            });
        }

        return Ok(new
        {
            Status = "Success",
            Message = "Student retrieved successfully",
            Data = student
        });
    }

    [HttpPost]
    public async Task<ActionResult<Student>> CreateStudentV2(Student student)
    {
        var newStudent = await _studentService.AddAsync(student);
        return CreatedAtAction(nameof(GetStudentByIdV2), new { id = newStudent.Id, version = "2.0" }, new
        {
            Status = "Success",
            Message = "Student created successfully",
            Data = newStudent
        });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Student>> UpdateStudentV2(int id, Student student)
    {
        if (id != student.Id)
        {
            return BadRequest(new
            {
                Status = "Failed",
                Message = "ID mismatch"
            });
        }

        if (!await _studentService.ExistsAsync(id))
        {
            return NotFound(new
            {
                Status = "Failed",
                Message = $"Student with ID {id} not found"
            });
        }

        await _studentService.UpdateAsync(student);
        return Ok(new
        {
            Status = "Success",
            Message = "Student updated successfully",
            Data = student
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Student>> DeleteStudentV2(int id)
    {
        var student = await _studentService.GetByIdAsync(id);

        if (student == null)
        {
            return NotFound(new
            {
                Status = "Failed",
                Message = $"Student with ID {id} not found"
            });
        }

        await _studentService.DeleteAsync(id);
        return Ok(new
        {
            Status = "Success",
            Message = "Student deleted successfully"
        });
    }
}