namespace StudentMath.Application.DTO
{
    public class TaskResultDto
    {
        public string TaskId { get; set; }
        public string Expression { get; set; }
        public decimal ExpectedResult { get; set; }
        public decimal CalculatedResult { get; set; }
        public bool IsCorrect { get; set; }
    }
}
