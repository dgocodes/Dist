using Dist.Api.Infrastructure.Context;
using Dist.Api.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace Dist.Api.Features.Auth;

public static class Login
{
    // DTOs da Fatia
    public record Request(string Email, string Password);
    public record Response(string Token, string Email, string Role);

    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", async (Request request, AppDbContext db, IPasswordHasher hasher, ITokenService tokenService) =>
        {
            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

            if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
            {
                return Results.Unauthorized();
            }

            var token = tokenService.Generate(user);

            return Results.Ok(new Response(token, user.Email, user.Role.ToString()));
        })
        .WithName("Login")
        .WithTags("Auth")
        .WithSummary("Realiza login do usuário")
        .WithDescription("Autentica o usuário com email e senha, retornando um token JWT")
        .Produces<Response>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);
    }
}