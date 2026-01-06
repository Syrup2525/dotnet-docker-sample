namespace MyApi.Repositories;

public interface IUserRepository
{
    IEnumerable<User> List();
    User? Get(Guid id);
    User Add(string name, string email);
    User? Update(Guid id, string? name, string? email);
    bool Delete(Guid id);
}
