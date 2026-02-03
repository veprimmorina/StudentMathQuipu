using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using StudentMath.Application.ViewModels;
using StudentMath.Application.Interfaces;

[Authorize(Roles = "Student")]
public class ExamResultsModel : PageModel
{
    private readonly IStudentService _studentService;

    public ExamResultsModel(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public StudentExamResultsViewModel StudentResults { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var studentIdClaim = User.FindFirst("StudentId")?.Value;
        var result = await _studentService.GetStudentExamResultsAsync(new Guid(studentIdClaim!));
        StudentResults = result.Value;

        return Page();
    }
}
