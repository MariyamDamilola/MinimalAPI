namespace MinimalAPISample.DTOs.Response;

public class StudentResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Level { get; set; }
    public DateTime CreatedAt { get; set; }
}