using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

public interface ITodoRepository
{
    Task<IEnumerable<Todo>> ListTodos(CancellationToken ct = default);
    Task<Todo> CreateTodo(CreateTodoPayload payload, CancellationToken ct = default);
}
