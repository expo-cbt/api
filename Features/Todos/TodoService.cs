using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

public class TodoService(ITodoRepository todoRepository) : ITodoService
{
    private readonly ITodoRepository _todoRx = todoRepository;

    public async Task<IEnumerable<TodoResponse>> Index(CancellationToken ct)
    {
        var todos = await _todoRx.ListTodos(ct);
        var res = todos.Select(todo => new TodoResponse
        (
            todo.Id,
            todo.Title,
            todo.Completed,
            todo.UserId
        ));
        return res;
    }

    public async Task<TodoResponse> Store(CreateTodoRequest req, CancellationToken ct)
    {
        var payload = new CreateTodoPayload(1, req.Title, false);
        var todo = await _todoRx.CreateTodo(payload, ct);
        var res = new TodoResponse
        (
            todo.Id,
            todo.Title,
            todo.Completed,
            todo.UserId
        );
        return res;
    }
}