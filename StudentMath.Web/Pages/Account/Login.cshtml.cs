using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.DTO;

namespace StudentMath.Web.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService _authService;

        public LoginModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public LoginDto Input { get; set; } = new();

        public string? Error { get; private set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var result = await _authService.LoginAsync(Input);

            if (!result.Succeeded)
            {
                Error = result.ErrorMessage;
                return Page();
            }

            return RedirectAfterLogin();
        }

        private IActionResult RedirectAfterLogin()
        {
            if (User.IsInRole("Teacher"))
            {
                return RedirectToPage("/Teacher/Students");
            }

            if (User.IsInRole("Student"))
            {
                return RedirectToPage("/Student/ExamResults");
            }

            return RedirectToPage("/Index");
        }
    }
}
