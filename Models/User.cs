namespace MyApi.Models;

public record User(Guid Id, string Name, string Email, DateTimeOffset CreatedAt);
