namespace NDB.Http.Models;

public sealed class HttpResult<T>
{
    public bool Succeeded { get; }
    public T? Data { get; }
    public string? Raw { get; }
    public int StatusCode { get; }
    public string? ErrorMessage { get; }
    public HttpResult(
           bool succeeded,
           T? data,
           string? raw,
           int statusCode,
           string? errorMessage = null)
    {
        Succeeded = succeeded;
        Data = data;
        Raw = raw;
        StatusCode = statusCode;
        ErrorMessage = errorMessage;
    }
}