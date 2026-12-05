using ExpoCbtApi.Data;
using ExpoCbtApi.Data.Seeders;
using Microsoft.EntityFrameworkCore;

namespace ExpoCbtApi.Shared.Extensions;

/// <summary>
/// Database configuration extensions
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// Add SQLite database context
    /// </summary>
    public static IServiceCollection AddSqliteDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=ExpoCbtApi.db";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        return services;
    }

    /// <summary>
    /// Initialize database and apply migrations
    /// </summary>
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Database.EnsureCreatedAsync();
            await UserSeeder.SeedAsync(dbContext);
        }
    }
}
