using Microsoft.AspNetCore.Mvc;
using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

[ApiController]
[Route("api/[controller]")]
public class TodosController(ITodoRepository todoRepo) : ControllerBase
{
    private readonly ITodoRepository _todoRepo = todoRepo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoResponse>>> GetAll(CancellationToken ct)
    {
        var todos = await _todoRepo.GetAllAsync(ct);
        var res = todos.Select(todo => new TodoResponse
        (
            todo.Id,
            todo.Title,
            todo.IsCompleted,
            todo.UserId
        ));
        return Ok(res);
    }
}