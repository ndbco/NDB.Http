namespace NDB.Http.Abstractions;
public interface IAccessTokenProvider
{
    string? GetToken();
}