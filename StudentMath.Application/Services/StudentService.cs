using StudentMath.Application.Common;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;
using StudentMath.Application.ViewModels;
using StudentMath.Domain.Entities;

namespace StudentMath.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepo;

        public StudentService(IStudentRepository studentRepo)
        {
            _studentRepo = studentRepo;
        }

        public async Task<Result<StudentExamResultsViewModel>> GetStudentExamResultsAsync(Guid studentId)
        {
            var student = await _studentRepo.GetStudentWithExamsAsync(studentId);

            if (student is null)
            {
                return Result<StudentExamResultsViewModel>.Fail("Student record not found.");
            }

            var studentExamResult = MapStudentExam(student);

            return Result<StudentExamResultsViewModel>.Ok(studentExamResult);
        }

        private static StudentExamResultsViewModel MapStudentExam(Student student)
        {
            return new StudentExamResultsViewModel
            {
                StudentId = student.XmlId,
                StudentName = student.Name,
                Exams = student.Exams.Select(exam => new ExamResultViewModel
                {
                    Id = exam.Id,
                    XmlId = exam.XmlId,
                    ExamDate = exam.ExamDate,
                    Tasks = exam.Tasks.Select(t => new TaskResult
                    {
                        XmlId = t.XmlId,
                        Expression = t.Expression,
                        ExpectedResult = t.ExpectedResult,
                        CalculatedResult = t.CalculatedResult,
                        IsCorrect = t.IsCorrect
                    }).ToList()
                }).ToList()
            };
        }

        public async Task<Result<List<StudentDto>>> GetStudentsByTeacherAsync(Guid teacherId)
        {
            var students = await _studentRepo.GetStudentsByTeacherAsync(teacherId);

            var dtos = students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                TotalExams = s.Exams.Count,
                TotalTasks = s.Exams.SelectMany(e => e.Tasks).Count(),
                CorrectTasks = s.Exams.SelectMany(e => e.Tasks).Count(t => t.IsCorrect)
            }).ToList();

            return Result<List<StudentDto>>.Ok(dtos);
        }
    }
}