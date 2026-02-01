using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using StudentMath.Application.Interfaces;
using StudentMath.Domain.Entities;
using StudentMath.Infrastructure.Identity;
using StudentMath.Application.ViewModels;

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

    public StudentExamResultsViewModel StudentResults { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null || user.StudentId == null)
            return Unauthorized();

        var student = await _studentRepo.GetStudentWithExamsAsync(user.StudentId.Value);

        if (student == null)
            return NotFound("Student record not found.");

        StudentResults = new StudentExamResultsViewModel
        {
            StudentId = student.XmlId,
            StudentName = student.Name,
            Exams = student.Exams.Select(exam => new ExamResultViewModel
            {
                ExamId = exam.XmlId,
                ExamDate = exam.ExamDate,
                Tasks = exam.Tasks.Select(t => new TaskResult
                {
                    TaskId = t.TaskId,
                    Expression = t.Expression,
                    ExpectedResult = t.ExpectedResult,
                    CalculatedResult = t.CalculatedResult,
                    IsCorrect = t.IsCorrect
                }).ToList()
            }).ToList()
        };

        return Page();
    }
}
