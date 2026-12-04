using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GameApi.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<Teacher> _teacherHasher = new();
    private readonly PasswordHasher<Student> _studentHasher = new();

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task SeedAsync()
    {
        if (await _db.Teachers.AnyAsync()) return;

        // 2 Teachers
        var t1 = new Teacher { Msgv = "GV01", FullName = "Nguyễn Văn Giảng", Email = "gv01@fpt.edu.vn" };
        t1.PasswordHash = _teacherHasher.HashPassword(t1, "Abc@123");
        var t2 = new Teacher { Msgv = "GV02", FullName = "Trần Thị Dạy", Email = "gv02@fpt.edu.vn" };
        t2.PasswordHash = _teacherHasher.HashPassword(t2, "Abc@123");
        _db.Teachers.AddRange(t1, t2);
        await _db.SaveChangesAsync();

        // 3 Classes
        var c1 = new ClassModel { ClassCode = "WD18301", ClassName = "Lập trình Web 1", TeacherId = t1.TeacherId };
        var c2 = new ClassModel { ClassCode = "WD18302", ClassName = "Lập trình Web 2", TeacherId = t1.TeacherId };
        var c3 = new ClassModel { ClassCode = "MO18301", ClassName = "Mobile Development", TeacherId = t2.TeacherId };
        _db.Classes.AddRange(c1, c2, c3);
        await _db.SaveChangesAsync();

        // 10 Students
        for (int i = 1; i <= 10; i++)
        {
            var student = new Student
            {
                Mssv = $"PS{i:00000}",
                FullName = $"Sinh Viên {i}",
                DateOfBirth = new DateTime(2004, 1, 1),
                Email = $"ps{i:00000}@fpt.edu.vn",
                ClassId = i <= 4 ? c1.ClassId : (i <= 7 ? c2.ClassId : c3.ClassId)
            };
            student.PasswordHash = _studentHasher.HashPassword(student, "Abc@123");
            _db.Students.Add(student);
        }
        await _db.SaveChangesAsync();
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var teacher = await _db.Teachers.SingleOrDefaultAsync(t => t.Msgv == request.Username);
        if (teacher is not null)
        {
            var res = _teacherHasher.VerifyHashedPassword(teacher, teacher.PasswordHash, request.Password);
            if (res != PasswordVerificationResult.Failed)
            {
                return new LoginResponse(CreateToken(teacher.TeacherId.ToString(), teacher.Msgv, "Teacher"), teacher.Msgv, "Teacher");
            }
        }

        var student = await _db.Students.SingleOrDefaultAsync(s => s.Mssv == request.Username);
        if (student is not null)
        {
            var res = _studentHasher.VerifyHashedPassword(student, student.PasswordHash, request.Password);
            if (res != PasswordVerificationResult.Failed)
            {
                return new LoginResponse(CreateToken(student.StudentId.ToString(), student.Mssv, "Student"), student.Mssv, "Student");
            }
        }

        return null;
    }

    private string CreateToken(string id, string username, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, id),
            new(ClaimTypes.Name, username),
            new(ClaimTypes.Role, role)
        ];
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
