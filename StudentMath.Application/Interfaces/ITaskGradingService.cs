using StudentMath.Application.Common;
using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface ITaskGradingService
    {
        Result<TaskResult> Grade(TaskResult task);
        Result<decimal> Evaluate(string expression);
    }
}
