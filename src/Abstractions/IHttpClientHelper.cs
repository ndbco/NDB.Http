using NDB.Http.Enums;
using NDB.Http.Models;

namespace NDB.Http.Abstractions;
public interface IHttpClientHelper
{
    Task<HttpResult<T>> SendAsync<T>(
        HttpMethod method,
        string url,
        object? body = null,
        Dictionary<string, string>? headers = null,
        RequestContentType contentType = RequestContentType.Json,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default);

    Task<HttpResult<T>> SendAsync<T>(
        HttpMethod method,
        string url,
        string token,
        object? body = null,
        Dictionary<string, string>? headers = null,
        RequestContentType contentType = RequestContentType.Json,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default);
}
