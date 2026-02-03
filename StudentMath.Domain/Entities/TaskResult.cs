namespace StudentMath.Domain.Entities
{
    public class TaskResult
    {
        public Guid Id { get; set; }  
        public Guid ExamId { get; set; }                 
        public Exam Exam { get; set; } = default!;
        public int XmlId { get; set; } = default!;
        public string Expression { get; set; } = default!;
        public decimal ExpectedResult { get; set; }
        public decimal CalculatedResult { get; set; }
        public bool IsCorrect { get; set; }
    }
}
