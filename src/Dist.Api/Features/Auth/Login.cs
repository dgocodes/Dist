using Dist.Api.Core.Abstractions;
using Dist.Api.Core.Extensions;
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
        app.MapPost("/auth/login", async (Request request, AppDbContext db, IPasswordHasher hasher, ITokenService tokenService, CancellationToken cancellationToken) =>
        {
            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive, cancellationToken);

            if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
            {
                return Result<Response>.Failure(new Error("Auth.Unauthorized", "Invalid email or password.")).ToProcessResult();
            }

            var token = tokenService.Generate(user);

            return Result<Response>.Success(new Response(token, user.Email, user.Role.ToString())).ToProcessResult();
        })
        .WithName("Login")
        .WithTags("Auth")
        .WithSummary("Realiza login do usuário")
        .WithDescription("Autentica o usuário com email e senha, retornando um token JWT")
        .Produces<Response>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);
    }
}