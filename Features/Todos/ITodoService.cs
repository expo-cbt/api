using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

public interface ITodoService
{
    Task<IEnumerable<TodoResponse>> GetAllAction(CancellationToken ct);
    Task<TodoResponse> CreateAction(CreateTodoRequest req, CancellationToken ct);
}
