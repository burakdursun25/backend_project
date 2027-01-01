using EventPulse.Domain.Entities;
using EventPulse.Domain.Enums;

namespace EventPulse.Application.Abstractions;

public sealed record JwtTokenResult(string AccessToken, DateTime ExpiresAtUtc);

public interface IJwtTokenService
{
    JwtTokenResult GenerateToken(User user);
}

public interface IPasswordHashService
{
    string Hash(User user, string password);
    bool Verify(User user, string hashedPassword, string providedPassword);
}

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    UserRole? Role { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
}
