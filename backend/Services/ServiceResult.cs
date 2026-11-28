namespace backend.Services;

public enum ServiceErrorCode
{
    NotFound,
    Forbidden,
    Invalid,
    Conflict
}

public sealed record ServiceError(ServiceErrorCode Code, string Message);

public sealed record ServiceResult<T>(T? Value, ServiceError? Error)
{
    public static ServiceResult<T> Success(T value) => new(value, null);
    public static ServiceResult<T> Failure(ServiceErrorCode code, string message) =>
        new(default, new ServiceError(code, message));
}
