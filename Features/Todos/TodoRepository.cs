using Microsoft.EntityFrameworkCore;
using ExpoCbtApi.Data;
using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

public class TodoRepository(AppDbContext appDbContext) : ITodoRepository
{
    private readonly AppDbContext _ctx = appDbContext;

    public async Task<IEnumerable<Todo>> GetAllQuery(CancellationToken ct = default)
    {
        return await _ctx.Todos.ToListAsync(ct);
    }

    public async Task<Todo> CreateCommand(CreateTodoPayload payload, CancellationToken ct = default)
    {
        var todo = new Todo
        {
            UserId = payload.UserId,
            Title = payload.Title,
            Completed = payload.Completed,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _ctx.Todos.Add(todo);
        await _ctx.SaveChangesAsync(ct);

        return todo;
    }
}