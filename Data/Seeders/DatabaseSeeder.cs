using Microsoft.EntityFrameworkCore;
using ExpoCbtApi.Data.Entities;
using ExpoCbtApi.Data.Seeders.Fakers;

namespace ExpoCbtApi.Data.Seeders;

public static class DatabaseSeeder
{
    public static void Seed(DbContext context)
    {
        if (!context.Set<Todo>().Any())
            context.Set<Todo>().AddRange(TodoFaker.Generate());

        // if (!context.Set<Post>().Any())
        //     context.Set<Post>().AddRange(FakePosts());

        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken ct)
    {
        if (!await context.Set<Todo>().AnyAsync(ct))
            context.Set<Todo>().AddRange(TodoFaker.Generate());

        // if (!await context.Set<Post>().AnyAsync(ct))
        //     context.Set<Post>().AddRange(FakePosts());

        await context.SaveChangesAsync(ct);
    }
}