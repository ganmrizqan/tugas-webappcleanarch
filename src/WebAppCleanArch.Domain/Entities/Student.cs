using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebAppCleanArch.Domain.Entities;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; } = 0;

    [ValidateNever]
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}