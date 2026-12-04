namespace GameApi.Models;

public class Student
{
    public int StudentId { get; set; }
    public string Mssv { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public ClassModel? Class { get; set; }
}
