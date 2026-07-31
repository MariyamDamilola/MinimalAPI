using Microsoft.EntityFrameworkCore;
using MinimalAPISample.Models;

namespace MinimalAPISample.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Configuration for teacher(unique email)
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Teacher>()
            .HasIndex(x => x.Email)
            .IsUnique();

        //Configuration for student(unique email)
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Student>()
            .HasIndex(x => x.Email)
            .IsUnique();
    }
}