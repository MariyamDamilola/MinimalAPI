using MinimalAPISample.Models;

namespace MinimalAPISample.Repository.Interface;

public interface ITeacherRepository
{
    Task<IEnumerable<Teacher>> GetAllTeachersAsync();
    Task<Teacher?> GetTeacherByIdAsync(int id);
    Task<Teacher> AddTeacherAsync(Teacher teacher);
    Task  UpdateTeacherAsync(Teacher teacher);
    Task  DeleteTeacherAsync(Teacher id);
    Task<Teacher?> FindTeacherByEmailAsync(string email);
}