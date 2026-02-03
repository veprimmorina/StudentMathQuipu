using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Domain.Exceptions;

namespace StudentMath.Application.Services
{
    public class TaskGradingService : ITaskGradingService
    {
        private readonly IMathEvaluator _mathEvaluator;

        public TaskGradingService(IMathEvaluator mathEvaluator)
        {
            _mathEvaluator = mathEvaluator;
        }

        public TaskResult Grade(TaskResult task)
        {
            if (string.IsNullOrWhiteSpace(task.Expression))
            {
                throw new DomainValidationException("Task expression cannot be empty.");
            }

            var calculated = _mathEvaluator.Evaluate(task.Expression);

            return new TaskResult
            {
                TaskId = task.Id.ToString(),
                Expression = task.Expression,
                ExpectedResult = task.ExpectedResult,
                CalculatedResult = calculated,
                IsCorrect = calculated == task.ExpectedResult
            };
        }

        public decimal Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                throw new DomainValidationException("Expression cannot be empty.");
            }

            return _mathEvaluator.Evaluate(expression);
        }
    }
}
