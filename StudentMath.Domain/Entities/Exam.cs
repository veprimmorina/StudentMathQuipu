namespace StudentMath.Domain.Entities
{
    public class Exam
    {
        public Guid Id { get; set; }  
        public int XmlId { get; set; }
        public Guid StudentId { get; set; } 
        public Student Student { get; set; } = default!;
        public DateTime ExamDate { get; set; } = DateTime.UtcNow;
        public ICollection<TaskResult> Tasks { get; set; } = new List<TaskResult>();
    }
}
