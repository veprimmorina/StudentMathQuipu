using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;

namespace StudentMath.Web.Pages.Student
{
    public class ExamResultsModel : PageModel
    {
        private readonly IStudentRepository _studentRepo;

        public ExamResultsModel(IStudentRepository studentRepo)
        {
            _studentRepo = studentRepo;
        }

        public List<TaskResult> TaskResults { get; set; } = new();
        public int TotalTasks => TaskResults.Count;
        public int CorrectTasks => TaskResults.Count(t => t.IsCorrect);

        [BindProperty(SupportsGet = true)]
        public int StudentId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var student = await _studentRepo.GetStudentWithExamsAsync(StudentId);

            if (student == null)
            {
                return NotFound($"Student with ID {StudentId} not found.");
            }

            TaskResults = student.Exams
                .SelectMany(e => e.Tasks)
                .Select(t => new TaskResult
                {
                    TaskId = t.TaskId,
                    Expression = t.Expression,
                    ExpectedResult = t.ExpectedResult,
                    CalculatedResult = t.CalculatedResult,
                    IsCorrect = t.IsCorrect
                })
                .ToList();

            return Page();
        }
    }
}
