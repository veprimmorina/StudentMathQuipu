namespace StudentMath.Application.Common
{
    public class Result<T> : Result
    {
        public T? Value { get; private set; }

        public static Result<T> Ok(T value) => new() { IsSuccess = true, Value = value };
        public static Result<T> Fail(string error) => new() { IsSuccess = false, Error = error };
    }
}
