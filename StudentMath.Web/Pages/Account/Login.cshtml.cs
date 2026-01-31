using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentMath.Infrastructure.Identity;

namespace StudentMath.Web.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        public LoginModel(SignInManager<ApplicationUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? Error { get; set; }

        public class InputModel
        {
            public string Username { get; set; } = "";
            public string Password { get; set; } = "";
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var result = await _signInManager.PasswordSignInAsync(
                Input.Username,
                Input.Password,
                false,
                false);

            if (result.Succeeded)
                return RedirectToPage("/Index");

            Error = "Invalid credentials";
            return Page();
        }
    }
}
