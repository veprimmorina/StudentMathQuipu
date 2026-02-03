using StudentMath.Domain.Entities;

namespace StudentMath.Application.ViewModels
{
    public class ExamResultViewModel
    {
        public Guid Id { get; set; }
        public int XmlId { get; set; } 
        public DateTime ExamDate { get; set; }
        public List<TaskResult> Tasks { get; set; } = new();
        public int TotalTasks => Tasks.Count;
        public int CorrectTasks => Tasks.Count(t => t.IsCorrect);
    }
}
