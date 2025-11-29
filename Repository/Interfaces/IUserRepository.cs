using Models;
public interface IUserRepository
{
    Usuario GetUser(string username, string password);
}