using Microsoft.EntityFrameworkCore;
using StudentMath.Domain.Entities;

namespace StudentMath.Infrastructure.Data
{
    public class StudentMathDbContext : DbContext
    {
        public StudentMathDbContext(DbContextOptions<StudentMathDbContext> options) : base(options)
        {
        }

        public DbSet<Teacher> Teachers { get; set; } = default!;
        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<Exam> Exams { get; set; } = default!;
        public DbSet<TaskResult> Tasks { get; set; } = default!;
    }
}
