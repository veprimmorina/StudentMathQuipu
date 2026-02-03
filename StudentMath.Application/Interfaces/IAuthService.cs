using StudentMath.Application.DTO;

public interface IAuthService
{
    Task<LoginResult> LoginAsync(LoginDto login);
    Task LogoutAsync();
}
