using MinimalAPISample.DTOs.Request.StudentRequestDto;
using MinimalAPISample.DTOs.Response;
using MinimalAPISample.Models;
using MinimalAPISample.Repository.Interface;
using MinimalAPISample.Services.Interface;

namespace MinimalAPISample.Services.Implementation;

public class StudentService(IStudentRepository repository, ILogger<StudentService> logger)
    : IStudentService
{
    private readonly IStudentRepository _repository = repository;
    private readonly ILogger<StudentService> _logger = logger;
  public async Task<ApiResponse<StudentResponse>> CreateStudentAsync(CreateStudentRequest student)
    {
        try
        {
            // Verify email uniqueness 
            var existingStudent = await _repository.FindStudentByEmailAsync(student.Email);
            if (existingStudent != null)
            {
                return ApiResponse<StudentResponse>.FailureResponse($"Email {student.Email} is already registered");
            }

            var newStudent = new Student()
            {
                Name = student.Name,
                Email = student.Email,
                Level = student.Level,
                CreatedAt = DateTime.UtcNow
            };

            var createdStudent = await _repository.AddStudentAsync(newStudent);
            var response = MapToResponse(createdStudent);
            return ApiResponse<StudentResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating student with email: {Email}", student.Email);
            return ApiResponse<StudentResponse>.FailureResponse($"An error occurred while adding student: {ex.Message}");
        }
    }

    public async Task<ApiResponse<StudentResponse>> UpdateStudentAsync(int id, UpdateStudentRequest request)
    {
        try
        {
            var student = await _repository.GetStudentByIdAsync(id);
            if (student == null)
            {
                return ApiResponse<StudentResponse>.FailureResponse($"Student with ID {id} not found");
            }

            var checkEmailExist = await _repository.FindStudentByEmailAsync(request.Email);
            if (checkEmailExist != null && checkEmailExist.Id != id)
            {
                return ApiResponse<StudentResponse>.FailureResponse($"Email {request.Email} is already registered to another student");
            }

            // Update entity properties
            student.Name = request.Name;
            student.Email = request.Email;
            student.Level = request.Level;

            await _repository.UpdateStudentAsync(student);
            var response = MapToResponse(student);
            return ApiResponse<StudentResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating student with ID: {Id}", id);
            return ApiResponse<StudentResponse>.FailureResponse($"An error occurred while updating student: {ex.Message}");
        }
    }

    public async Task<ApiResponse<bool>> DeleteStudentAsync(int id)
    {
        try
        {
            var student = await _repository.GetStudentByIdAsync(id);
            if (student == null)
            {
                return ApiResponse<bool>.FailureResponse($"Student with ID {id} not found");
            }

            await _repository.DeleteStudentAsync(student);
            return ApiResponse<bool>.SuccessResponse(true, $"Student with ID {id} has been deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting student with ID: {Id}", id);
            return ApiResponse<bool>.FailureResponse($"An error occurred while deleting student: {ex.Message}");
        }
    }

    public async Task<ApiResponse<StudentResponse>> GetStudentByIdAsync(int id)
    {
        try
        {
            var student = await _repository.GetStudentByIdAsync(id);
            if (student == null)
            {
                return ApiResponse<StudentResponse>.FailureResponse($"Student with ID {id} not found");
            }

            var response = MapToResponse(student);
            return ApiResponse<StudentResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving student with ID: {Id}", id);
            return ApiResponse<StudentResponse>.FailureResponse($"An error occurred while fetching student: {ex.Message}");
        }
    }

    public async Task<ApiResponse<IEnumerable<StudentResponse>>> GetAllStudentsAsync()
    {
        try
        {
            var students = await _repository.GetAllStudentsAsync();
            var response = students.Select(MapToResponse);
            return ApiResponse<IEnumerable<StudentResponse>>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving all students");
            return ApiResponse<IEnumerable<StudentResponse>>.FailureResponse($"An error occurred while fetching all students: {ex.Message}");
        }
    }

    public async Task<ApiResponse<StudentResponse>> GetStudentByEmailAsync(string email)
    {
        try
        {
            var student = await _repository.FindStudentByEmailAsync(email);
            if (student == null)
            {
                return ApiResponse<StudentResponse>.FailureResponse($"Student with email {email} not found");
            }

            var response = MapToResponse(student);
            return ApiResponse<StudentResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving student with email: {Email}", email);
            return ApiResponse<StudentResponse>.FailureResponse($"An error occurred while fetching student by email: {ex.Message}");
        }
    }

    private static StudentResponse MapToResponse(Student student)
    {
        return new StudentResponse()
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Level = student.Level,
            CreatedAt = student.CreatedAt,
        };
    }
}