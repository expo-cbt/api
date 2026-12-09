using Microsoft.AspNetCore.Mvc;
using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

[ApiController]
[Route("api/[controller]")]
public class TodosController(ITodoService todoService) : ControllerBase
{
    private readonly ITodoService _todoSx = todoService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoResponse>>> GetAll(CancellationToken ct)
    {
        var res = await _todoSx.GetAllAction(ct);
        return Ok(res);
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> Create(CreateTodoRequest req, CancellationToken ct)
    {
        var res = await _todoSx.CreateAction(req, ct);
        var locationUri = Url.ActionLink(
            action: "GetAll",
            values: new { id = res.Id }
        );
        return Created(locationUri, res);
    }
}