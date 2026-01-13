using WebAppCleanArch.Domain.Entities;
using WebAppCleanArch.Domain.Interfaces;

namespace WebAppCleanArch.Application.Services;

public class CourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<IEnumerable<Course>> GetAllAsync(string searchString)
    {
        return await _courseRepository.GetAllAsync(searchString);
    }

    public async Task<Course> GetByIdAsync(int id)
    {
        return await _courseRepository.GetByIdAsync(id);
    }

    public async Task<Course> AddAsync(Course course)
    {
        return await _courseRepository.AddAsync(course);
    }

    public async Task UpdateAsync(Course course)
    {
        await _courseRepository.UpdateAsync(course);
    }

    public async Task DeleteAsync(int id)
    {
        await _courseRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _courseRepository.ExistsAsync(id);
    }
}