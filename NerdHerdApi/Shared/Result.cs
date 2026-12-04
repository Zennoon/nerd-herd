namespace NerdHerdApi.Shared;

public class Result<T>
{
    public bool Success { get; init; }
    public ErrorType? ErrorType { get; set; } = null;
    public string? Error { get; set; }
    public T Data { get; set; } = default!;

    public static Result<T> Ok(T data) => new() { Success = true, Data = data };

    public static Result<T> Fail(ErrorType? errorType, string error) =>
        new()
        {
            Success = false,
            ErrorType = errorType,
            Error = error,
        };
}
