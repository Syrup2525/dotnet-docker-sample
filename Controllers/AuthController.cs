namespace MyApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokens;
    public AuthController(ITokenService tokens) => _tokens = tokens;

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), 200)]
    public IActionResult Login([FromBody] AuthRequest req)
    {
        var isAdmin = req.Username == "admin" && req.Password == "admin";
        var role = isAdmin ? "admin" : "user";
        var scopes = isAdmin ? new[] { "users.read", "users.write" } : new[] { "users.read" };
        var token = _tokens.IssueToken(req.Username, role, scopes, out var exp);
        return Ok(new AuthResponse(token, exp));
    }
}
