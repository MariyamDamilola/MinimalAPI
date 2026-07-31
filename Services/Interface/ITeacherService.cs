using MinimalAPISample.DTOs.Request.TeacherRequestDto;
using MinimalAPISample.DTOs.Response;
using MinimalAPISample.DTOs.Response.TeacherResponseDto;
using MinimalAPISample.Models;

namespace MinimalAPISample.Services.Interface;

public interface ITeacherService
{
    Task<ApiResponse<TeacherResponse>> CreateTeacherAsync(CreateTeacherRequest request);
    Task<ApiResponse<TeacherResponse>> UpdateTeacherAsync(int id, UpdateTeacherRequest request);
    Task<ApiResponse<bool>> DeleteTeacherAsync(int id);
    Task<ApiResponse<TeacherResponse>> GetTeacherByIdAsync(int id);
    Task<ApiResponse<IEnumerable<TeacherResponse>>> GetAllTeachersAsync();
    Task<ApiResponse<TeacherResponse>> GetTeacherByEmailAsync(string email);
}