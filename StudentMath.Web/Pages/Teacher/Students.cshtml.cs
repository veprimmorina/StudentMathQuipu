using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;

namespace StudentMath.Web.Pages.Teacher
{
    [Authorize(Roles = "Teacher")]
    public class StudentsModel : PageModel
    {
        private readonly IStudentService _studentService;

        public StudentsModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public List<StudentDto> Students { get; private set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var teacherIdClaim = User.FindFirst("TeacherId")?.Value;
            var result = await _studentService.GetStudentsByTeacherAsync(new Guid(teacherIdClaim!));
            Students = result.Value;

            return Page();
        }
    }
}
