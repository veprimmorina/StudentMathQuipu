namespace StudentMath.Domain.Entities
{
    public class ExamResult
    {
        public string StudentId { get; set; } = default!;
        public string ExamId { get; set; } = default!;
        public List<TaskResult> TaskResults { get; set; } = new();
        public int TotalTasks => TaskResults.Count;
        public int CorrectTasks => TaskResults.Count(t => t.IsCorrect);
    }
}
