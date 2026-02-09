using Microsoft.EntityFrameworkCore;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Infrastructure.Data;

namespace StudentMath.Infrastructure.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(StudentMathDbContext context) : base(context) { }

        public async Task<Student?> GetStudentWithExamsAsync(Guid studentId)
        {
            return await _dbSet
                .Include(s => s.Exams)
                    .ThenInclude(e => e.Tasks)
                .OrderByDescending(s => s.XmlId)
                .FirstOrDefaultAsync(s => s.Id == studentId);
        }

        public async Task<List<Student>> GetStudentsByTeacherAsync(Guid teacherId)
        {
            return await _context.Students
                .Where(s => s.TeacherId == teacherId)
                .Include(s => s.Exams)
                    .ThenInclude(e => e.Tasks)
                .OrderByDescending(s => s.XmlId)
                .ToListAsync();
        }

        public async Task<List<Student>> GetByXmlIdsAsync(List<int> xmlIds)
        {
            return await _dbSet
                .Where(x => xmlIds.Contains(x.XmlId))
                .ToListAsync();
        }
    }
}
