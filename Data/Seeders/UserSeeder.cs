using ExpoCbtApi.Features.Users;

namespace ExpoCbtApi.Data.Seeders;

public static class UserSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Users.Any())
            return; // Database already seeded

        var users = new List<User>
        {
            new User
            {
                Name = "John Doe",
                Email = "john@doe.com",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new User
            {
                Name = "Jane Doe",
                Email = "jane@doe.com",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
    }
}
