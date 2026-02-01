using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;
using StudentMath.Infrastructure.Identity;

namespace StudentMath.Web.Pages.Teacher
{
    [Authorize(Roles = "Teacher")]
    public class StudentsModel : PageModel
    {
        private readonly IStudentService _studentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentsModel(IStudentService studentService, UserManager<ApplicationUser> userManager)
        {
            _studentService = studentService;
            _userManager = userManager;
        }

        public List<StudentDto> Students { get; set; } = new();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.TeacherId != null)
            {
                Students = await _studentService.GetStudentsByTeacherAsync(user.TeacherId.Value);
            }
        }
    }
}
