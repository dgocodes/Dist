using Dist.Api.Core.Abstractions;

namespace Dist.Api.Core.Domain;

public enum UserRole { Admin = 1, Seller = 2, Customer = 3 }

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }

    private User() { } // Para o EF Core

    public static Result<User> Create(string email, string passwordHash, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return Result<User>.Failure(new Error("User.InvalidEmail", "E-mail inválido."));

        return Result<User>.Success(new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = passwordHash,
            Role = role,
            IsActive = true
        });
    }
}
