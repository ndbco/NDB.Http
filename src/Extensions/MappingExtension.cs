using NDB.Abstraction.Results;
using NDB.Http.Models;
namespace NDB.Http.Extensions;
public static class MappingExtension
{
    public static Result<T> ToDomainResult<T>(this ApiResult<T> api)
    {
        if (api.Succeeded)
        {
            if (api.Data is null)
            {
                return Result<T>.Fail(
                    ResultStatus.Error,
                    "API returned success but data is null",
                    api.Description);
            }

            return Result<T>.Ok(
                api.Data,
                api.Message,
                api.Description);
        }

        return Result<T>.Fail(
            MapStatus(api.Code),
            api.Message,
            api.Description);
    }
    public static ListResult<T> ToListResult<T>(this ApiResult<List<T>> api)
    {
        if (api.Succeeded)
        {
            var list = api.Data ?? new List<T>();

            return ListResult<T>.Ok(
                list,
                list.Count,
                api.Message,
                api.Description);
        }

        return ListResult<T>.Fail(
            MapStatus(api.Code),
            api.Message,
            api.Description);
    }
    public static Result<T> ToDomainResult<T>(this HttpResult<T> http)
    {
        if (http.Succeeded)
        {
            if (http.Data is null)
            {
                return Result<T>.Fail(
                    ResultStatus.Error,
                    "HTTP returned success but data is null");
            }

            return Result<T>.Ok(
                http.Data,
                "OK");
        }

        return Result<T>.Fail(
            MapStatus(http.StatusCode),
            http.ErrorMessage ?? "HTTP request failed");
    }

    private static ResultStatus MapStatus(int code)
    {
        return Enum.IsDefined(typeof(ResultStatus), code)
            ? (ResultStatus)code
            : ResultStatus.Error;
    }
}