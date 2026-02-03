using StudentMath.Domain.Entities;

namespace StudentMath.Application.Interfaces
{
    public interface ITaskGradingService
    {
        TaskResult Grade(TaskResult task);
        decimal Evaluate(string expression);
    }
}
