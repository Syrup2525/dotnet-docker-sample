namespace MyApi.Models;

public class CreateUserRequest
{
    [Required, MinLength(2)]
    public string Name { get; set; } = default!;
    [Required, EmailAddress]
    public string Email { get; set; } = default!;
}
public class UpdateUserRequest
{
    [MinLength(2)]
    public string? Name { get; set; }
    [EmailAddress]
    public string? Email { get; set; }
}
public record AuthRequest(string Username, string Password);
public record AuthResponse(string AccessToken, DateTimeOffset ExpiresAt);
