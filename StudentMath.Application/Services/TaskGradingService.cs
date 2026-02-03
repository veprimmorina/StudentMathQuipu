using StudentMath.Application.Common;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Domain.Exceptions;

namespace StudentMath.Application.Services
{
    public class TaskGradingService : ITaskGradingService
    {
        private readonly IMathEvaluatorService _mathEvaluator;

        public TaskGradingService(IMathEvaluatorService mathEvaluator)
        {
            _mathEvaluator = mathEvaluator;
        }

        public Result<TaskResult> Grade(TaskResult task)
        {
            if (task == null)
            {
                return Result<TaskResult>.Fail("Task cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(task.Expression))
            {
                return Result<TaskResult>.Fail("Task expression cannot be empty.");
            }

            decimal calculated;
            try
            {
                calculated = _mathEvaluator.Evaluate(task.Expression);
            }
            catch (DomainValidationException ex)
            {
                return Result<TaskResult>.Fail("Failed to evaluate expression: " + ex.Message);
            }

            var result = new TaskResult
            {
                XmlId = task.XmlId,
                Expression = task.Expression,
                ExpectedResult = task.ExpectedResult,
                CalculatedResult = calculated,
                IsCorrect = calculated == task.ExpectedResult
            };

            return Result<TaskResult>.Ok(result);
        }

        public Result<decimal> Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return Result<decimal>.Fail("Expression cannot be empty.");
            }

            try
            {
                var value = _mathEvaluator.Evaluate(expression);
                return Result<decimal>.Ok(value);
            }
            catch (DomainValidationException ex)
            {
                return Result<decimal>.Fail("Failed to evaluate expression: " + ex.Message);
            }
        }
    }
}
