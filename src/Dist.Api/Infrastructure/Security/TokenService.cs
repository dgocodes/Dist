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
        var jwtKey = Environment.GetEnvironmentVariable("AUTH__JWTKEY")
                     ?? configuration["Auth:JwtKey"]
                     ?? throw new InvalidOperationException("JWT signing key is not configured.");
        var key = Encoding.UTF8.GetBytes(jwtKey);
        var issuer = configuration["Auth:Issuer"] ?? "Dist.Api";
        var audience = configuration["Auth:Audience"] ?? "Dist.Api.Client";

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
            Issuer = issuer,
            Audience = audience,
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = credentials
        };

        var token = handler.CreateToken(tokenDescriptor);
        return handler.WriteToken(token);
    }
}