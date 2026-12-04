using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<ClassModel> Classes => Set<ClassModel>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(t => t.TeacherId);
            entity.Property(t => t.Msgv).HasMaxLength(10).IsRequired();
            entity.Property(t => t.FullName).HasMaxLength(100).IsRequired();
            entity.Property(t => t.Email).HasMaxLength(100).IsRequired();
            entity.Property(t => t.PasswordHash).HasMaxLength(255).IsRequired();
            entity.HasIndex(t => t.Msgv).IsUnique();
        });

        modelBuilder.Entity<ClassModel>(entity =>
        {
            entity.HasKey(c => c.ClassId);
            entity.Property(c => c.ClassCode).HasMaxLength(20).IsRequired();
            entity.Property(c => c.ClassName).HasMaxLength(100).IsRequired();
            entity.HasIndex(c => c.ClassCode).IsUnique();

            entity.HasOne(c => c.Teacher)
                  .WithMany(t => t.Classes)
                  .HasForeignKey(c => c.TeacherId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(s => s.StudentId);
            entity.Property(s => s.Mssv).HasMaxLength(10).IsRequired();
            entity.Property(s => s.FullName).HasMaxLength(100).IsRequired();
            entity.Property(s => s.Email).HasMaxLength(100).IsRequired();
            entity.Property(s => s.PasswordHash).HasMaxLength(255).IsRequired();
            entity.Property(s => s.DateOfBirth).IsRequired();
            entity.HasIndex(s => s.Mssv).IsUnique();

            entity.HasOne(s => s.Class)
                  .WithMany(c => c.Students)
                  .HasForeignKey(s => s.ClassId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
