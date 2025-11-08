using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication17.Models;
using WebApplication17.Services.Abstraction;
using WebApplication17.Services.Implementation;
using WebApplication17.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace WebApplication17.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IJWTService _jwtService;

    public UserController(IUserService userService, IJWTService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public ActionResult Register(AddUser req)
    {
        var response = _userService.AddUser(req);

        if (response == null)
        {
            return BadRequest(new { Message = "Something Went Wrong" });
        }
        else
        {
            return Ok(response);
        }
    }

    [HttpGet("get-all-users")]
    public ActionResult GetAllUsers()
    {
        return Ok(_userService.GetUsers());
    }

    [HttpPost("verify-email/{email}/{code}")]
    public ActionResult Verify(string email,string code)
    {
        var response = _userService.VerifyUser(email, code);

        if(response == false)
        {
            return BadRequest(new { Message = "Something Went Wrong" });
        }
        else
        {
            return Ok(new {Message = "Verified"});
        }
    }

    [HttpGet("get-profile")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public ActionResult GetProfile(int id)
    {
        return Ok(_userService.GetProfile(id));
    }

    [HttpPost("login")]
    public ActionResult LogIn(string email,string password)
    {
        var loggedIn = _userService.Login(email, password);


        if (loggedIn != null)
        {
            var token = _jwtService.GenerateToken(loggedIn);

            return Ok(token);
        }
        else
        {
            return BadRequest(new { Message = "Something Went Wrong" });
        }
    }


}
