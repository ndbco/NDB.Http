using NDB.Http.Abstractions;
using NDB.Http.Enums;
using NDB.Http.Extensions;
using NDB.Http.Models;

namespace NDB.Http.Services;

public abstract class BaseApiService
{
    protected readonly IHttpClientHelper _request;
    protected readonly string _baseUrl;
    protected BaseApiService(IHttpClientHelper request, string baseUrl)
    {
        _request = request;
        _baseUrl = baseUrl;
    }

    protected string Url(string path)
        => $"{_baseUrl}/{path.TrimStart('/')}";

    #region HTTP Shortcuts
    protected async Task<HttpResult<T>> GetAsync<T>(
        string path, RequestOptions? options = null)
        => (await _request.SendAsync<T>(HttpMethod.Get, Url(path), options: options));
    protected async Task<HttpResult<T>> GetAsync<T>(
        string path, string token, RequestOptions? options = null)
        => (await _request.SendAsync<T>(HttpMethod.Get, Url(path), token, options: options));

    protected async Task<HttpResult<T>> PostAsync<T>(
        string path,
        object body, RequestOptions? options = null)
        => (await _request.SendAsync<T>(
            HttpMethod.Post,
            Url(path),
            body,
            options: options));

    protected async Task<HttpResult<T>> PostAsync<T>(
        string path,
        string token,
        object body, RequestOptions? options = null)
        => (await _request.SendAsync<T>(
            HttpMethod.Post,
            Url(path),
            token,
            body,
            options: options));

    protected async Task<HttpResult<T>> PutAsync<T>(
        string path,
        object body, RequestOptions? options = null)
        => (await _request.SendAsync<T>(
            HttpMethod.Put,
            Url(path),
            body,
            options: options));

    protected async Task<HttpResult<T>> PutAsync<T>(
        string path,
        string token,
        object body, RequestOptions? options = null)
        => (await _request.SendAsync<T>(
            HttpMethod.Put,
            Url(path),
            token,
            body,
            options: options));

    protected async Task<HttpResult<T>> DeleteAsync<T>(
        string path, RequestOptions? options = null)
        => (await _request.SendAsync<T>(
            HttpMethod.Delete,
            Url(path),
            options: options));

    protected async Task<HttpResult<T>> DeleteAsync<T>(
        string path, string token, RequestOptions? options = null)
        => (await _request.SendAsync<T>(
            HttpMethod.Delete,
            Url(path), token,
            options: options));

    protected async Task<HttpResult<T>> PostFormAsync<T>(string path, object body, RequestOptions? options = null)
    => (await _request.SendAsync<T>(
        HttpMethod.Post,
        Url(path),
        body: body,
        options: options,
        contentType: RequestContentType.FormUrlEncoded));

    protected async Task<HttpResult<T>> PutFormAsync<T>(string path, object body, RequestOptions? options = null)
        => (await _request.SendAsync<T>(
            HttpMethod.Put,
            Url(path),
            body: body,
            options: options,
            contentType: RequestContentType.FormUrlEncoded));

    protected async Task<HttpResult<T>> DeleteFormAsync<T>(string path, object body, RequestOptions? options = null)
        => (await _request.SendAsync<T>(
            HttpMethod.Delete,
            Url(path),
            body: body,
            options: options,
            contentType: RequestContentType.FormUrlEncoded));

    #endregion
}
