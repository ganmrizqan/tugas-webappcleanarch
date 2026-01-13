using System.Text.Json.Serialization;

namespace WebAppCleanArch.Domain.Entities;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int StudentId { get; set; }

    [JsonIgnore]
    public Student Student { get; set; }
}