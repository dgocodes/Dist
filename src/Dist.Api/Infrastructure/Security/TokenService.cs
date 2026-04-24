using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Dist.Api.Core.Domain;
using Microsoft.IdentityModel.Tokens;

namespace Dist.Api.Infrastructure.Security;

public interface ITokenService
{
    string Generate(User user);
}

public class TokenService(IConfiguration configuration) : ITokenService
{
    public string Generate(User user)
    {
        var handler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(configuration["Auth:JwtKey"]!);

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            ]),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = credentials
        };

        var token = handler.CreateToken(tokenDescriptor);
        return handler.WriteToken(token);
    }
}