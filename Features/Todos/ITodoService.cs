using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

public interface ITodoService
{
    Task<IEnumerable<TodoResponse>> Index(CancellationToken ct);
    Task<TodoResponse> Store(CreateTodoRequest req, CancellationToken ct);
}
