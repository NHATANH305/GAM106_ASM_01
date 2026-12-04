using GameApi.Data;
using GameApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public class ManagementService
{
    private readonly AppDbContext _db;

    public ManagementService(AppDbContext db) => _db = db;

    public async Task<object> GetMeAsync(string role, int id)
    {
        if (role == "Teacher")
        {
            var t = await _db.Teachers.FindAsync(id);
            return new { t.TeacherId, t.Msgv, t.FullName, t.Email };
        }
        else
        {
            var s = await _db.Students.Include(x => x.Class).ThenInclude(c => c!.Teacher).SingleOrDefaultAsync(x => x.StudentId == id);
            return new { s.StudentId, s.Mssv, s.FullName, s.Email, s.DateOfBirth, s.ClassId, ClassName = s.Class?.ClassName, TeacherName = s.Class?.Teacher?.FullName };
        }
    }
}
