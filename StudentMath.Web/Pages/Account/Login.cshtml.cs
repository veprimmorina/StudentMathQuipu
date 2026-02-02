using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Application.Interfaces;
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
            var (Succeeded, ErrorMessage) =
                await _authService.LoginAsync(Input.Username, Input.Password);

            if (!Succeeded)
            {
                Error = ErrorMessage;
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}
