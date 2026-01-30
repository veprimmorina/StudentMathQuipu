using Microsoft.EntityFrameworkCore;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Infrastructure.Data;

namespace StudentMath.Infrastructure.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(StudentMathDbContext context) : base(context) { }

        public async Task<Student?> GetStudentWithExamsAsync(int studentId)
        {
            return await _dbSet
                .Include(s => s.Exams)
                .ThenInclude(e => e.Tasks)
                .FirstOrDefaultAsync(s => s.Id == studentId);
        }
    }
}
