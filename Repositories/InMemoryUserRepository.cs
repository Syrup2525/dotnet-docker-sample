namespace MyApi.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, User> _store = new();
    public IEnumerable<User> List() => _store.Values.OrderBy(x => x.CreatedAt);
    public User? Get(Guid id) => _store.TryGetValue(id, out var u) ? u : null;
    public User Add(string name, string email)
    {
        var u = new User(Guid.NewGuid(), name, email, DateTimeOffset.UtcNow);
        _store[u.Id] = u;
        return u;
    }
    public User? Update(Guid id, string? name, string? email)
    {
        if (!_store.TryGetValue(id, out var existing)) return null;
        var updated = existing with
        {
            Name = name ?? existing.Name,
            Email = email ?? existing.Email
        };
        _store[id] = updated;
        return updated;
    }
    public bool Delete(Guid id) => _store.Remove(id);
}
