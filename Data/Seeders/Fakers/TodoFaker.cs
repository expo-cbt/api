using Bogus;
using ExpoCbtApi.Data.Entities;

namespace ExpoCbtApi.Data.Seeders.Fakers;

public static class TodoFaker
{
    public static List<Todo> GenerateAsync(int count = 10) => new Faker<Todo>()
        .UseSeed(1)
        .RuleFor(t => t.UserId, f => f.Random.Guid().ToString())
        .RuleFor(t => t.Title, f => f.Lorem.Sentence(4))
        .RuleFor(t => t.Completed, f => f.Random.Bool())
        .RuleFor(t => t.DeletedAt, f => f.Random.Bool(0.3f) ? DateTime.UtcNow : (DateTime?)null)
        .Generate(count);
}