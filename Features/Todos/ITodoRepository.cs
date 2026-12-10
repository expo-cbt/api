using ExpoCbtApi.Data.Entities;
using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

public interface ITodoRepository
{
    Task<IEnumerable<Todo>> GetAllQuery(CancellationToken ct = default);
    Task<Todo> CreateCommand(CreateTodoPayload payload, CancellationToken ct = default);
}
