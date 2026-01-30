using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface IExamGradingService
    {
        ExamResult GradeExam(Student student, Exam exam);
        decimal GradeTask(string expression, decimal expectedResult);
    }
}
