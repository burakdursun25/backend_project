using EventPulse.Domain.Enums;

namespace EventPulse.Domain.Entities;

// Core user entity (navigation properties for Events, Registrations, Reviews are added with the remaining entities).
public sealed class User
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Attendee;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
