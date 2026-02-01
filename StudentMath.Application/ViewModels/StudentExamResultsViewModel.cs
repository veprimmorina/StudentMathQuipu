namespace StudentMath.Application.ViewModels
{
    public class StudentExamResultsViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public List<ExamResultViewModel> Exams { get; set; } = new();
    }
}
