using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DalcoDemo.Models;
using Microsoft.IdentityModel.Tokens;

namespace DalcoDemo.Services;

public class AuthService (IConfiguration configuration)
{
    public Token CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration.GetValue<string>("Jwt:Key")!));
        
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
        
        var tokenDescriptorAccess = new JwtSecurityToken(
            issuer: configuration.GetValue<string>("Jwt:Issuer"),
            audience: configuration.GetValue<string>("Jwt:Audience"),
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: creds);
        
        var tokenDescriptorRefresh = new JwtSecurityToken(
            issuer: configuration.GetValue<string>("Jwt:Issuer"),
            audience: configuration.GetValue<string>("Jwt:Audience"),
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);
        
        
        var token = new Token()
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(tokenDescriptorAccess),
            RefreshToken = new JwtSecurityTokenHandler().WriteToken(tokenDescriptorRefresh)
        };

        return token;
    }
}