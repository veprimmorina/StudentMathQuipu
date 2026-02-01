using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student?> GetStudentWithExamsAsync(int studentId);
        Task<List<Student>> GetStudentsByTeacherAsync(int teacherId);
    }
}
