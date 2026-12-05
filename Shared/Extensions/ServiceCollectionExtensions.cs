using ExpoCbtApi.Features.Users;

namespace ExpoCbtApi.Shared.Extensions;

/// <summary>
/// Feature service registration extensions
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register all feature services
    /// </summary>
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        // User feature
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
