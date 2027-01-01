using EventPulse.Application.Options;

namespace EventPulse.Api.Extensions;

// Owned by Burak Dursun — Security, Auth, CORS, Options, Rate Limiting, Problem Details.
public static class SecurityExtensions
{
    public const string CorsPolicyName = "EventPulseCors";

    public static IServiceCollection AddSecurityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CorsOptions>()
            .BindConfiguration(CorsOptions.SectionName)
            .ValidateOnStart();

        services.AddHttpContextAccessor();
        services.AddProblemDetails();

        // Next commits (Burak): JWT Bearer auth, RBAC policies, GlobalExceptionHandler, CORS, Rate Limiting, AuthService.
        return services;
    }
}
