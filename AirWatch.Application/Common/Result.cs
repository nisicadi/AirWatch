namespace AirWatch.Application.Common;

public record Result<T>(T? Value, bool IsSuccess, string? ErrorMessage)
{
    public static Result<T> Success(T value) => new(value, true, null);

    public static Result<T> Failure(string error) => new(default, false, error);
}

public record Result(bool IsSuccess, string? ErrorMessage)
{
    public static Result Success() => new(true, null);

    public static Result Failure(string error) => new(false, error);
}
