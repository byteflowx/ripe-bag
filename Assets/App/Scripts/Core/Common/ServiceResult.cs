using R3;

namespace App.Scripts.Core.Common
{
    public static class ServiceResult
    {
        public static Result<T> Success<T>(T value) => Result<T>.Success(value);
        public static Result<Unit> Success() => Result<Unit>.Success(Unit.Default);
        public static Result<T> Failure<T>(ServiceError error) => Result<T>.Failure(error);
        public static Result<Unit> Failure(ServiceError error) => Result<Unit>.Failure(error);
    }
}
