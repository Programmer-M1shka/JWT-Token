using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication17.Data;
using WebApplication17.Models;
using WebApplication17.Services.Abstraction;

namespace WebApplication17.Services.Implementation;

public class JWTService : IJWTService
{
    private readonly DataContext _context;

    public JWTService(DataContext context)
    {
        _context = context;
    }

    public UserToken GenerateToken(User user)
    {
        var jwtKey = "Your Jwt Key";
        var jwtIssuer = "chven";
        var jwtAudience = "isini";
        var durationInMinutes = 300;

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

        var signature = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.NameId, $"{user.Id}"),
            new Claim(JwtRegisteredClaimNames.Name, $"{user.FullName}"),
            new Claim(JwtRegisteredClaimNames.Email, $"{user.Email}"),
        };


        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            expires: DateTime.Now.AddMinutes(durationInMinutes),
            signingCredentials: signature,
            claims: claims
            );


        return new UserToken
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }
}
