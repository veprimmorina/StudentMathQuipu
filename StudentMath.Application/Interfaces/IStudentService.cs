using StudentMath.Application.Common;
using StudentMath.Application.DTO;
using StudentMath.Application.ViewModels;

namespace StudentMath.Application.Interfaces
{
    public interface IStudentService
    {
        Task<Result<List<StudentDto>>> GetStudentsByTeacherAsync(Guid teacherId);
        Task<Result<StudentExamResultsViewModel>> GetStudentExamResultsAsync(Guid studentId);
    }
}
