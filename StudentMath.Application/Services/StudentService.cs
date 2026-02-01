using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;

namespace StudentMath.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepo;

        public StudentService(IStudentRepository studentRepo)
        {
            _studentRepo = studentRepo;
        }

        public async Task<List<StudentDto>> GetStudentsByTeacherAsync(Guid teacherId)
        {
            var students = await _studentRepo.GetStudentsByTeacherAsync(teacherId);

            return students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                TotalExams = s.Exams.Count,
                TotalTasks = s.Exams.SelectMany(e => e.Tasks).Count(),
                CorrectTasks = s.Exams.SelectMany(e => e.Tasks).Count(t => t.IsCorrect)
            }).ToList();
        }
    }
}
