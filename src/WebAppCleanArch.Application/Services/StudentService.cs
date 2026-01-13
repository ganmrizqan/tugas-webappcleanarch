using WebAppCleanArch.Domain.Entities;
using WebAppCleanArch.Domain.Interfaces;

namespace WebAppCleanArch.Application.Services;

public class StudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<IEnumerable<Student>> GetAllAsync(string searchString)
    {
        return await _studentRepository.GetAllAsync(searchString);
    }

    public async Task<Student> GetByIdAsync(int id)
    {
        return await _studentRepository.GetByIdAsync(id);
    }

    // public Task<Student> AddAsync(Student student)
    //     => _studentRepository.AddAsync(student);

    public async Task<Student> AddAsync(Student student)
    {
        return await _studentRepository.AddAsync(student);
    }

    public async Task UpdateAsync(Student student)
    {
        await _studentRepository.UpdateAsync(student);
    }

    public async Task DeleteAsync(int id)
    {
        await _studentRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _studentRepository.ExistsAsync(id);
    }
}