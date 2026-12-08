namespace MemberShip.Services
{
    public sealed class ServiceResult<T>
    {
        public bool Succeeded { get; private init; }
        public bool IsNotFound { get; private init; }
        public string? Error { get; private init; }
        public T? Value { get; private init; }

        public static ServiceResult<T> Success(T value) => new() { Succeeded = true, Value = value };
        public static ServiceResult<T> Fail(string error) => new() { Error = error };
        public static ServiceResult<T> NotFound(string error) => new() { Error = error, IsNotFound = true };
    }
}
