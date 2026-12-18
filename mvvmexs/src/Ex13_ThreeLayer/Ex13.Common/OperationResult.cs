namespace Ex13.Common;

/// <summary>
/// The result of a business operation: success flag plus a message for the user.
/// The BLL returns this instead of throwing for expected failures (wrong password, invalid input...).
/// </summary>
public class OperationResult
{
    protected OperationResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }

    public bool Success { get; }
    public string Message { get; }

    public static OperationResult Ok(string message = "") => new(true, message);
    public static OperationResult Fail(string message) => new(false, message);
}

/// <summary>An OperationResult that also carries data on success.</summary>
public class OperationResult<T> : OperationResult
{
    private OperationResult(bool success, string message, T? data) : base(success, message)
    {
        Data = data;
    }

    public T? Data { get; }

    public static OperationResult<T> Ok(T data, string message = "") => new(true, message, data);
    public static new OperationResult<T> Fail(string message) => new(false, message, default);
}
