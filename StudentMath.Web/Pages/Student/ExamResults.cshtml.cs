using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Domain.Entities;

namespace StudentMath.Web.Pages.Student
{
    public class ExamResultsModel : PageModel
    {
        public List<TaskResult> TaskResults { get; set; } = new();
        public int TotalTasks => TaskResults.Count;
        public int CorrectTasks => TaskResults.Count(t => t.IsCorrect);

        public void OnGet(List<TaskResult> results)
        {
            TaskResults = results;
        }
    }
}
