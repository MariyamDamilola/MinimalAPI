using Microsoft.EntityFrameworkCore;
using MinimalAPISample.Data;
using MinimalAPISample.Models;
using MinimalAPISample.Repository.Interface;

namespace MinimalAPISample.Repository.Implementation;

public class TeacherRepository(AppDbContext dbContext) : ITeacherRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<IEnumerable<Teacher>> GetAllTeachersAsync()
    {
        return await _dbContext.Teachers.ToListAsync();
    }

    public async Task<Teacher?> GetTeacherByIdAsync(int id)
    {
        return await _dbContext.Teachers.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Teacher> AddTeacherAsync(Teacher teacher)
    {
        _dbContext.Teachers.Add(teacher);
        await _dbContext.SaveChangesAsync();
        return teacher;
    }

    public async Task UpdateTeacherAsync(Teacher teacher)
    {
        _dbContext.Teachers.Update(teacher);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteTeacherAsync(Teacher teacher)
    {
        _dbContext.Teachers.Remove(teacher);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Teacher?> FindTeacherByEmailAsync(string email)
    {
        return await _dbContext.Teachers.FirstOrDefaultAsync(x => x.Email == email);
    }
}