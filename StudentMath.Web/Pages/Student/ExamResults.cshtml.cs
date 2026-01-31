using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Infrastructure.Identity;

namespace StudentMath.Web.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class ExamResultsModel : PageModel
    {
        private readonly IStudentRepository _studentRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public ExamResultsModel(
            IStudentRepository studentRepo,
            UserManager<ApplicationUser> userManager)
        {
            _studentRepo = studentRepo;
            _userManager = userManager;
        }

        public List<TaskResult> TaskResults { get; set; } = new();
        public int TotalTasks => TaskResults.Count;
        public int CorrectTasks => TaskResults.Count(t => t.IsCorrect);

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || user.StudentId == null)
                return Unauthorized();

            var student = await _studentRepo.GetStudentWithExamsAsync(user.StudentId.Value);

            if (student == null)
                return NotFound("Student record not found.");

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
