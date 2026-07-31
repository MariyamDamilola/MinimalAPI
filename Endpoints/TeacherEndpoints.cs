using FluentValidation;
using MinimalAPISample.DTOs.Request.TeacherRequestDto;
using MinimalAPISample.DTOs.Response;
using MinimalAPISample.DTOs.Response.TeacherResponseDto;
using MinimalAPISample.Services.Interface;

namespace MinimalAPISample.Endpoints;

public static class TeacherEndpoints
{
    public static void MapTeacherEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/teachers")
            .WithTags("Teachers");

        // Create teacher
        group.MapPost("/", async (CreateTeacherRequest request,
            IValidator<CreateTeacherRequest> validator, ITeacherService teacherService) =>
        {
            var validateResult = await validator.ValidateAsync(request);
            if (!validateResult.IsValid)
            {
                var errors = string.Join(" ", validateResult.Errors.Select(x => x.ErrorMessage));
                return Results.BadRequest(ApiResponse<TeacherResponse>.FailureResponse(errors));
            }

            var response = await teacherService.CreateTeacherAsync(request);
            return Results.Ok(response);
        });

        // Update teacher
        group.MapPut("/{id:int}", async (int id, UpdateTeacherRequest request,
            IValidator<UpdateTeacherRequest> validator, ITeacherService teacherService) =>
        {
            var validateResult = await validator.ValidateAsync(request);
            if (!validateResult.IsValid)
            {
                var errors = string.Join(" ", validateResult.Errors.Select(x => x.ErrorMessage));
                return Results.BadRequest(ApiResponse<TeacherResponse>.FailureResponse(errors));
            }

            var response = await teacherService.UpdateTeacherAsync(id, request);
            return Results.Ok(response);
        });

        // Get all teachers
        group.MapGet("/", async (ITeacherService teacherService) =>
        {
            var response = await teacherService.GetAllTeachersAsync();
            return Results.Ok(response);
        });

        // Get teacher by ID
        group.MapGet("/{id:int}", async (int id, ITeacherService teacherService) =>
        {
            var response = await teacherService.GetTeacherByIdAsync(id);
            if (!response.Success)
            {
                return Results.NotFound(response);
            }
            return Results.Ok(response);
        });

        // Get teacher by Email
        group.MapGet("/email/{email}", async (string email, ITeacherService teacherService) =>
        {
            var response = await teacherService.GetTeacherByEmailAsync(email);
            if (!response.Success)
            {
                return Results.NotFound(response);
            }
            return Results.Ok(response);
        });

        // Delete teacher
        group.MapDelete("/{id:int}", async (int id, ITeacherService teacherService) =>
        {
            var response = await teacherService.DeleteTeacherAsync(id);
            if (!response.Success)
            {
                return Results.NotFound(response);
            }
            return Results.Ok(response);
        });
    }
}