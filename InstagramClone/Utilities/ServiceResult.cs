namespace InstagramClone.Utilities;

public class ServiceResult<T>
{
    public bool IsSuccess { get; private set; }
    public T? Value { get; private set; }
    public string? Error { get; private set; }
    public int StatusCode { get; private set; }

    protected ServiceResult(bool success, T? value, string? error, int statusCode)
    {
        IsSuccess = success;
        Value = value;
        Error = error;
        StatusCode = statusCode;
    }

    public static ServiceResult<T> Success(T value, int statusCode = 200) 
        => new(true, value, null, statusCode);

    public static ServiceResult<T> Failure(string error, int statusCode = 400) 
        => new(false, default, error, statusCode);
}
