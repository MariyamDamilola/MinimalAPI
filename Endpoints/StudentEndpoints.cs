using FluentValidation;
using MinimalAPISample.DTOs.Request.StudentRequestDto;
using MinimalAPISample.DTOs.Response;
using MinimalAPISample.Services.Interface;

namespace MinimalAPISample.Endpoints;

public static class StudentEndpoints
{
    public static void MapStudentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/students")
            .WithTags("Students");
       
        
        //Create student
        group.MapPost("/", async (CreateStudentRequest request,
            IValidator<CreateStudentRequest> validator, IStudentService studentService) =>
        {
            var validateResult = await validator.ValidateAsync(request);
            if (!validateResult.IsValid)
            {
                var errors  =string.Join(" ",validateResult.Errors.Select(x => x.ErrorMessage));
                return Results.BadRequest(ApiResponse<StudentResponse>.FailureResponse(errors));
            }
          
            var response = await studentService.CreateStudentAsync(request);
            return Results.Ok(response);
          
        });
        
       // Update student
        group.MapPut("/{id:int}", async (int id, UpdateStudentRequest request,
            IValidator<UpdateStudentRequest> validator, IStudentService studentService) =>
        {
            var validateResult = await validator.ValidateAsync(request);
            if (!validateResult.IsValid)
            {
                var errors = string.Join(" ", validateResult.Errors.Select(x => x.ErrorMessage));
                return Results.BadRequest(ApiResponse<StudentResponse>.FailureResponse(errors));
            }

            var response = await studentService.UpdateStudentAsync(id, request);
            return Results.Ok(response);
        });

        // Get all students
        group.MapGet("/", async (IStudentService studentService) =>
        {
            var response = await studentService.GetAllStudentsAsync();
            return Results.Ok(response);
        });

        // Get student by ID
        group.MapGet("/{id:int}", async (int id, IStudentService studentService) =>
        {
            var response = await studentService.GetStudentByIdAsync(id);
            if (!response.Success)
            {
                return Results.NotFound(response);
            }
            return Results.Ok(response);
        });

        // Get student by Email
        group.MapGet("/email/{email}", async (string email, IStudentService studentService) =>
        {
            var response = await studentService.GetStudentByEmailAsync(email);
            if (!response.Success)
            {
                return Results.NotFound(response);
            }
            return Results.Ok(response);
        });

        // Delete student
        group.MapDelete("/{id:int}", async (int id, IStudentService studentService) =>
        {
            var response = await studentService.DeleteStudentAsync(id);
            if (!response.Success)
            {
                return Results.NotFound(response);
            }
            return Results.Ok(response);
        });
    }
}