using WebApplication17.Models;
using WebApplication17.Requests;

namespace WebApplication17.Services.Abstraction;

public interface IUserService
{
    User AddUser(AddUser req);
    List<User> GetUsers();
    bool VerifyUser(string email,string code);
    User GetProfile(int id);
    User Login(string email,string password);

}
