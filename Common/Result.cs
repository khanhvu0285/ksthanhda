namespace Hotel.Common;

public sealed record Result(
    bool Success,
    int Code,
    string? Message = null,
    IReadOnlyList<string>? Errors = null)
{
    public static Result Ok(string? message = null) => new(true, 200, message);

    public static Result Fail(int code, string message, IReadOnlyList<string>? errors = null) =>
        new(false, code, message, errors);
}

public sealed record Result<T>(
    bool Success,
    int Code,
    string? Message = null,
    T? Data = default,
    IReadOnlyList<string>? Errors = null)
{
    public static Result<T> Ok(T data, string? message = null) => new(true, 200, message, data);

    public static Result<T> Fail(int code, string message, IReadOnlyList<string>? errors = null) =>
        new(false, code, message, default, errors);
}
