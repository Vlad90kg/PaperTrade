namespace PaperTrade.Core.Common;

public enum ErrorType { None, NotFound, Validation, Conflict }

public class Result<T>
{
    public T? Value { get; }
    public ErrorType Error { get; }
    public string? Message { get; }
    public bool IsSuccess => Error == ErrorType.None;

    private Result(T? value, ErrorType error, string? message)
    {
        Value = value;
        Error = error;
        Message = message;
    }

    public static Result<T> Ok(T value) => new(value, ErrorType.None, null);
    public static Result<T> NotFound(string message) => new(default, ErrorType.NotFound, message);
    public static Result<T> Invalid(string message) => new(default, ErrorType.Validation, message);
    public static Result<T> Conflict(string message) => new(default, ErrorType.Conflict, message);
}