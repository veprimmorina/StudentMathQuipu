using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;

namespace StudentMath.Application.Services
{
    public class ExamGradingService : IExamGradingService
    {
        private readonly ITaskGradingService _taskGradingService;

        public ExamGradingService(ITaskGradingService taskGradingService)
        {
            _taskGradingService = taskGradingService;
        }

        public ExamResult GradeExam(Student student, Exam exam)
        {
            var result = new ExamResult
            {
                StudentId = student.Id.ToString(),
                ExamId = exam.Id.ToString()
            };

            foreach (var task in exam.Tasks)
            {
                result.TaskResults.Add(_taskGradingService.Grade(task).Value);
            }

            return result;
        }

        public decimal GradeTask(string expression)
        {
            return _taskGradingService.Evaluate(expression).Value;
        }
    }
}
