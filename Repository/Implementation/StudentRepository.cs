using Microsoft.EntityFrameworkCore;
using MinimalAPISample.Data;
using MinimalAPISample.Models;
using MinimalAPISample.Repository.Interface;

namespace MinimalAPISample.Repository.Implementation;

public class StudentRepository(AppDbContext dbContext) : IStudentRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    
    public async Task<IEnumerable<Student>> GetAllStudentsAsync()
    {
        return await _dbContext.Students.ToListAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _dbContext.Students.FirstOrDefaultAsync(x=>x.Id == id);
    }

    public async Task<Student> AddStudentAsync(Student student)
    {
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();
        return student;
    }

    public async Task UpdateStudentAsync(Student student)
    {
        _dbContext.Students.Update(student);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteStudentAsync(Student student)
    {
        _dbContext.Students.Remove(student);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Student?> FindStudentByEmailAsync(string email)
    {
        return await _dbContext.Students.FirstOrDefaultAsync(x => x.Email == email);
    }
}