using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Domain.Interfaces;

public interface IStudentRepository
{
    Task <IEnumerable<Student>> GetAllAsync(string searchString);
    Task<Student> GetByIdAsync(int id);
    Task<Student> AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
