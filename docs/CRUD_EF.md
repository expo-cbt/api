### **CRUD TodoRepository in ASP.NET Core (.NET)**

**1. Todo model**

```
public class Todo
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
```

**2. Repository interface**

```
public interface ITodoRepository
{
    Task<IEnumerable<Todo>> GetAllAsync();
    Task<Todo?> GetByIdAsync(int id);
    Task<Todo> AddAsync(Todo todo);
    Task UpdateAsync(Todo todo);
    Task DeleteAsync(int id);
}
```

**3. Repository implementation (EF Core)**

```
public class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _context;

    public TodoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Todo>> GetAllAsync()
        => await _context.Todos.ToListAsync();

    public async Task<Todo?> GetByIdAsync(int id)
        => await _context.Todos.FindAsync(id);

    public async Task<Todo> AddAsync(Todo todo)
    {
        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();
        return todo;
    }

    public async Task UpdateAsync(Todo todo)
    {
        _context.Todos.Update(todo);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var todo = await _context.Todos.FindAsync(id);

        if (todo is null) return;

        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();
    }
}
```

**4. Register repository in&#x20;**`Program.cs`

```
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
```

**5. Required EF Core namespace**

```
using Microsoft.EntityFrameworkCore;
```

**6. Inject into controller**

```
[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoRepository _repository;

    public TodosController(ITodoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var todo = await _repository.GetByIdAsync(id);
        return todo is null ? NotFound() : Ok(todo);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Todo todo)
    {
        var created = await _repository.AddAsync(todo);
        return CreatedAtAction(nameof(GetById),
            new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Todo todo)
    {
        if (id != todo.Id) return BadRequest();

        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return NotFound();

        await _repository.UpdateAsync(todo);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return NotFound();

        await _repository.DeleteAsync(id);
        return NoContent();
    }
}
```

**CRUD endpoints:**

| Method | Endpoint       | Operation |
| ------ | -------------- | --------- |
| GET    | `/api/todos`   | Get all   |
| GET    | `/api/todos/1` | Get by ID |
| POST   | `/api/todos`   | Create    |
| PUT    | `/api/todos/1` | Update    |
| DELETE | `/api/todos/1` | Delete    |
