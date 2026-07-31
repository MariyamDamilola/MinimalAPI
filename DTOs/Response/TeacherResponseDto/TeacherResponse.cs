namespace MinimalAPISample.DTOs.Response.TeacherResponseDto;

public class TeacherResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Subject { get; set; }
    public DateTime CreatedAt { get; set; }
}