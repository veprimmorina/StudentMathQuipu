namespace StudentMath.Domain.Entities
{
    public class TaskResult
    {
        public string TaskId { get; set; } = default!;
        public string Expression { get; set; } = default!;
        public decimal CalculatedResult { get; set; }
        public decimal ExpectedResult { get; set; }
        public bool IsCorrect { get; set; }
    }
}
