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
            todo.Completed,
            todo.UserId
        ));
        return Ok(res);
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> Create(CreateTodoRequest req, CancellationToken ct)
    {
        var _req = new CreateTodoRepositoryRequest(1, req.Title, false);
        var todo = await _todoRepo.CreateAsync(_req, ct);
        var res = new TodoResponse
        (
            todo.Id,
            todo.Title,
            todo.Completed,
            todo.UserId
        );

        var locationUri = Url.ActionLink(
            action: "GetAll",
            values: new { id = todo.Id }
        );
        return Created(locationUri, res);
    }
}