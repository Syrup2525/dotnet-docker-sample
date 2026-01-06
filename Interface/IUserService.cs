namespace MyApi.Interface;

public interface IUserService
{
    IEnumerable<User> List();
    User? Get(Guid id);
    User Create(string name, string email);
    User? Update(Guid id, string? name, string? email);
    bool Delete(Guid id);
}
