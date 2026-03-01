namespace NDB.Http.Models;
public sealed class ApiResult<T>
{
    public int Code { get; set; }
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Description { get; set; }
    public T? Data { get; set; }
}