namespace NDB.Http.Models;
public sealed class MultipartRequest
{
    public object? Form { get; init; }
    public List<MultipartFileRequest> File { get; set; } = new List<MultipartFileRequest>();
}
public class MultipartFileRequest
{
    public byte[] File { get; init; } = default!;
    public string FileName { get; init; } = default!;
    public string FileFieldName { get; init; } = "file";
    public string? ContentType { get; init; }
}