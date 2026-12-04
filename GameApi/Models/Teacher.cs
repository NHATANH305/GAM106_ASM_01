namespace GameApi.Models;

public class Teacher
{
    public int TeacherId { get; set; }
    public string Msgv { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public ICollection<ClassModel> Classes { get; set; } = new List<ClassModel>();
}
