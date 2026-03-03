namespace StudentMath.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string? Error { get; set; }

        public static Result Fail(string error)
        {
            return new Result { IsSuccess = false, Error = error };
        }
    }
}
