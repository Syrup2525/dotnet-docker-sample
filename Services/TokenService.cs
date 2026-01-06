namespace MyApi.Services;

public class TokenService : ITokenService
{
    private readonly JwtOptions _opt = new()
    {
        Issuer = "my-company",
        Audience = "my-company-clients",
        Key = "THIS_IS_DEV_ONLY__CHANGE_ME_TO_LONG_RANDOM_SECRET"
    };
    public string IssueToken(string username, string role, IEnumerable<string> scopes, out DateTimeOffset expiresAt)
    {
        var now = DateTimeOffset.UtcNow;
        expiresAt = now.AddHours(1);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, username),
            new(ClaimTypes.Name, username),
            new(ClaimTypes.Role, role),
            new("scope", string.Join(' ', scopes))
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _opt.Issuer,
            audience: _opt.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
