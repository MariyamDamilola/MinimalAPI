using MinimalAPISample.DTOs.Request.TeacherRequestDto;
using MinimalAPISample.DTOs.Response;
using MinimalAPISample.DTOs.Response.TeacherResponseDto;
using MinimalAPISample.Models;
using MinimalAPISample.Repository.Interface;
using MinimalAPISample.Services.Interface;

namespace MinimalAPISample.Services.Implementation;

public class TeacherService(ITeacherRepository repository, ILogger<TeacherService> logger) 
    : ITeacherService
{
    private readonly ITeacherRepository _repository = repository;
    private readonly ILogger<TeacherService> _logger = logger;
    
    public async Task<ApiResponse<TeacherResponse>> CreateTeacherAsync(CreateTeacherRequest request)
    {
        try
        {
            var existingTeacher = await _repository.FindTeacherByEmailAsync(request.Email);
            if (existingTeacher != null)
            {
                return ApiResponse<TeacherResponse>.FailureResponse($"Email {request.Email} is already registered");
            }

            var newTeacher = new Teacher()
            {
                Name = request.Name,
                Email = request.Email,
                Subject = request.Subject,
                CreatedAt = DateTime.UtcNow
            };

            var createdTeacher = await _repository.AddTeacherAsync(newTeacher);
            var response = MapToResponse(createdTeacher);
            return ApiResponse<TeacherResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating teacher with email: {Email}", request.Email);
            return ApiResponse<TeacherResponse>.FailureResponse($"An error occurred while adding teacher: {ex.Message}");
        }
    }

    public async Task<ApiResponse<TeacherResponse>> UpdateTeacherAsync(int id, UpdateTeacherRequest request)
    {
        try
        {
            var teacher = await _repository.GetTeacherByIdAsync(id);
            if (teacher == null)
            {
                return ApiResponse<TeacherResponse>.FailureResponse($"Teacher with ID {id} not found");
            }

            var checkEmailExist = await _repository.FindTeacherByEmailAsync(request.Email);
            if (checkEmailExist != null && checkEmailExist.Id != id)
            {
                return ApiResponse<TeacherResponse>.FailureResponse($"Email {request.Email} is already registered to another teacher");
            }

            teacher.Name = request.Name;
            teacher.Email = request.Email;
            teacher.Subject = request.Subject;

            await _repository.UpdateTeacherAsync(teacher);
            var response = MapToResponse(teacher);
            return ApiResponse<TeacherResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating teacher with ID: {Id}", id);
            return ApiResponse<TeacherResponse>.FailureResponse($"An error occurred while updating teacher: {ex.Message}");
        }
    }

    public async Task<ApiResponse<bool>> DeleteTeacherAsync(int id)
    {
        try
        {
            var teacher = await _repository.GetTeacherByIdAsync(id);
            if (teacher == null)
            {
                return ApiResponse<bool>.FailureResponse($"Teacher with ID {id} not found");
            }

            await _repository.DeleteTeacherAsync(teacher);
            return ApiResponse<bool>.SuccessResponse(true, $"Teacher with ID {id} has been deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting teacher with ID: {Id}", id);
            return ApiResponse<bool>.FailureResponse($"An error occurred while deleting teacher: {ex.Message}");
        }
    }

    public async Task<ApiResponse<TeacherResponse>> GetTeacherByIdAsync(int id)
    {
        try
        {
            var teacher = await _repository.GetTeacherByIdAsync(id);
            if (teacher == null)
            {
                return ApiResponse<TeacherResponse>.FailureResponse($"Teacher with ID {id} not found");
            }

            var response = MapToResponse(teacher);
            return ApiResponse<TeacherResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving teacher with ID: {Id}", id);
            return ApiResponse<TeacherResponse>.FailureResponse($"An error occurred while fetching teacher: {ex.Message}");
        }
    }

    public async Task<ApiResponse<IEnumerable<TeacherResponse>>> GetAllTeachersAsync()
    {
        try
        {
            var teachers = await _repository.GetAllTeachersAsync();
            var response = teachers.Select(MapToResponse);
            return ApiResponse<IEnumerable<TeacherResponse>>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving all teachers");
            return ApiResponse<IEnumerable<TeacherResponse>>.FailureResponse($"An error occurred while fetching all teachers: {ex.Message}");
        }
    }

    public async Task<ApiResponse<TeacherResponse>> GetTeacherByEmailAsync(string email)
    {
        try
        {
            var teacher = await _repository.FindTeacherByEmailAsync(email);
            if (teacher == null)
            {
                return ApiResponse<TeacherResponse>.FailureResponse($"Teacher with email {email} not found");
            }

            var response = MapToResponse(teacher);
            return ApiResponse<TeacherResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving teacher with email: {Email}", email);
            return ApiResponse<TeacherResponse>.FailureResponse($"An error occurred while fetching teacher by email: {ex.Message}");
        }
    }

    private static TeacherResponse MapToResponse(Teacher teacher)
    {
        return new TeacherResponse()
        {
            Id = teacher.Id,
            Name = teacher.Name,
            Email = teacher.Email,
            Subject = teacher.Subject,
            CreatedAt = teacher.CreatedAt
        };
    }
}