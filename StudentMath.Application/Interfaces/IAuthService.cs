namespace StudentMath.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Succeeded, string? ErrorMessage)> LoginAsync(
           string username,
           string password);
        Task LogoutAsync();
    }
}
