using Microsoft.AspNetCore.Identity;
using StudentMath.Application.DTO;
using StudentMath.Infrastructure.Identity;

namespace StudentMath.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthService(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<LoginResult> LoginAsync(LoginDto login)
        {
            var user = await _userManager.FindByNameAsync(login.Username);
            if (user == null)
            {
                return LoginResult.Failure("Invalid credentials");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, login.Password, false);
            if (!result.Succeeded)
            {
                return LoginResult.Failure("Invalid credentials");
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return LoginResult.Success();
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
