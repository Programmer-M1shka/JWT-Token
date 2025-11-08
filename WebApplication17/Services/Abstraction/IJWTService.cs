using WebApplication17.Models;

namespace WebApplication17.Services.Abstraction;

public interface IJWTService
{
    UserToken GenerateToken(User user);
}
