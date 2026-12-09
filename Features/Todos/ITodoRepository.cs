using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

public interface ITodoRepository
{
    Task<IEnumerable<Todo>> GetAllAsync(CancellationToken ct = default);
    Task<Todo> CreateAsync(CreateTodoPayload payload, CancellationToken ct = default);
}
