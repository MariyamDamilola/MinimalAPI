using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MinimalAPISample.Data;
using MinimalAPISample.Repository.Implementation;
using MinimalAPISample.Repository.Interface;
using MinimalAPISample.Services.Implementation;
using MinimalAPISample.Services.Interface;
using MinimalAPISample.Validators;

namespace MinimalAPISample.Extensions;

public static class ServiceExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register EF code for SqlServer 
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlDatabaseConnection")));

        //Register Repositories 
        services.AddScoped<ITeacherRepository, TeacherRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();

        //Register Services
        services.AddScoped<ITeacherService, TeacherService>();
        services.AddScoped<IStudentService, StudentService>();

        //Register FluentValidation

        services.AddValidatorsFromAssemblyContaining<CreateTeacherRequestValidation>();

        return services;


    }
}