using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;

namespace StudentMath.Application.Services
{
    public class ExamGradingService : IExamGradingService
    {
        private readonly IMathEvaluator _mathEvaluator;

        public ExamGradingService(IMathEvaluator mathEvaluator)
        {
            _mathEvaluator = mathEvaluator;
        }

        public ExamResult GradeExam(Student student, Exam exam)
        {
            var examResult = new ExamResult
            {
                StudentId = student.Id,
                ExamId = exam.Id
            };

            foreach (var task in exam.Tasks)
            {
                var calculatedResult = _mathEvaluator.Evaluate(task.Expression);

                examResult.TaskResults.Add(new TaskResult
                {
                    TaskId = task.Id,
                    Expression = task.Expression,
                    ExpectedResult = task.ExpectedResult,
                    CalculatedResult = calculatedResult,
                    IsCorrect = calculatedResult == task.ExpectedResult
                });
            }

            return examResult;
        }
    }
}
