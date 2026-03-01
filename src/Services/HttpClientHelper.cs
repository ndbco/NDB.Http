using Microsoft.Extensions.Logging;
using NDB.Http.Abstractions;
using NDB.Http.Enums;
using NDB.Http.Models;
using Polly;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace NDB.Http.Services;

public sealed class HttpClientHelper : IHttpClientHelper
{
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };
    private readonly ILogger<HttpClientHelper>? _logger;
    private readonly HttpClient _httpClient;
    private readonly IAccessTokenProvider? _tokenProvider;
    public HttpClientHelper(
        HttpClient httpClient,
        IAccessTokenProvider? tokenProvider = null,
        ILogger<HttpClientHelper>? logger = null)
    {
        _httpClient = httpClient;
        _tokenProvider = tokenProvider;
        _logger= logger;
    }


    public async Task<HttpResult<T>> SendAsync<T>(
         HttpMethod method,
         string url,
         object? body = null,
         Dictionary<string, string>? headers = null,
         RequestContentType contentType = RequestContentType.Json,
         RequestOptions? options = null,
         CancellationToken cancellationToken = default)
         => await SendAsync<T>(
             method,
             url,
             _tokenProvider?.GetToken(),
             body,
             headers,
             contentType,
             options,
             cancellationToken);

    public async Task<HttpResult<T>> SendAsync<T>(
        HttpMethod method,
        string url,
        string? token,
        object? body = null,
        Dictionary<string, string>? headers = null,
        RequestContentType contentType = RequestContentType.Json,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url);

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            if (headers != null)
            {
                foreach (var h in headers)
                    request.Headers.TryAddWithoutValidation(h.Key, h.Value);
            }

            if (body != null && method != HttpMethod.Get && method != HttpMethod.Head)
            {
                request.Content = contentType switch
                {
                    RequestContentType.Json => BuildJsonContent(body),
                    RequestContentType.FormUrlEncoded => BuildFormUrlEncoded(body),
                    RequestContentType.Multipart => body is MultipartRequest multipart
                        ? BuildMultipart(multipart)
                        : throw new InvalidOperationException(
                            "Multipart content requires MultipartRequest body"),
                    _ => throw new NotSupportedException()
                };
            }
            using var timeoutCts = options?.Timeout is not null
                ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
                : null;

            if (timeoutCts != null)
                timeoutCts.CancelAfter(options.Timeout.Value);

            var effectiveToken = timeoutCts?.Token ?? cancellationToken;

            var policy = BuildPolicy(options);

            _logger?.LogInformation("HTTP {Method} {Url}", method, url);

            var response = await policy.ExecuteAsync(() =>
                _httpClient.SendAsync(request, effectiveToken));

            var raw = await response.Content.ReadAsStringAsync(effectiveToken);

            if (typeof(T) == typeof(string))
            {
                return response.IsSuccessStatusCode
                    ? new HttpResult<T>(true, (T)(object)raw, raw, (int)response.StatusCode)
                    : new HttpResult<T>(false, default, raw, (int)response.StatusCode, response.ReasonPhrase);
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger?.LogWarning(
                    "HTTP failed {StatusCode} {Url} Response: {Raw}",
                    response.StatusCode,
                    url,
                    raw);

                return new HttpResult<T>(
                    false,
                    default,
                    raw,
                    (int)response.StatusCode,
                    string.IsNullOrWhiteSpace(raw)
                        ? response.ReasonPhrase ?? "Request failed"
                        : raw);
            }

            var mediaType = response.Content.Headers.ContentType?.MediaType;

            if (mediaType != null &&
                !mediaType.Contains("json", StringComparison.OrdinalIgnoreCase))
            {
                return new HttpResult<T>(
                    false,
                    default,
                    raw,
                    (int)HttpStatusCode.InternalServerError,
                    "Non-JSON response received");
            }

            var data = string.IsNullOrWhiteSpace(raw)
                ? default
                : JsonSerializer.Deserialize<T>(raw, _jsonOptions);

            return new HttpResult<T>(true, data, raw, (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "HTTP request exception {Method} {Url}", method, url);

            return new HttpResult<T>(
                false,
                default,
                null,
                (int)HttpStatusCode.InternalServerError,
                ex.Message);
        }
    }

    private IAsyncPolicy<HttpResponseMessage> BuildPolicy(RequestOptions? options)
    {
        if (options == null || options.RetryCount <= 0)
            return Policy.NoOpAsync<HttpResponseMessage>();

        return Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .OrResult(r => (int)r.StatusCode >= 500)
            .WaitAndRetryAsync(
                options.RetryCount,
                retryAttempt =>
                {
                    if (options.UseExponentialBackoff)
                        return TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));

                    return options.RetryDelay ?? TimeSpan.FromSeconds(1);
                },
                (outcome, timespan, retryAttempt, context) =>
                {
                    _logger?.LogWarning(
                        "Retry {RetryAttempt} after {Delay}s due to {Reason}",
                        retryAttempt,
                        timespan.TotalSeconds,
                        outcome.Exception?.Message ??
                        outcome.Result?.StatusCode.ToString());
                });
    }
    private HttpContent BuildFormUrlEncoded(object data)
    {
        var dict = data.GetType()
            .GetProperties()
            .Where(p => p.GetValue(data) != null)
            .ToDictionary(
                p => p.Name,
                p => p.GetValue(data)!.ToString()!);

        return new FormUrlEncodedContent(dict);
    }

    private HttpContent BuildJsonContent(object data)
    {
        var json = JsonSerializer.Serialize(data);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }
    private HttpContent BuildMultipart(MultipartRequest data)
    {
        var multipart = new MultipartFormDataContent();
        if (data.Form != null)
        {
            foreach (var prop in data.Form.GetType().GetProperties())
            {
                var value = prop.GetValue(data.Form);
                if (value != null)
                {
                    multipart.Add(
                        new StringContent(value.ToString()!),
                        prop.Name
                    );
                }
            }
        }
        if (data.File != null)
        {
            foreach (var file in data.File)
            {
                var fileContent = new ByteArrayContent(file.File);

                if (!string.IsNullOrWhiteSpace(file.ContentType))
                {
                    fileContent.Headers.ContentType =
                        new MediaTypeHeaderValue(file.ContentType);
                }

                multipart.Add(
                    fileContent,
                    file.FileFieldName,
                    file.FileName
                );
            }
        }
        return multipart;
    }
}