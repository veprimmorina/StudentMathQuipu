using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student?> GetStudentWithExamsAsync(Guid studentId);
        Task<List<Student>> GetStudentsByTeacherAsync(Guid teacherId);
        Task<List<Student>> GetByXmlIdsAsync(List<int> xmlIds);
    }
}
