namespace MyApi.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;
    public UserService(IUserRepository repo) => _repo = repo;
    public IEnumerable<User> List() => _repo.List();
    public User? Get(Guid id) => _repo.Get(id);
    public User Create(string name, string email) => _repo.Add(name, email);
    public User? Update(Guid id, string? name, string? email) => _repo.Update(id, name, email);
    public bool Delete(Guid id) => _repo.Delete(id);
}
