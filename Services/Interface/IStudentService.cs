using MinimalAPISample.DTOs.Request.StudentRequestDto;
using MinimalAPISample.DTOs.Response;
using MinimalAPISample.Models;

namespace MinimalAPISample.Services.Interface;

public interface IStudentService
{
    Task<ApiResponse<StudentResponse>> CreateStudentAsync(CreateStudentRequest request);
    Task<ApiResponse<StudentResponse>> UpdateStudentAsync(int id ,UpdateStudentRequest request);
    Task<ApiResponse<bool>> DeleteStudentAsync(int id);
    Task<ApiResponse<StudentResponse>> GetStudentByIdAsync(int id);
    Task<ApiResponse<IEnumerable<StudentResponse>>> GetAllStudentsAsync();
    Task<ApiResponse<StudentResponse>> GetStudentByEmailAsync(string email);

}