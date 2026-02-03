namespace StudentMath.Application.DTO
{
    public sealed class LoginResult
    {
        public bool Succeeded { get; }
        public string? ErrorMessage { get; }

        private LoginResult(bool succeeded, string? errorMessage)
        {
            Succeeded = succeeded;
            ErrorMessage = errorMessage;
        }

        public static LoginResult Success() => new(true, null);
        public static LoginResult Failure(string message) => new(false, message);
    }
}
