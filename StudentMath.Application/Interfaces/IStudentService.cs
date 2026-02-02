using StudentMath.Application.DTO;
using StudentMath.Application.ViewModels;

namespace StudentMath.Application.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetStudentsByTeacherAsync(Guid teacherId);
        Task<StudentExamResultsViewModel> GetStudentExamResultsAsync(Guid studentId);
    }
}
