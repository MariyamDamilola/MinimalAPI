namespace MinimalAPISample.DTOs.Request.TeacherRequestDto;

public class CreateTeacherRequest
{
    public string Name { get; set; }
    
    public string Email { get; set; }
    
    public string Subject { get; set; }
}