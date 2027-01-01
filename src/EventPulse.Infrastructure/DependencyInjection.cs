using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventPulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // PostgreSQL 18 (SetPostgresVersion(18, 0)) AppDbContext registration -> Muhammed
        // PasswordHashService & JwtTokenService registrations -> Burak
        return services;
    }
}
