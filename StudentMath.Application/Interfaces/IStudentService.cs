using StudentMath.Application.DTO;

namespace StudentMath.Application.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetStudentsByTeacherAsync(int teacherId);
    }
}
