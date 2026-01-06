namespace MyApi.Interface;

public interface ITokenService
{
    string IssueToken(string username, string role, IEnumerable<string> scopes, out DateTimeOffset expiresAt);
}