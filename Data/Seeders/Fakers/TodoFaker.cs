using Bogus;
using ExpoCbtApi.Data.Entities;

namespace ExpoCbtApi.Data.Seeders.Fakers;

public static class TodoFaker
{
    public static List<Todo> Generate(int count = 10) => new Faker<Todo>()
        .UseSeed(1)
        .RuleFor(t => t.UserId, f => f.Random.Int(1, 10))
        .RuleFor(t => t.Title, f => f.Lorem.Sentence(4))
        .RuleFor(t => t.Completed, f => f.Random.Bool())
        .RuleFor(t => t.DeletedAt, f => f.Random.Bool(0.3f) ? DateTime.UtcNow : null)
        .Generate(count);
}