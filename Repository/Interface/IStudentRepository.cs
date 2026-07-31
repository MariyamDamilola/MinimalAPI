using MinimalAPISample.Models;

namespace MinimalAPISample.Repository.Interface;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task<Student> AddStudentAsync(Student student);
    Task UpdateStudentAsync(Student student);
    Task DeleteStudentAsync(Student student);
    Task<Student?> FindStudentByEmailAsync(string email);
}