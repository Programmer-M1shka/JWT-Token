using WebApplication17.Data;
using WebApplication17.Models;
using WebApplication17.Requests;
using WebApplication17.Services.Abstraction;
using BCrypt;
using WebApplication17.Mails;

namespace WebApplication17.Services.Implementation;

public class UserService : IUserService
{
    private readonly DataContext _context;

    public UserService(DataContext context)
    {
        _context = context;
    }

    public User AddUser(AddUser req)
    {
        var userExists = _context.Users.FirstOrDefault(u => u.Email == req.Email);

        if (userExists == null)
        {
            User user = new User
            {
                Email = req.Email,
                FullName = req.FullName,
            };

            user.Password = BCrypt.Net.BCrypt.HashPassword(req.Password);
            user.HasConfirmed = false;

            Random rand = new Random();
            user.ConfirmationCode = rand.Next(1000, 9999).ToString();

            EmailSender sender = new EmailSender();
            sender.sendMail(req.Email, "Verification", $"<h1>{user.ConfirmationCode}</h1>");

            _context.Users.Add(user);
            _context.SaveChanges();

            return user;
        }
        else
        {
            return null;
        }
    }

    public User GetProfile(int id)
    {
        var user = _context.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return null;
        }
        else
        {
            if(user.HasConfirmed == true)
            {
                return user;
            }
            else
            {
                return null;
            }
        }
    }

    public List<User> GetUsers()
    {
        return _context.Users.ToList();
    }

    public User Login(string email, string password)
    {
        var user = _context.Users.FirstOrDefault(x => x.Email == email);

        if(user == null || user.HasConfirmed == false)
        {
            return null;
        }
        else
        {
            if(BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return user;
            }
            else
            {
                return null;
            }
        }
    }

    public bool VerifyUser(string email, string code)
    {
        if(email == null || code == null)
        {
            return false;
        }
        else
        {
            var userExists = _context.Users.FirstOrDefault(u => u.Email == email);

            if(userExists == null)
            {
                return false;
            }
            else
            {
                if (userExists.ConfirmationCode == code)
                {
                    userExists.HasConfirmed = true;
                    userExists.ConfirmationCode = null;

                    _context.SaveChanges();

                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }

}
